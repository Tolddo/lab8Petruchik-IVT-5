using Lab8Petruchik.Core;

namespace Lab8Petruchik;

public sealed class ConsoleMenu
{
    private readonly AppServices _services;
    private readonly Router _router;

    public ConsoleMenu(AppServices services, Router router)
    {
        _services = services;
        _router = router;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Получить список всех маршрутов");
            Console.WriteLine("2. Запустить сервер");
            Console.WriteLine("3. Создать новый контроллер");
            Console.WriteLine("4. Тест COM порта");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            var input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    PrintRoutes();
                    break;
                case "2":
                    await StartServerAsync();
                    break;
                case "3":
                    CreateController();
                    break;
                case "4":
                    TestCom();
                    break;
                case "0":
                    return;
            }
        }
    }

    public void PrintRoutes()
    {
        foreach (var route in _router.GetRouteInfos())
        {
            Console.WriteLine($"{route.Method,-6} {route.Uri,-45} {route.Controller}.{route.Action}");
        }
    }

    public async Task StartServerAsync()
    {
        using var source = new CancellationTokenSource();
        Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            source.Cancel();
        };

        var server = new SocketHttpServer(
            _router,
            _services.Config.Server.Host,
            _services.Config.Server.Port
        );

        await server.StartAsync(source.Token);
    }

    private static void CreateController()
    {
        Console.Write("Имя контроллера: ");
        var name = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        name = name.EndsWith("Controller", StringComparison.OrdinalIgnoreCase) ? name : $"{name}Controller";
        var directory = Path.Combine(Directory.GetCurrentDirectory(), "Controllers");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"{name}.cs");

        if (File.Exists(path))
        {
            Console.WriteLine("Такой контроллер уже существует.");
            return;
        }

        var code = $$"""
        using Lab8Petruchik.Attributes;
        using Lab8Petruchik.Core;

        namespace Lab8Petruchik.Controllers;

        [Controller]
        public sealed class {{name}}
        {
            [Page("^/{{name.Replace("Controller", "", StringComparison.OrdinalIgnoreCase).ToLowerInvariant()}}$", "GET")]
            public object Index(HttpHeader header)
            {
                return new { ok = true };
            }
        }
        """;

        File.WriteAllText(path, code);
        Console.WriteLine($"Создан файл: {path}");
    }

    private void TestCom()
    {
        var result = _services.ComPort.Write(new
        {
            message = "Console COM test",
            date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        });

        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(result, HttpResponse.JsonOptions));
    }
}
