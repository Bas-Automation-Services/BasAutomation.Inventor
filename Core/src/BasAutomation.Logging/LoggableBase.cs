namespace BasAutomation.Logging;

/// <summary>
/// Base class that provides logging functionality to derived classes.
/// Classes that need logging capabilities should inherit from this base class.
/// </summary>
/// <remarks>
/// This class provides a convenient way for derived classes to access logging functionality
/// without needing to inject or manage their own logger instances. The logger is retrieved
/// from the LoggerProvider and is shared across all instances of derived classes.
/// 
/// Important: The logger will be null until LoggerProvider.Configure() is called during
/// application initialization. Derived classes should check for null before using the logger
/// or ensure proper initialization order.
/// </remarks>
/// <example>
/// <code>
/// public class MyAutomationTask : LoggableBase
/// {
///     public void Execute()
///     {
///         logger?.LogInformation("Starting automation task");
///         
///         try
///         {
///             // Perform task logic
///             logger?.LogDebug("Task step 1 completed");
///             
///             // More logic
///             logger?.LogInformation("Automation task completed successfully");
///         }
///         catch (Exception ex)
///         {
///             logger?.LogError("Automation task failed", ex);
///             throw;
///         }
///     }
/// }
/// </code>
/// </example>
public class LoggableBase
{
    /// <summary>
    /// Static logger instance shared by all derived classes.
    /// </summary>
    /// <remarks>
    /// This logger is retrieved from the LoggerProvider during class initialization.
    /// It may be null if the LoggerProvider has not been configured yet.
    /// Always use null-conditional operator (?.) when accessing the logger to avoid
    /// NullReferenceException in cases where logging is not yet initialized.
    /// 
    /// The logger is protected to allow derived classes to access it directly,
    /// and static to ensure a single instance is shared across all derived types.
    /// </remarks>
    protected static ICoreLogger? logger = LoggerProvider.GetLogger();
}