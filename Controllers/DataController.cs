using System.Text.Json;
using Lab8Petruchik.Attributes;
using Lab8Petruchik.Core;

namespace Lab8Petruchik.Controllers;

[Controller("data")]
public sealed class DataController
{
    private readonly AppServices _services;

    public DataController(AppServices services)
    {
        _services = services;
    }

    [Page("^/get/(?<table>[a-z_]+)(?:/(?<id>\\d+))?$", "GET", "Получение данных из таблицы")]
    public Task<object> Get(HttpHeader header, object routeData)
    {
        var values = (RouteValues)routeData;
        var table = values["table"] ?? "";
        var id = ParseOptionalId(values["id"]);

        return _services.Repository.GetAsync(table, id);
    }

    [Page("^/update/(?<table>[a-z_]+)/(?<id>\\d+)$", "POST", "Обновление записи по id")]
    public Task<object> Update(HttpHeader header, object routeData)
    {
        var values = (RouteValues)routeData;
        var table = values["table"] ?? "";
        var id = ParseRequiredId(values["id"]);
        var data = ParseBody(header);

        return _services.Repository.UpdateAsync(table, id, data);
    }

    [Page("^/delete/(?<table>[a-z_]+)/(?<id>\\d+)$", "GET", "Удаление записи по id")]
    public Task<object> Delete(HttpHeader header, object routeData)
    {
        var values = (RouteValues)routeData;
        var table = values["table"] ?? "";
        var id = ParseRequiredId(values["id"]);

        return _services.Repository.DeleteAsync(table, id);
    }

    private static long? ParseOptionalId(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return ParseRequiredId(value);
    }

    private static long ParseRequiredId(string? value)
    {
        if (!long.TryParse(value, out var id))
        {
            throw new HttpException(400, "Invalid id.");
        }

        return id;
    }

    private static Dictionary<string, object?> ParseBody(HttpHeader header)
    {
        if (header.Form.Count > 0)
        {
            return header.Form.ToDictionary(item => item.Key, item => (object?)item.Value, StringComparer.OrdinalIgnoreCase);
        }

        if (string.IsNullOrWhiteSpace(header.Body))
        {
            throw new HttpException(400, "POST body is empty.");
        }

        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var json = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(header.Body);

        if (json == null)
        {
            throw new HttpException(400, "Invalid JSON body.");
        }

        foreach (var item in json)
        {
            result[item.Key] = ConvertJson(item.Value);
        }

        return result;
    }

    private static object? ConvertJson(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number when element.TryGetInt64(out var longValue) => longValue,
            JsonValueKind.Number when element.TryGetDecimal(out var decimalValue) => decimalValue,
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            _ => element.ToString()
        };
    }
}
