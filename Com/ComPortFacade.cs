using System.IO.Ports;
using System.Text.Json;
using Lab8Petruchik.Configuration;
using Lab8Petruchik.Core;

namespace Lab8Petruchik.Com;

public sealed class ComPortFacade
{
    private readonly ComPortConfig _config;

    public ComPortFacade(ComPortConfig config)
    {
        _config = config;
    }

    public object Write(object data)
    {
        if (_config.TestMode)
        {
            return WriteToLog(data);
        }

        var ports = SerialPort.GetPortNames();
        if (!ports.Contains(_config.PortName, StringComparer.OrdinalIgnoreCase))
        {
            throw new HttpException(404, $"COM port {_config.PortName} not found.");
        }

        using var port = new SerialPort(_config.PortName, _config.BaudRate);
        port.Open();
        var text = JsonSerializer.Serialize(data, HttpResponse.JsonOptions);
        port.WriteLine(text);

        return new
        {
            ok = true,
            mode = "serial",
            port = _config.PortName,
            baudRate = _config.BaudRate
        };
    }

    private object WriteToLog(object data)
    {
        var text = JsonSerializer.Serialize(new
        {
            created_at = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            data
        }, HttpResponse.JsonOptions);

        File.AppendAllText(_config.LogFile, text + Environment.NewLine);

        return new
        {
            ok = true,
            mode = "test",
            file = Path.GetFullPath(_config.LogFile)
        };
    }
}
