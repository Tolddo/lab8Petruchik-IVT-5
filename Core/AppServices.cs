using Lab8Petruchik.Com;
using Lab8Petruchik.Configuration;
using Lab8Petruchik.Data;

namespace Lab8Petruchik.Core;

public sealed class AppServices
{
    public AppConfig Config { get; }
    public MySqlRepository Repository { get; }
    public ComPortFacade ComPort { get; }
    public Func<IEnumerable<RouteInfo>> RouteProvider { get; set; } = Array.Empty<RouteInfo>;

    public AppServices(AppConfig config)
    {
        Config = config;
        Repository = new MySqlRepository(config.Database);
        ComPort = new ComPortFacade(config.ComPort);
    }
}
