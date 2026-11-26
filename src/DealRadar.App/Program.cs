using DealRadar.App.Mock;

// Точка входа в DealRadar.

// TODO: разобрать аргументы (--config, --product, --all, --notify-file, ...),
//       прочитать JSON-конфиг, опросить провайдеров, выбрать лучшее предложение,
//       поднять алерты и сформировать отчёт.

// Готовый mock-сервер партнёров можно запустить так:
//   dotnet run --project src/DealRadar.App -- --mock-server [--port 8085]
if (args.Length > 0 && args[0] == "--mock-server")
{
    var port = MockPartnerServer.DefaultPort;
    for (var i = 1; i < args.Length - 1; i++)
    {
        if (args[i] == "--port" && int.TryParse(args[i + 1], out var p))
        {
            port = p;
        }
    }

    using var server = MockPartnerServer.Start(port);
    Console.WriteLine($"Mock-сервер партнёров слушает http://localhost:{server.Port}");
    Console.WriteLine("Справка и список товаров: http://localhost:" + server.Port + "/");
    Console.WriteLine("Остановить: Ctrl+C");
    Console.ReadLine();
    return;
}

Console.WriteLine("DealRadar — шаблон проекта Т-Академии.");
Console.WriteLine("Ничего ещё не реализовано. Начни с README.");