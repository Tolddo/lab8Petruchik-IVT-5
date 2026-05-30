using System.Net.Sockets;
using System.Text;

namespace Lab8Petruchik.Core;

public static class HttpRequestParser
{
    public static async Task<HttpHeader?> ParseAsync(TcpClient client)
    {
        var stream = client.GetStream();
        var data = new MemoryStream();
        var buffer = new byte[8192];
        var headerEnd = -1;

        while (headerEnd < 0)
        {
            var read = await stream.ReadAsync(buffer);
            if (read <= 0)
            {
                return null;
            }

            data.Write(buffer, 0, read);
            headerEnd = FindHeaderEnd(data.GetBuffer(), (int)data.Length);

            if (data.Length > 1024 * 1024)
            {
                throw new HttpException(400, "Request header is too large.");
            }
        }

        var bytes = data.ToArray();
        var headerText = Encoding.UTF8.GetString(bytes, 0, headerEnd);
        var lines = headerText.Split("\r\n", StringSplitOptions.None);
        var first = lines[0].Split(' ', 3);

        if (first.Length < 3)
        {
            throw new HttpException(400, "Invalid HTTP request.");
        }

        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 1; i < lines.Length; i++)
        {
            var index = lines[i].IndexOf(':');
            if (index > 0)
            {
                headers[lines[i][..index].Trim()] = lines[i][(index + 1)..].Trim();
            }
        }

        var contentLength = headers.TryGetValue("Content-Length", out var lengthText)
            && int.TryParse(lengthText, out var length)
                ? length
                : 0;

        var bodyStart = headerEnd + 4;
        var body = new MemoryStream();

        if (bytes.Length > bodyStart)
        {
            body.Write(bytes, bodyStart, bytes.Length - bodyStart);
        }

        while (body.Length < contentLength)
        {
            var need = Math.Min(buffer.Length, contentLength - (int)body.Length);
            var read = await stream.ReadAsync(buffer.AsMemory(0, need));
            if (read <= 0)
            {
                break;
            }

            body.Write(buffer, 0, read);
        }

        var target = first[1];
        var path = target;
        var query = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var queryIndex = target.IndexOf('?');
        if (queryIndex >= 0)
        {
            path = target[..queryIndex];
            query = ParsePairs(target[(queryIndex + 1)..]);
        }

        var bodyText = Encoding.UTF8.GetString(body.ToArray());
        var form = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (headers.TryGetValue("Content-Type", out var contentType)
            && contentType.Contains("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
        {
            form = ParsePairs(bodyText);
        }

        return new HttpHeader
        {
            Method = first[0].ToUpperInvariant(),
            Path = Uri.UnescapeDataString(path),
            Version = first[2],
            Headers = headers,
            Body = bodyText,
            Query = query,
            Form = form,
            Client = client.Client.RemoteEndPoint?.ToString() ?? ""
        };
    }

    private static int FindHeaderEnd(byte[] bytes, int length)
    {
        for (var i = 0; i < length - 3; i++)
        {
            if (bytes[i] == 13 && bytes[i + 1] == 10 && bytes[i + 2] == 13 && bytes[i + 3] == 10)
            {
                return i;
            }
        }

        return -1;
    }

    private static Dictionary<string, string> ParsePairs(string value)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in value.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            var key = UrlDecode(parts[0]);
            var itemValue = parts.Length > 1 ? UrlDecode(parts[1]) : "";
            result[key] = itemValue;
        }

        return result;
    }

    private static string UrlDecode(string value)
    {
        return Uri.UnescapeDataString(value.Replace("+", " "));
    }
}
