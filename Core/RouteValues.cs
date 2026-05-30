namespace Lab8Petruchik.Core;

public sealed class RouteValues
{
    public Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase);

    public string? this[string key] => Values.TryGetValue(key, out var value) ? value : null;
}
