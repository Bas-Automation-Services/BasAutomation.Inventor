namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Helper methods for working with Inventor commands.
/// </summary>
public class CommandHelpers
{
    /// <summary>
    /// Produces a stable, Inventor-safe internal name from <paramref name="baseName"/>
    /// — strips whitespace and any character outside the ASCII alnum / dot / underscore
    /// set so the result is suitable as a ControlDefinition.InternalName (which Inventor
    /// uses to persist ribbon customisations across sessions).
    /// Stable on purpose: the previous implementation appended a fresh Guid which made
    /// every launch produce a different name, defeating ribbon persistence and forcing
    /// every consumer to override InternalName by hand.
    /// </summary>
    public static string CreateDefaultInternalName(string baseName)
    {
        if (string.IsNullOrWhiteSpace(baseName))
        {
            throw new ArgumentException("baseName must be non-empty.", nameof(baseName));
        }

        Span<char> buffer = stackalloc char[baseName.Length];
        var written = 0;
        foreach (var c in baseName)
        {
            if (char.IsLetterOrDigit(c) || c == '.' || c == '_')
            {
                buffer[written++] = c;
            }
        }
        return written == 0 ? baseName.Trim() : new string(buffer[..written]);
    }
}