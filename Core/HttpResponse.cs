using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lab8Petruchik.Core;

public sealed class HttpResponse
{
    public int StatusCode { get; init; } = 200;
    public string ContentType { get; init; } = "application/json; charset=utf-8";
    public byte[] Body { get; init; } = [];
    public Dictionary<string, string> Headers { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public static JsonSerializerOptions JsonOptions { get; } = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static HttpResponse Json(object? data, int statusCode = 200)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(data, JsonOptions);
        return new HttpResponse
        {
            StatusCode = statusCode,
            Body = bytes
        };
    }

    public static HttpResponse Text(string text, int statusCode = 200, string contentType = "text/plain; charset=utf-8")
    {
        return new HttpResponse
        {
            StatusCode = statusCode,
            ContentType = contentType,
            Body = Encoding.UTF8.GetBytes(text)
        };
    }

    public static HttpResponse Binary(byte[] bytes, string contentType)
    {
        return new HttpResponse
        {
            StatusCode = 200,
            ContentType = contentType,
            Body = bytes
        };
    }

    public byte[] ToBytes()
    {
        var header = new StringBuilder();
        header.Append($"HTTP/1.1 {StatusCode} {StatusText(StatusCode)}\r\n");
        header.Append($"Content-Type: {ContentType}\r\n");
        header.Append($"Content-Length: {Body.Length}\r\n");
        header.Append("Connection: close\r\n");
        header.Append("Access-Control-Allow-Origin: *\r\n");

        foreach (var item in Headers)
        {
            header.Append($"{item.Key}: {item.Value}\r\n");
        }

        header.Append("\r\n");

        return Encoding.UTF8.GetBytes(header.ToString()).Concat(Body).ToArray();
    }

    private static string StatusText(int code)
    {
        return code switch
        {
            200 => "OK",
            201 => "Created",
            400 => "Bad Request",
            404 => "Not Found",
            405 => "Method Not Allowed",
            500 => "Internal Server Error",
            _ => "OK"
        };
    }
}
