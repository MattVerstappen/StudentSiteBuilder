using StudentSiteBuilder.App.Models;

namespace StudentSiteBuilder.App.Services;

public class ThemePresetService
{
    private readonly Dictionary<string, ThemePreset> _presets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Neon Arcade"] = new ThemePreset(
            "Neon Arcade",
            "neon-arcade",
            "#7c3cff",
            "#00d9ff",
            "#ff3df2",
            "#090b18",
            "#15172b",
            "#f5f7ff",
            "#aab4d4",
            "Trebuchet MS",
            "Segoe UI",
            "14px",
            "glass"),
        ["Soft Studio"] = new ThemePreset(
            "Soft Studio",
            "soft-studio",
            "#c86b85",
            "#f2b8a2",
            "#7a9e7e",
            "#fff7f2",
            "#ffffff",
            "#2c2730",
            "#7a6f78",
            "Georgia",
            "Segoe UI",
            "18px",
            "soft"),
        ["Clean Resume"] = new ThemePreset(
            "Clean Resume",
            "clean-resume",
            "#2563eb",
            "#0f766e",
            "#475569",
            "#f8fafc",
            "#ffffff",
            "#0f172a",
            "#64748b",
            "Segoe UI",
            "Segoe UI",
            "8px",
            "minimal"),
        ["Pixel Terminal"] = new ThemePreset(
            "Pixel Terminal",
            "pixel-terminal",
            "#22c55e",
            "#38bdf8",
            "#facc15",
            "#07110b",
            "#0d1f14",
            "#dcfce7",
            "#86efac",
            "Courier New",
            "Courier New",
            "4px",
            "sharp"),
        ["Gallery Bloom"] = new ThemePreset(
            "Gallery Bloom",
            "gallery-bloom",
            "#d946ef",
            "#fb7185",
            "#14b8a6",
            "#fff1f8",
            "#ffffff",
            "#312433",
            "#7c657d",
            "Georgia",
            "Verdana",
            "20px",
            "soft"),
        ["Bold Indie"] = new ThemePreset(
            "Bold Indie",
            "bold-indie",
            "#ef4444",
            "#f59e0b",
            "#111827",
            "#fff7d6",
            "#ffffff",
            "#111827",
            "#4b5563",
            "Trebuchet MS",
            "Arial",
            "6px",
            "sharp")
    };

    public IReadOnlyList<string> PresetNames => [.. _presets.Keys];

    public ThemePreset DefaultPreset => _presets["Clean Resume"];

    public bool TryGetPreset(string name, out ThemePreset? preset)
    {
        return _presets.TryGetValue(name, out preset);
    }

    public string GetMatchingPresetName(string themeName, string themeKey)
    {
        foreach ((string presetName, ThemePreset preset) in _presets)
        {
            if (preset.ThemeName.Equals(themeName, StringComparison.OrdinalIgnoreCase)
                || preset.Theme.Equals(themeKey, StringComparison.OrdinalIgnoreCase))
            {
                return presetName;
            }
        }

        return DefaultPreset.ThemeName;
    }

    public ThemePreset? FindExactMatch(SiteSettings settings)
    {
        foreach (ThemePreset preset in _presets.Values)
        {
            if (ThemeValuesMatch(settings, preset))
            {
                return preset;
            }
        }

        return null;
    }

    public static bool ThemeValuesMatch(SiteSettings settings, ThemePreset preset)
    {
        return Same(settings.PrimaryColor, preset.PrimaryColor)
            && Same(settings.SecondaryColor, preset.SecondaryColor)
            && Same(settings.AccentColor, preset.AccentColor)
            && Same(settings.BackgroundColor, preset.BackgroundColor)
            && Same(settings.SurfaceColor, preset.SurfaceColor)
            && Same(settings.TextColor, preset.TextColor)
            && Same(settings.MutedTextColor, preset.MutedTextColor)
            && Same(settings.HeadingFont, preset.HeadingFont)
            && Same(settings.BodyFont, preset.BodyFont)
            && Same(settings.BorderRadius, preset.BorderRadius)
            && Same(settings.CardStyle, preset.CardStyle);
    }

    private static bool Same(string first, string second)
    {
        return string.Equals(first?.Trim(), second?.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
