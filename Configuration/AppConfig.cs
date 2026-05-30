using System.Text.Json;

namespace Lab8Petruchik.Configuration;

public sealed class AppConfig
{
    public ServerConfig Server { get; set; } = new();
    public DatabaseConfig Database { get; set; } = new();
    public ComPortConfig ComPort { get; set; } = new();

    public static AppConfig Load()
    {
        var path = File.Exists("appsettings.json") ? "appsettings.json" : "appsettings.example.json";

        if (!File.Exists(path))
        {
            return new AppConfig();
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppConfig>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new AppConfig();
    }
}

public sealed class ServerConfig
{
    public string Host { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 8088;
}

public sealed class DatabaseConfig
{
    public string Host { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 3306;
    public string Database { get; set; } = "lab1_petruchik_ivt5";
    public string User { get; set; } = "root";
    public string Password { get; set; } = "";
}

public sealed class ComPortConfig
{
    public string PortName { get; set; } = "COM1";
    public int BaudRate { get; set; } = 9600;
    public bool TestMode { get; set; } = true;
    public string LogFile { get; set; } = "com-port-log.txt";
}
