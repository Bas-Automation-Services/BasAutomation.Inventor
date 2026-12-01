using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace BasAutomation.Core;

/// <summary>
/// The one serializer for settings, profiles and other user files: System.Text.Json with
/// <see cref="Options"/>. Every settings path in the shared library goes through here so a file
/// is always written and read the same way.
/// </summary>
/// <remarks>
/// <see cref="Options"/> also reads the files the earlier Newtonsoft-based code wrote: property
/// names match case-insensitively, enums are read by name or number, numbers may be quoted, and
/// comments and trailing commas are allowed, and a missing <c>required</c> member keeps its default.
/// Enums are written by name.
/// <para>Collections are replaced on load, never appended to their initializer defaults.</para>
/// </remarks>
public static class Json
{
    /// <summary>Shared settings options. Read-only; use <see cref="CreateOptions"/> to add converters.</summary>
    public static JsonSerializerOptions Options { get; } = CreateOptions(readOnly: true);

    /// <summary>A mutable copy of <see cref="Options"/> for callers that need extra converters or modifiers.</summary>
    public static JsonSerializerOptions CreateOptions() => CreateOptions(readOnly: false);

    private static JsonSerializerOptions CreateOptions(bool readOnly)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals,
            IncludeFields = true,
            Converters = { new JsonStringEnumConverter() },
            // A `required` member missing from an older file keeps its default, as with Newtonsoft,
            // instead of failing the whole file and dropping the user's settings.
            TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { IgnoreRequired } },
        };
        if (readOnly)
            options.MakeReadOnly(populateMissingResolver: true);
        return options;
    }

    private static void IgnoreRequired(JsonTypeInfo typeInfo)
    {
        foreach (var property in typeInfo.Properties)
            property.IsRequired = false;
    }

    /// <summary>Writes <paramref name="obj"/> to <paramref name="filename"/>, overwriting it.</summary>
    public static void Save<T>(this T obj, string filename, JsonSerializerOptions? options = null)
        => File.WriteAllText(filename, ToJson(obj, options));

    /// <summary>Reads <paramref name="filename"/> as <typeparamref name="T"/>.</summary>
    public static T? Load<T>(this string filename, JsonSerializerOptions? options = null)
        => Deserialize<T>(File.ReadAllText(filename), options);

    /// <summary>
    /// Parses <paramref name="json"/> as <typeparamref name="T"/>; default for an
    /// empty text (e.g. a settings file cut short by a crash), as before, so
    /// callers fall back to their defaults instead of failing to start.
    /// </summary>
    public static T? Deserialize<T>(this string json, JsonSerializerOptions? options = null)
        => string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, options ?? Options);

    /// <summary>Serializes <paramref name="obj"/> to indented JSON.</summary>
    public static string ToJson<T>(this T obj, JsonSerializerOptions? options = null)
        => JsonSerializer.Serialize(obj, options ?? Options);
}
