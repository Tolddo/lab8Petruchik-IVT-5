using System.Net;
using System.Net.Sockets;

namespace Lab8Petruchik.Core;

public sealed class SocketHttpServer
{
    private readonly Router _router;
    private readonly IPAddress _host;
    private readonly int _port;

    public SocketHttpServer(Router router, string host, int port)
    {
        _router = router;
        _host = IPAddress.Parse(host);
        _port = port;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var listener = new TcpListener(_host, _port);
        listener.Start();

        Console.WriteLine($"HTTP сервер запущен: http://{_host}:{_port}/index");
        Console.WriteLine("Для остановки нажмите Ctrl+C.");

        while (!cancellationToken.IsCancellationRequested)
        {
            var client = await listener.AcceptTcpClientAsync(cancellationToken);
            _ = Task.Run(() => HandleClientAsync(client), cancellationToken);
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        using var _ = client;
        try
        {
            client.ReceiveTimeout = 5000;
            var request = await HttpRequestParser.ParseAsync(client);
            if (request == null)
            {
                return;
            }

            var response = await _router.HandleAsync(request);
            var bytes = response.ToBytes();
            await client.GetStream().WriteAsync(bytes);
        }
        catch (Exception exception)
        {
            var response = HttpResponse.Json(new
            {
                error = true,
                code = 500,
                message = exception.Message
            }, 500);

            await client.GetStream().WriteAsync(response.ToBytes());
        }
    }
}
