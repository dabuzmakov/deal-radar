using System.Net;
using System.Net.Sockets;
using System.Text;

namespace DealRadar.App.Mock;

/// <summary>
/// Mock-сервер трёх партнёрских API. Дан готовым, писать его не нужно.
///
/// <para>Запуск: <c>dotnet run --project src/DealRadar.App -- --mock-server</c> —
/// поднимется на <c>http://localhost:8085</c>.</para>
///
/// <code>
/// GET /provider-a/offers?product=headphones-x
/// GET /provider-b/offers?product=headphones-x
/// GET /provider-c/offers?product=headphones-x
/// </code>
///
/// <para>Параметр <c>mode</c> включает сбой:</para>
///
/// <code>
/// ?mode=empty         пустой список предложений
/// ?mode=invalid-json  битый JSON
/// ?mode=429           Too Many Requests
/// ?mode=500           Internal Server Error
/// ?mode=slow          ответ через 5 секунд
/// </code>
///
/// <para>Реализован на голом <c>TcpListener</c> без внешних пакетов, поэтому
/// работает одинаково на Windows, Linux и macOS.</para>
/// </summary>
public sealed class MockPartnerServer : IDisposable
{
    public const int DefaultPort = 8085;

    private const int HttpOk = 200;
    private const int HttpNotFound = 404;
    private const int HttpTooManyRequests = 429;
    private const int HttpServerError = 500;
    private const long SlowResponseMillis = 5_000L;

    private readonly TcpListener _listener;
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _acceptLoop;
    private bool _disposed;

    private MockPartnerServer(TcpListener listener)
    {
        _listener = listener;
        _acceptLoop = Task.Run(AcceptLoopAsync);
    }

    /// <summary>Порт, на котором слушает сервер. При запуске на порту 0 система выбрала свободный.</summary>
    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    /// <summary>
    /// Запускает сервер и сразу возвращает управление.
    /// </summary>
    /// <param name="port">Номер порта; <c>0</c> — система выдаст свободный, его вернёт <see cref="Port"/>.</param>
    public static MockPartnerServer Start(int port = DefaultPort)
    {
        var listener = new TcpListener(IPAddress.Loopback, port);
        listener.Start();
        return new MockPartnerServer(listener);
    }

    public void Stop() => Dispose();

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _cts.Cancel();
        _listener.Stop();
        try
        {
            _acceptLoop.Wait(TimeSpan.FromSeconds(2));
        }
        catch (Exception)
        {
            // Сервер мог быть остановлен, пока цикл уже завершался.
        }

        _cts.Dispose();
    }

    private async Task AcceptLoopAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await _listener.AcceptTcpClientAsync(_cts.Token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (SocketException)
            {
                break;
            }

            _ = Task.Run(() => HandleClientAsync(client));
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                using var stream = client.GetStream();
                var request = await ReadRequestAsync(stream, _cts.Token);
                if (request is null)
                {
                    return;
                }

                var (path, query) = request.Value;
                if (path == "/")
                {
                    await WriteAsync(stream, HttpOk, "text/plain; charset=utf-8", IndexHelpText());
                    return;
                }

                if (path != "/provider-a/offers" && path != "/provider-b/offers" && path != "/provider-c/offers")
                {
                    await WriteAsync(stream, HttpNotFound, "application/json; charset=utf-8", "{\"error\":\"not found\"}");
                    return;
                }

                var provider = path["/provider-".Length].ToString();
                var product = query.GetValueOrDefault("product", "");
                var mode = query.GetValueOrDefault("mode", "ok");

                switch (mode)
                {
                    case "429":
                        await WriteAsync(stream, HttpTooManyRequests, "application/json; charset=utf-8", "{\"error\":\"too many requests\"}");
                        return;
                    case "500":
                        await WriteAsync(stream, HttpServerError, "application/json; charset=utf-8", "{\"error\":\"internal error\"}");
                        return;
                    case "invalid-json":
                        await WriteAsync(stream, HttpOk, "application/json; charset=utf-8", "{\"price\": 749000, \"currency\": ");
                        return;
                    case "slow":
                        await Task.Delay(TimeSpan.FromMilliseconds(SlowResponseMillis), _cts.Token);
                        break;
                }

                var empty = mode == "empty";
                var entry = empty ? null : Catalog.Find(product, provider);
                if (entry is null && !empty)
                {
                    await WriteAsync(stream, HttpNotFound, "application/json; charset=utf-8", "{\"error\":\"unknown product\"}");
                    return;
                }

                await WriteAsync(stream, HttpOk, "application/json; charset=utf-8", Render(provider, product, entry));
            }
            catch (Exception)
            {
                // Клиент закрыл соединение раньше времени — это не ошибка сервера.
            }
        }
    }

    private static string Render(string provider, string product, Catalog.Entry? entry) => provider switch
    {
        "a" => RenderProviderA(product, entry),
        "b" => RenderProviderB(product, entry),
        "c" => RenderProviderC(product, entry),
        _ => "{}",
    };

    /// <summary>Формат A: плоский объект, цена в поле price.</summary>
    private static string RenderProviderA(string product, Catalog.Entry? entry)
    {
        if (entry is null)
        {
            return "{}";
        }

        return string.Format(
            "{{\"title\":\"{0}\",\"price\":{1},\"currency\":\"RUB\",\"deliveryDays\":{2},\"inStock\":{3},\"link\":\"https://partner-a.example/{4}\"}}",
            Catalog.Title(product, "a"), entry.PriceMinor, entry.DeliveryDays, Bool(entry.Available), product);
    }

    /// <summary>Формат B: массив items, цена во вложенном объекте cost.</summary>
    private static string RenderProviderB(string product, Catalog.Entry? entry)
    {
        if (entry is null)
        {
            return "{\"items\":[]}";
        }

        return string.Format(
            "{{\"items\":[{{\"name\":\"{0}\",\"cost\":{{\"amount\":{1},\"currencyCode\":\"RUB\"}},\"shipping\":{{\"days\":{2}}},\"available\":{3},\"url\":\"https://partner-b.example/{4}\"}}]}}",
            Catalog.Title(product, "b"), entry.PriceMinor, entry.DeliveryDays, Bool(entry.Available), product);
    }

    /// <summary>Формат C: массив offers, snake_case, цена сразу в копейках.</summary>
    private static string RenderProviderC(string product, Catalog.Entry? entry)
    {
        if (entry is null)
        {
            return "{\"offers\":[]}";
        }

        return string.Format(
            "{{\"offers\":[{{\"caption\":\"{0}\",\"price_rub_minor\":{1},\"in_stock\":{2},\"delivery_days\":{3},\"deeplink\":\"https://partner-c.example/{4}\"}}]}}",
            Catalog.Title(product, "c"), entry.PriceMinor, Bool(entry.Available), entry.DeliveryDays, product);
    }

    private static string Bool(bool value) => value ? "true" : "false";

    private static string IndexHelpText() =>
        "Mock-сервер партнёрских API\n" +
        "\n" +
        "Эндпоинты:\n" +
        "  GET /provider-a/offers?product=<id>\n" +
        "  GET /provider-b/offers?product=<id>\n" +
        "  GET /provider-c/offers?product=<id>\n" +
        "\n" +
        "Режимы сбоев (параметр mode):\n" +
        "  ?mode=empty         пустой список предложений\n" +
        "  ?mode=invalid-json  битый JSON\n" +
        "  ?mode=429           Too Many Requests\n" +
        "  ?mode=500           Internal Server Error\n" +
        "  ?mode=slow          ответ через 5 секунд\n" +
        "\n" +
        "Пример:\n" +
        "  /provider-b/offers?product=headphones-x&mode=500\n" +
        "\n" +
        "Товары: " + string.Join(", ", Catalog.Products) + "\n";

    private static async Task<(string Path, Dictionary<string, string> Query)?> ReadRequestAsync(
        NetworkStream stream, CancellationToken ct)
    {
        var requestLine = await ReadLineAsync(stream, ct);
        if (requestLine is null)
        {
            return null;
        }

        var parts = requestLine.Split(' ');
        if (parts.Length < 2)
        {
            return null;
        }

        // Потребляем заголовки до пустой строки — тело запроса нам не нужно (все GET).
        while (true)
        {
            var header = await ReadLineAsync(stream, ct);
            if (header is null || header.Length == 0)
            {
                break;
            }
        }

        return SplitPathAndQuery(parts[1]);
    }

    private static (string Path, Dictionary<string, string> Query) SplitPathAndQuery(string target)
    {
        var query = new Dictionary<string, string>(StringComparer.Ordinal);
        var q = target.IndexOf('?');
        var path = q >= 0 ? target[..q] : target;
        if (q >= 0)
        {
            var raw = target[(q + 1)..];
            foreach (var pair in raw.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var eq = pair.IndexOf('=');
                if (eq > 0)
                {
                    query[pair[..eq]] = pair[(eq + 1)..];
                }
            }
        }

        return (path, query);
    }

    private static async Task<string?> ReadLineAsync(NetworkStream stream, CancellationToken ct)
    {
        var buffer = new byte[1];
        var line = new StringBuilder();
        while (line.Length < 8192)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(0, 1), ct);
            if (read == 0)
            {
                return line.Length > 0 ? line.ToString() : null;
            }

            if (buffer[0] == (byte)'\n')
            {
                break;
            }

            if (buffer[0] != (byte)'\r')
            {
                line.Append((char)buffer[0]);
            }
        }

        return line.ToString();
    }

    private static async Task WriteAsync(NetworkStream stream, int status, string contentType, string body)
    {
        var bytes = Encoding.UTF8.GetBytes(body);
        var head = $"HTTP/1.1 {status}\r\n" +
                   $"Content-Type: {contentType}\r\n" +
                   $"Content-Length: {bytes.Length}\r\n" +
                   "Connection: close\r\n" +
                   "\r\n";
        var headBytes = Encoding.ASCII.GetBytes(head);
        await stream.WriteAsync(headBytes.AsMemory(0, headBytes.Length), CancellationToken.None);
        await stream.WriteAsync(bytes.AsMemory(0, bytes.Length), CancellationToken.None);
        await stream.FlushAsync(CancellationToken.None);
    }
}