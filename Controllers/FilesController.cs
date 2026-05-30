using Lab8Petruchik.Attributes;
using Lab8Petruchik.Core;

namespace Lab8Petruchik.Controllers;

[Controller("files")]
public sealed class FilesController
{
    [Page("^/files/(?<file>[a-zA-Z0-9_.-]+)$", "GET", "Потоковая загрузка бинарных данных")]
    public object Download(HttpHeader header, object routeData)
    {
        var values = (RouteValues)routeData;
        var fileName = values["file"] ?? "";
        var root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
        var path = Path.Combine(root, fileName);

        if (!Path.GetFullPath(path).StartsWith(Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase)
            || !File.Exists(path))
        {
            throw new HttpException(404, "Binary file not found.");
        }

        return HttpResponse.Binary(File.ReadAllBytes(path), ContentType(fileName));
    }

    private static string ContentType(string fileName)
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".pdf" => "application/pdf",
            ".txt" => "text/plain; charset=utf-8",
            _ => "application/octet-stream"
        };
    }
}
