using Microsoft.Extensions.Logging;

namespace BasAutomation.Logging;

/// <summary>
/// Implementation of ICoreLogger that forwards core logging messages to the application's configured ILogger.
/// This class acts as a bridge between the core logging interface and the actual logging implementation (Serilog).
/// </summary>
/// <remarks>
/// This logger automatically prefixes all messages with "[Core] " to distinguish core framework
/// messages from application-specific log entries. This helps with log filtering and analysis.
/// </remarks>
/// <example>
/// <code>
/// // Registration in DI container
/// services.AddSingleton&lt;ICoreLogger, SerilogCoreLogger&gt;();
/// 
/// // Usage
/// var coreLogger = serviceProvider.GetService&lt;ICoreLogger&gt;();
/// coreLogger.LogInformation("System initialized"); // Logs: "[Core] System initialized"
/// </code>
/// </example>
public class SerilogCoreLogger(ILogger<SerilogCoreLogger> logger) : ICoreLogger
{
    /// <summary>
    /// The underlying ILogger instance used for actual logging operations.
    /// </summary>
    private readonly ILogger logger = logger;

    /// <summary>
    /// Prefix added to all log messages to identify them as core framework messages.
    /// </summary>
    private const string prefix = "[Core] ";

    /// <summary>
    /// Logs an informational message. Use for general operational information.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <remarks>
    /// Information level should be used for tracking the general flow of the application.
    /// These messages should have long-term value.
    /// </remarks>
    /// <example>
    /// <code>
    /// coreLogger.LogInformation("Service started successfully");
    /// // Output: [Information] (Core) Service started successfully
    /// </code>
    /// </example>
    public void LogInformation(string message)
    {
        logger.LogInformation(prefix + message);
    }

    /// <summary>
    /// Logs a warning message. Use for potentially harmful situations or recoverable errors.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <remarks>
    /// Warning level should be used for events that are unexpected but not necessarily errors.
    /// The application can continue, but the issue should be investigated.
    /// </remarks>
    /// <example>
    /// <code>
    /// coreLogger.LogWarning("Configuration file not found, using defaults");
    /// // Output: [Warning] (Core) Configuration file not found, using defaults
    /// </code>
    /// </example>
    public void LogWarning(string message)
    {
        logger.LogWarning(prefix + message);
    }

    /// <summary>
    /// Logs an error message with an associated exception. Use for error events that may still allow the application to continue.
    /// </summary>
    /// <param name="message">The error message to log.</param>
    /// <param name="ex">The exception associated with the error.</param>
    /// <remarks>
    /// Error level should be used for events that are definitely problems and may require intervention.
    /// The exception details will be included in the log output for debugging purposes.
    /// </remarks>
    /// <example>
    /// <code>
    /// try
    /// {
    ///     // Some operation
    /// }
    /// catch (Exception ex)
    /// {
    ///     coreLogger.LogError("Failed to process request", ex);
    ///     // Output: [Error] (Core) Failed to process request
    ///     // [Exception details follow]
    /// }
    /// </code>
    /// </example>
    public void LogError(string message, Exception ex)
    {
        logger.LogError(ex, prefix + message);
    }

    /// <summary>
    /// Logs a debug message. Use for detailed information typically only of interest when debugging.
    /// </summary>
    /// <param name="message">The debug message to log.</param>
    /// <remarks>
    /// Debug level should be used for information that is diagnostically helpful to developers.
    /// These messages are typically not included in production logs due to their volume.
    /// </remarks>
    /// <example>
    /// <code>
    /// coreLogger.LogDebug($"Processing item {itemId} with value {value}");
    /// // Output: [Debug] (Core) Processing item 123 with value 456
    /// </code>
    /// </example>
    public void LogDebug(string message)
    {
        logger.LogDebug(prefix + message);
    }
}