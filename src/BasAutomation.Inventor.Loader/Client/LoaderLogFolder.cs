using System.Text.Json;

namespace BasAutomation.Inventor.Loader.Client;

/// <summary>
/// Resolves the folder <c>loader.log</c> goes to: the add-in's own logs folder,
/// <c>%APPDATA%\&lt;AppConfig:AppDataFolder&gt;\logs</c>, so it sits next to the Serilog logs
/// and travels with a support report.
/// </summary>
/// <remarks>
/// The shim runs in the default ALC before the implementation loads, so it reads
/// <c>appsettings.json</c> with System.Text.Json instead of Microsoft.Extensions.Configuration.
/// Never throws: a missing or unreadable file or key falls back to
/// <c>%APPDATA%\BasAutomation\&lt;shim assembly name without ".Addin"&gt;\logs</c>.
/// </remarks>
public static class LoaderLogFolder
{
    /// <summary>Reads <c>appsettings.json</c> from <paramref name="runtimeDir"/> and resolves the logs folder.</summary>
    public static string For(string runtimeDir, string shimAssemblyName)
    {
        string? json = null;
        try
        {
            var path = Path.Combine(runtimeDir, "appsettings.json");
            if (File.Exists(path))
            {
                json = File.ReadAllText(path);
            }
        }
        catch
        {
            // Unreadable settings file - use the fallback.
        }

        return FromAppSettings(json, shimAssemblyName,
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
    }

    /// <summary>Resolves the logs folder from the <c>appsettings.json</c> text (null when absent).</summary>
    public static string FromAppSettings(string? appSettingsJson, string shimAssemblyName, string appDataRoot)
    {
        var appDataFolder = ReadAppDataFolder(appSettingsJson)
                            ?? Path.Combine("BasAutomation", StripAddinSuffix(shimAssemblyName));
        return Path.Combine(appDataRoot, appDataFolder, "logs");
    }

    private static string? ReadAppDataFolder(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions
            {
                AllowTrailingCommas = true,
                CommentHandling = JsonCommentHandling.Skip,
            });
            var value = Child(Child(doc.RootElement, "AppConfig"), "AppDataFolder");
            return value is { ValueKind: JsonValueKind.String } v && !string.IsNullOrWhiteSpace(v.GetString())
                ? v.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    // Configuration keys are case-insensitive, so match the way Microsoft.Extensions.Configuration does.
    private static JsonElement? Child(JsonElement? element, string name)
    {
        if (element is not { ValueKind: JsonValueKind.Object } obj)
        {
            return null;
        }

        foreach (var property in obj.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return property.Value;
            }
        }

        return null;
    }

    private static string StripAddinSuffix(string name)
    {
        const string suffix = ".Addin";
        return name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
            ? name.Substring(0, name.Length - suffix.Length)
            : name;
    }
}
