using System.Net;
using System.Net.Http;
using System.Text.Json;
using DealRadar.App.Mock;
using DealRadar.IntegrationTests.Support;

namespace DealRadar.IntegrationTests;

/// <summary>
/// Базовые проверки, что собранный исполняемый файл запускается, а готовый
/// mock-сервер отвечает в правильных форматах. Эти тесты активны с самого
/// начала — они держат CI зелёным даже до реализации приложения.
/// </summary>
public class SmokeTest : IDisposable
{
    private readonly MockPartnerServer _server;
    private readonly HttpClient _http;

    public SmokeTest()
    {
        _server = MockPartnerServer.Start(0);
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
    }

    public void Dispose()
    {
        _http.Dispose();
        _server.Dispose();
    }

    [Fact(DisplayName = "Приложение запускается отдельным процессом и завершается с кодом 0")]
    public void AppStartsAndExitsWithZero()
    {
        var result = CliRunner.Run("--help");

        Assert.Equal(0, result.ExitCode);
        Assert.NotEmpty(result.Stdout);
    }

    [Fact(DisplayName = "Исполняемый файл приложения найден рядом с тестами")]
    public void AppExecutableExists()
    {
        Assert.True(File.Exists(CliRunner.AppDllPath), $"Не найден {CliRunner.AppDllPath}");
    }

    [Fact(DisplayName = "Провайдеры A, B, C отдают разные форматы JSON")]
    public async Task ProvidersUseDifferentFormats()
    {
        var a = await GetAsync("/provider-a/offers?product=headphones-x");
        var b = await GetAsync("/provider-b/offers?product=headphones-x");
        var c = await GetAsync("/provider-c/offers?product=headphones-x");

        Assert.Equal(HttpStatusCode.OK, a.Status);
        Assert.Equal(HttpStatusCode.OK, b.Status);
        Assert.Equal(HttpStatusCode.OK, c.Status);

        Assert.NotEqual(a.Body, b.Body);
        Assert.NotEqual(b.Body, c.Body);

        // Формат A: плоский объект с полем price.
        Assert.Contains("\"price\"", a.Body);
        // Формат B: массив items с вложенным cost.
        Assert.Contains("\"items\"", b.Body);
        Assert.Contains("\"cost\"", b.Body);
        // Формат C: массив offers в snake_case.
        Assert.Contains("\"offers\"", c.Body);
        Assert.Contains("\"price_rub_minor\"", c.Body);
    }

    [Fact(DisplayName = "Режимы сбоев работают: 429, 500, empty, invalid-json")]
    public async Task FaultModesWork()
    {
        var tooMany = await GetAsync("/provider-a/offers?product=headphones-x&mode=429");
        var serverError = await GetAsync("/provider-a/offers?product=headphones-x&mode=500");
        var empty = await GetAsync("/provider-b/offers?product=headphones-x&mode=empty");
        var invalid = await GetAsync("/provider-a/offers?product=headphones-x&mode=invalid-json");

        Assert.Equal(HttpStatusCode.TooManyRequests, tooMany.Status);
        Assert.Equal(HttpStatusCode.InternalServerError, serverError.Status);

        Assert.Equal(HttpStatusCode.OK, empty.Status);
        Assert.Contains("\"items\":[]", empty.Body);

        Assert.Equal(HttpStatusCode.OK, invalid.Status);
        Assert.ThrowsAny<JsonException>(() => JsonDocument.Parse(invalid.Body));
    }

    private async Task<(HttpStatusCode Status, string Body)> GetAsync(string path)
    {
        var response = await _http.GetAsync($"http://localhost:{_server.Port}{path}");
        var body = await response.Content.ReadAsStringAsync();
        return (response.StatusCode, body);
    }
}