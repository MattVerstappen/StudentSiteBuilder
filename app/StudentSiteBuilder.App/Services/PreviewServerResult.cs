namespace StudentSiteBuilder.App.Services;

public class PreviewServerResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = "";
    public string Url { get; init; } = "";
    public string RootFolder { get; init; } = "";
    public int Port { get; init; }

    public static PreviewServerResult Ok(string url, string rootFolder, int port)
    {
        return new PreviewServerResult
        {
            Success = true,
            Url = url,
            RootFolder = rootFolder,
            Port = port
        };
    }

    public static PreviewServerResult Fail(string message)
    {
        return new PreviewServerResult
        {
            Success = false,
            Message = message
        };
    }
}
