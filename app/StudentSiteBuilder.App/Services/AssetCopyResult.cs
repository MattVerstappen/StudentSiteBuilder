namespace StudentSiteBuilder.App.Services;

public class AssetCopyResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = "";
    public string RelativePath { get; init; } = "";
    public string DestinationPath { get; init; } = "";

    public static AssetCopyResult Ok(string relativePath, string destinationPath)
    {
        return new AssetCopyResult
        {
            Success = true,
            RelativePath = relativePath,
            DestinationPath = destinationPath,
            Message = "Asset copied successfully."
        };
    }

    public static AssetCopyResult Fail(string message)
    {
        return new AssetCopyResult
        {
            Success = false,
            Message = message
        };
    }
}
