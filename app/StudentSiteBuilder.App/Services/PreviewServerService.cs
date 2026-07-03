using System.IO;
using System.Net;
using System.Net.Sockets;

namespace StudentSiteBuilder.App.Services;

public class PreviewServerService
{
    private HttpListener? _listener;
    private CancellationTokenSource? _cancellation;
    private string _rootFolder = "";
    private int _port;

    public Task<PreviewServerResult> StartAsync(string websiteFolder)
    {
        if (string.IsNullOrWhiteSpace(websiteFolder) || !Directory.Exists(websiteFolder))
        {
            return Task.FromResult(PreviewServerResult.Fail("Choose a valid website folder before opening the preview."));
        }

        string fullRoot = Path.GetFullPath(websiteFolder);
        if (_listener?.IsListening == true && PathsAreSame(_rootFolder, fullRoot))
        {
            return Task.FromResult(PreviewServerResult.Ok(BuildPreviewUrl(_port), _rootFolder, _port));
        }

        Stop();

        try
        {
            _port = GetAvailablePort();
            _rootFolder = fullRoot;
            _cancellation = new CancellationTokenSource();
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://localhost:{_port}/");
            _listener.Start();
            _ = Task.Run(() => ListenAsync(_cancellation.Token));

            return Task.FromResult(PreviewServerResult.Ok(BuildPreviewUrl(_port), _rootFolder, _port));
        }
        catch (Exception ex)
        {
            Stop();
            return Task.FromResult(PreviewServerResult.Fail($"The local preview server could not start. You can preview manually by running python -m http.server 8000 from the selected website folder. Details: {ex.Message}"));
        }
    }

    public void Stop()
    {
        try
        {
            _cancellation?.Cancel();
            _listener?.Stop();
            _listener?.Close();
        }
        catch
        {
            // Preview cleanup should never interrupt editing in the app.
        }
        finally
        {
            _listener = null;
            _cancellation?.Dispose();
            _cancellation = null;
            _rootFolder = "";
            _port = 0;
        }
    }

    private async Task ListenAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && _listener?.IsListening == true)
        {
            try
            {
                HttpListenerContext context = await _listener.GetContextAsync();
                _ = Task.Run(() => ServeRequestAsync(context), cancellationToken);
            }
            catch when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (HttpListenerException)
            {
                break;
            }
            catch
            {
                // Keep the preview server alive for later requests.
            }
        }
    }

    private async Task ServeRequestAsync(HttpListenerContext context)
    {
        try
        {
            string relativePath = GetRelativeRequestPath(context.Request.Url?.AbsolutePath);
            string filePath = Path.GetFullPath(Path.Combine(_rootFolder, relativePath));

            if (!IsSubfolderOrSame(filePath, _rootFolder) || !File.Exists(filePath))
            {
                context.Response.StatusCode = 404;
                await WriteTextAsync(context.Response, "File not found.");
                return;
            }

            context.Response.ContentType = GetContentType(filePath);
            context.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
            context.Response.Headers["Pragma"] = "no-cache";
            context.Response.Headers["Expires"] = "0";

            byte[] bytes = await File.ReadAllBytesAsync(filePath);
            context.Response.ContentLength64 = bytes.Length;
            await context.Response.OutputStream.WriteAsync(bytes);
        }
        catch
        {
            if (context.Response.OutputStream.CanWrite)
            {
                context.Response.StatusCode = 500;
                await WriteTextAsync(context.Response, "The preview server could not read this file.");
            }
        }
        finally
        {
            context.Response.OutputStream.Close();
        }
    }

    private static async Task WriteTextAsync(HttpListenerResponse response, string message)
    {
        response.ContentType = "text/plain";
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(message);
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes);
    }

    private static string GetRelativeRequestPath(string? requestPath)
    {
        string path = string.IsNullOrWhiteSpace(requestPath) || requestPath == "/"
            ? AppConstants.IndexHtml
            : WebUtility.UrlDecode(requestPath.TrimStart('/')).Replace('/', Path.DirectorySeparatorChar);

        return path;
    }

    private static int GetAvailablePort()
    {
        using TcpListener listener = new(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private static string BuildPreviewUrl(int port)
    {
        return $"http://localhost:{port}/index.html?v={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
    }

    private static string GetContentType(string filePath)
    {
        return Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".html" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".js" => "application/javascript; charset=utf-8",
            ".json" => "application/json; charset=utf-8",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            ".svg" => "image/svg+xml",
            ".pdf" => "application/pdf",
            ".txt" => "text/plain; charset=utf-8",
            _ => "application/octet-stream"
        };
    }

    private static bool PathsAreSame(string firstPath, string secondPath)
    {
        return string.Equals(
            Path.TrimEndingDirectorySeparator(firstPath),
            Path.TrimEndingDirectorySeparator(secondPath),
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSubfolderOrSame(string possibleChildPath, string possibleParentPath)
    {
        string child = Path.TrimEndingDirectorySeparator(possibleChildPath);
        string parent = Path.TrimEndingDirectorySeparator(possibleParentPath);
        return child.Equals(parent, StringComparison.OrdinalIgnoreCase)
            || child.StartsWith(parent + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    }
}
