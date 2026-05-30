namespace Lab8Petruchik.Core;

public sealed class HttpHeader
{
    public string Method { get; init; } = "GET";
    public string Path { get; init; } = "/";
    public string Version { get; init; } = "HTTP/1.1";
    public string Body { get; init; } = "";
    public string Client { get; init; } = "";
    public Dictionary<string, string> Headers { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> Query { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> Form { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public string? GetHeader(string name)
    {
        return Headers.TryGetValue(name, out var value) ? value : null;
    }
}
