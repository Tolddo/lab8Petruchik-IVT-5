using System.Reflection;
using System.Text.RegularExpressions;
using Lab8Petruchik.Attributes;

namespace Lab8Petruchik.Core;

public sealed class Router
{
    private readonly List<RouteEntry> _routes = [];
    private readonly List<ErrorEntry> _errors = [];
    private readonly AppServices _services;

    public Router(AppServices services)
    {
        _services = services;
        LoadControllers();
    }

    public IEnumerable<RouteInfo> GetRouteInfos()
    {
        return _routes
            .OrderBy(route => route.Page.Method)
            .ThenBy(route => route.Page.Uri)
            .Select(route => new RouteInfo(
                route.Page.Method,
                route.Page.Uri,
                route.Instance.GetType().Name,
                route.Method.Name,
                route.Page.Description
            ));
    }

    public async Task<HttpResponse> HandleAsync(HttpHeader header)
    {
        try
        {
            var pathMatched = false;

            foreach (var route in _routes)
            {
                var match = route.Regex.Match(header.Path);
                if (!match.Success)
                {
                    continue;
                }

                pathMatched = true;
                if (!string.Equals(route.Page.Method, header.Method, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var values = BuildRouteValues(match);
                var result = await InvokeAsync(route.Method, route.Instance, header, values);
                return ToResponse(result);
            }

            throw pathMatched
                ? new HttpException(405, "Method is not allowed for this route.")
                : new HttpException(404, "Route not found.");
        }
        catch (Exception exception)
        {
            return await HandleErrorAsync(header, Unwrap(exception));
        }
    }

    private async Task<HttpResponse> HandleErrorAsync(HttpHeader header, Exception exception)
    {
        var code = exception is HttpException httpException ? httpException.StatusCode : 500;
        var entry = _errors.FirstOrDefault(error => error.Error.HttpCode == code)
            ?? _errors.FirstOrDefault(error => error.Error.HttpCode == 500);

        if (entry == null)
        {
            return HttpResponse.Json(new
            {
                error = true,
                code,
                message = exception.Message
            }, code);
        }

        var data = new
        {
            code,
            path = header.Path,
            method = header.Method,
            message = exception.Message
        };

        var result = await InvokeAsync(entry.Method, entry.Instance, header, data);
        return ToResponse(result, code);
    }

    private void LoadControllers()
    {
        var types = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(type => type.GetCustomAttribute<ControllerAttribute>() != null);

        foreach (var type in types)
        {
            var instance = CreateInstance(type);

            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public))
            {
                var page = method.GetCustomAttribute<PageAttribute>();
                if (page != null)
                {
                    _routes.Add(new RouteEntry(instance, method, page, new Regex(page.Uri, RegexOptions.IgnoreCase)));
                }

                var error = method.GetCustomAttribute<ErrorAttribute>();
                if (error != null)
                {
                    _errors.Add(new ErrorEntry(instance, method, error));
                }
            }
        }
    }

    private object CreateInstance(Type type)
    {
        var constructor = type.GetConstructor([typeof(AppServices)]);
        if (constructor != null)
        {
            return constructor.Invoke([_services]);
        }

        return Activator.CreateInstance(type)
            ?? throw new InvalidOperationException($"Controller {type.Name} was not created.");
    }

    private static RouteValues BuildRouteValues(Match match)
    {
        var values = new RouteValues();
        foreach (var name in match.Groups.Keys)
        {
            if (int.TryParse(name, out _))
            {
                continue;
            }

            values.Values[name] = match.Groups[name].Value;
        }

        return values;
    }

    private static async Task<object?> InvokeAsync(MethodInfo method, object instance, HttpHeader header, object routeData)
    {
        var args = method.GetParameters()
            .Select(parameter =>
            {
                if (parameter.ParameterType == typeof(HttpHeader))
                {
                    return header;
                }

                if (parameter.ParameterType == typeof(RouteValues) || parameter.ParameterType == typeof(object))
                {
                    return routeData;
                }

                return parameter.HasDefaultValue ? parameter.DefaultValue : null;
            })
            .ToArray();

        var result = method.Invoke(instance, args);

        if (result is Task task)
        {
            await task.ConfigureAwait(false);
            var resultProperty = task.GetType().GetProperty("Result");
            return resultProperty?.GetValue(task);
        }

        return result;
    }

    private static HttpResponse ToResponse(object? result, int? statusCode = null)
    {
        if (result is HttpResponse response)
        {
            return statusCode == null
                ? response
                : new HttpResponse
                {
                    StatusCode = statusCode.Value,
                    Body = response.Body,
                    ContentType = response.ContentType,
                    Headers = response.Headers
                };
        }

        return HttpResponse.Json(result, statusCode ?? 200);
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException { InnerException: not null }
            ? exception.InnerException
            : exception;
    }

    private sealed record RouteEntry(object Instance, MethodInfo Method, PageAttribute Page, Regex Regex);
    private sealed record ErrorEntry(object Instance, MethodInfo Method, ErrorAttribute Error);
}
