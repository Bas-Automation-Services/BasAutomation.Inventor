namespace BasAutomation.Core.Contracts;

/// <summary>
/// Base interface for application configuration.
/// </summary>
public interface IApplicationDataPath
{
    /// <summary>
    /// Gets the application data folder where logs, settings, and state files are stored.
    /// </summary>
    string AppDataFolder { get; }
}