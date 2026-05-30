using Lab8Petruchik.Attributes;
using Lab8Petruchik.Core;

namespace Lab8Petruchik.Controllers;

[Controller("errors")]
public sealed class ErrorController
{
    [Error(400, "Bad Request")]
    public object BadRequest(HttpHeader header, object data)
    {
        return Build(header, data, "Ошибка в запросе.");
    }

    [Error(404, "Not Found")]
    public object NotFound(HttpHeader header, object data)
    {
        return Build(header, data, "Страница или данные не найдены.");
    }

    [Error(405, "Method Not Allowed")]
    public object MethodNotAllowed(HttpHeader header, object data)
    {
        return Build(header, data, "Для данного маршрута выбран неверный HTTP-метод.");
    }

    [Error(500, "Internal Server Error")]
    public object Internal(HttpHeader header, object data)
    {
        return Build(header, data, "Внутренняя ошибка сервера.");
    }

    private static object Build(HttpHeader header, object data, string description)
    {
        return new
        {
            error = true,
            description,
            request = new
            {
                header.Method,
                header.Path
            },
            details = data
        };
    }
}
