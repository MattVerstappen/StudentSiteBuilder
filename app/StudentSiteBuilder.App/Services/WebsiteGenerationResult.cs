namespace StudentSiteBuilder.App.Services;

public class WebsiteGenerationResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = "";
    public string DestinationFolder { get; init; } = "";

    public static WebsiteGenerationResult Ok(string destinationFolder)
    {
        return new WebsiteGenerationResult
        {
            Success = true,
            DestinationFolder = destinationFolder,
            Message = "Website created successfully."
        };
    }

    public static WebsiteGenerationResult Fail(string message, string destinationFolder = "")
    {
        return new WebsiteGenerationResult
        {
            Success = false,
            DestinationFolder = destinationFolder,
            Message = message
        };
    }
}
