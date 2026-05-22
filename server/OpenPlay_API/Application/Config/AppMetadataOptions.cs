namespace OpenPlay_API.Application.Config;

public class AppMetadataOptions
{
    public static string AppMetadataSectionName = "AppSettings";

    public string Title { get; set; } = "";
    public string Version { get; set; } = "";
}
