namespace StudentSiteBuilder.App.Models;

public sealed record ThemePreset(
    string ThemeName,
    string Theme,
    string PrimaryColor,
    string SecondaryColor,
    string AccentColor,
    string BackgroundColor,
    string SurfaceColor,
    string TextColor,
    string MutedTextColor,
    string HeadingFont,
    string BodyFont,
    string BorderRadius,
    string CardStyle);
