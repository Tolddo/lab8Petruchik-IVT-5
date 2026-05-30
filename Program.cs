using System.Text;
using Lab8Petruchik;
using Lab8Petruchik.Configuration;
using Lab8Petruchik.Core;

Console.OutputEncoding = Encoding.UTF8;

var config = AppConfig.Load();
var services = new AppServices(config);
var router = new Router(services);
services.RouteProvider = router.GetRouteInfos;

var menu = new ConsoleMenu(services, router);

if (args.Contains("--routes"))
{
    menu.PrintRoutes();
    return;
}

if (args.Contains("--serve"))
{
    await menu.StartServerAsync();
    return;
}

if (args.Contains("--db-test"))
{
    var result = await services.Repository.TestConnectionAsync();
    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(result, HttpResponse.JsonOptions));
    return;
}

await menu.RunAsync();
