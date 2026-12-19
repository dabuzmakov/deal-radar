using System.CommandLine;
using DealRadar.App.Configuration;
using DealRadar.App.Exceptions;
using DealRadar.App.Reporting.Builders;

namespace DealRadar.App.Cli.Commands.CheckCommand;

public class CheckCommandValidator
{
    private readonly Dictionary<string, string> _supportedFormats;
    private readonly HashSet<string> _supportedConfigExtensions;

    public CheckCommandValidator(
        IEnumerable<ReportBuilder> reportBuilders,
        IEnumerable<IConfigReader> configReaders)
    {
        _supportedFormats = reportBuilders
            .ToDictionary(b => b.OutputFormat.Name, b => b.OutputFormat.Extension);

        _supportedConfigExtensions = configReaders
            .Select(reader => reader.InputFormat.Extension)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public void Validate(ParseResult result)
    {
        ValidateConfig(result);
        ValidateCheckMode(result);
        ValidateOutputPath(result, ValidateOutputFormat(result));
        ValidateNotifyFile(result);
    }

    private void ValidateConfig(ParseResult result)
    {
        var config = result.GetValue<string>("--config");
        ValidateNotBlank(config, "--config");

        var extension = Path.GetExtension(config) ?? string.Empty;

        if (!_supportedConfigExtensions.Contains(extension))
        {
            var supportedExtensions = string.Join(", ", _supportedConfigExtensions.Order(StringComparer.Ordinal));
            throw new UserInputException($"Неподдерживаемый формат --config. Допустимые расширения: {supportedExtensions}.");
        }

        if (!File.Exists(config))
        {
            throw new UserInputException($"Файл --config не найден: {config}");
        }
    }

    private static void ValidateCheckMode(ParseResult result)
    {
        var oneProductMode = result.GetResult("--product") is not null;
        var allProductsMode = result.GetValue<bool>("--all");

        if (oneProductMode == allProductsMode)
        {
            if (!oneProductMode)
            {
                throw new UserInputException("Укажите режим: --product <id> или --all.");
            }

            throw new UserInputException("Укажите только один режим: --product <id> или --all.");
        }

        if (oneProductMode)
        {
            ValidateNotBlank(result.GetValue<string>("--product"), "--product");
        }
    }

    private string ValidateOutputFormat(ParseResult result)
    {
        var outputFormat = result.GetValue<string>("--output-format");

        if (!_supportedFormats.TryGetValue(outputFormat ?? string.Empty, out var expectedExtension))
        {
            var supportedFormats = string.Join(", ", _supportedFormats.Keys.Order(StringComparer.Ordinal));
            throw new UserInputException($"Недопустимое значение --output-format. Допустимые форматы: {supportedFormats}.");
        }

        return expectedExtension;
    }

    private static void ValidateOutputPath(ParseResult result, string expectedExtension)
    {
        var outputPath = result.GetValue<string>("--output-path");

        if (result.GetResult("--output-path") is not null)
        {
            ValidateNotBlank(outputPath, "--output-path");
            ValidateWritableFilePath(outputPath!, "--output-path");

            var extension = Path.GetExtension(outputPath);
            var validExtension = string.Equals(extension, expectedExtension, StringComparison.OrdinalIgnoreCase);

            if (!validExtension)
            {
                var outputFormat = result.GetValue<string>("--output-format");
                throw new UserInputException($"Расширение --output-path для формата {outputFormat} должно быть {expectedExtension}.");
            }
        }
    }

    private static void ValidateNotifyFile(ParseResult result)
    {
        if (result.GetResult("--notify-file") is not null)
        {
            var path = result.GetValue<string>("--notify-file");
            ValidateNotBlank(path, "--notify-file");
            ValidateWritableFilePath(path!, "--notify-file");
        }
    }

    private static void ValidateWritableFilePath(string path, string optionName)
    {
        string fullPath;

        try
        {
            fullPath = Path.GetFullPath(path);
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or IOException)
        {
            throw new UserInputException($"Некорректный путь в {optionName}: {path}", exception);
        }

        var fileName = Path.GetFileName(fullPath);

        if (string.IsNullOrWhiteSpace(fileName)
            || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new UserInputException($"Некорректное имя файла в {optionName}: {path}");
        }

        if (Directory.Exists(fullPath))
        {
            throw new UserInputException($"Путь в {optionName} указывает на каталог, а не на файл: {path}");
        }

        var directory = Path.GetDirectoryName(fullPath);

        if (directory is null || !Directory.Exists(directory))
        {
            throw new UserInputException($"Каталог для файла из {optionName} не существует: {directory}");
        }
    }

    private static void ValidateNotBlank(string? value, string optionName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new UserInputException($"Значение {optionName} не должно быть пустым.");
        }
    }
}
