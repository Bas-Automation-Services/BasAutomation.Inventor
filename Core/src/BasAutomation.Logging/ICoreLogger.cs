namespace BasAutomation.Logging;

/// <summary>
/// Defines the core logging interface for the BasAutomation framework.
/// This interface provides a simplified logging API that can be implemented by various logging providers.
/// </summary>
/// <remarks>
/// This interface abstracts the logging functionality to allow the core framework to log messages
/// without depending on a specific logging implementation. Implementations of this interface
/// should handle the actual logging to various outputs (file, console, etc.).
/// 
/// The interface follows standard logging levels:
/// - Information: General operational information
/// - Warning: Potentially harmful situations
/// - Debug: Detailed information for debugging
/// - Error: Error events that may still allow the application to continue
/// </remarks>
public interface ICoreLogger
{
    /// <summary>
    /// Logs an informational message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <remarks>
    /// Use this method for general operational information that has long-term value.
    /// Information logs should track the general flow of the application.
    /// </remarks>
    void LogInformation(string message);

    /// <summary>
    /// Logs a warning message.
    /// </summary>
    /// <param name="message">The warning message to log.</param>
    /// <remarks>
    /// Use this method for events that are unexpected but not necessarily errors.
    /// Warnings indicate that something unusual happened, but the application can continue.
    /// Examples include deprecated API usage, poor performance, or recoverable errors.
    /// </remarks>
    void LogWarning(string message);

    /// <summary>
    /// Logs a debug message.
    /// </summary>
    /// <param name="message">The debug message to log.</param>
    /// <remarks>
    /// Use this method for detailed information that is typically only of interest when debugging.
    /// Debug logs are usually disabled in production environments due to their volume.
    /// Include contextual information that would help diagnose issues.
    /// </remarks>
    void LogDebug(string message);

    /// <summary>
    /// Logs an error message with an optional exception.
    /// </summary>
    /// <param name="message">The error message to log.</param>
    /// <param name="ex">The exception associated with the error. Optional.</param>
    /// <remarks>
    /// Use this method for error events that may still allow the application to continue running.
    /// Always include the exception when available to provide stack trace information.
    /// The error message should describe what operation failed, not just repeat the exception message.
    /// </remarks>
    void LogError(string message, Exception? ex = null);
}