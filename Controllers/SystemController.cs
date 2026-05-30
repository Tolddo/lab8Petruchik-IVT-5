using Lab8Petruchik.Attributes;
using Lab8Petruchik.Core;

namespace Lab8Petruchik.Controllers;

[Controller("system")]
public sealed class SystemController
{
    private readonly AppServices _services;

    public SystemController(AppServices services)
    {
        _services = services;
    }

    [Page("^/index$", "GET", "Список доступных методов")]
    public object Index(HttpHeader header)
    {
        return new
        {
            title = "Lab8 Petruchik HTTP Socket Server",
            source = "lab1_petruchik_ivt5",
            request = new
            {
                header.Method,
                header.Path,
                header.Client
            },
            routes = _services.RouteProvider().Select(route => new
            {
                route.Method,
                route.Uri,
                route.Controller,
                route.Action,
                route.Description
            })
        };
    }

    [Page("^/tables$", "GET", "Список разрешенных таблиц")]
    public object Tables(HttpHeader header)
    {
        return new
        {
            tables = _services.Repository.AllowedTables
        };
    }

    [Page("^/db/test$", "GET", "Проверка подключения к базе данных")]
    public async Task<object> DatabaseTest(HttpHeader header)
    {
        return await _services.Repository.TestConnectionAsync();
    }

    [Page("^/com/test$", "GET", "Тест отправки данных в COM порт")]
    public object ComTest(HttpHeader header)
    {
        return _services.ComPort.Write(new
        {
            message = "Lab8 COM test message"
        });
    }

}
