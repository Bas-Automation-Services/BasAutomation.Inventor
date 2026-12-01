namespace BasAutomation.Logging;

/// <summary>
/// Provides a centralized access point for the core logger instance throughout the application.
/// This static class implements a simple service locator pattern for logging.
/// </summary>
/// <remarks>
/// The LoggerProvider must be configured with an ICoreLogger implementation before use.
/// This is typically done during application startup after dependency injection is configured.
/// 
/// This pattern allows core framework components to access logging functionality without
/// requiring dependency injection, which is useful for static classes or scenarios where
/// constructor injection is not practical.
/// 
/// Thread Safety: The Configure method should only be called once during application startup.
/// The GetLogger method is thread-safe after configuration.
/// </remarks>
/// <example>
/// <code>
/// // During application startup:
/// var host = Host.CreateDefaultBuilder(args)
///     .ConfigureServices(services =>
///     {
///         services.AddSingleton&lt;ICoreLogger, SerilogCoreLogger&gt;();
///     })
///     .Build();
/// 
/// // Configure the logger provider
/// var coreLogger = host.Services.GetRequiredService&lt;ICoreLogger&gt;();
/// LoggerProvider.Configure(coreLogger);
/// 
/// // Later in the application:
/// var logger = LoggerProvider.GetLogger();
/// logger?.LogInformation("Application started");
/// </code>
/// </example>
public static class LoggerProvider
{
    /// <summary>
    /// The configured logger instance. Null until Configure is called.
    /// </summary>
    private static ICoreLogger? logger;

    /// <summary>
    /// Configures the LoggerProvider with the specified logger instance.
    /// </summary>
    /// <param name="logger">The ICoreLogger implementation to use throughout the application.</param>
    /// <remarks>
    /// This method should be called once during application startup, after the dependency
    /// injection container is configured but before any logging is attempted.
    /// 
    /// Calling this method multiple times will replace the previous logger instance,
    /// which may cause inconsistent logging behavior if done after the application has started.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when logger parameter is null.</exception>
    public static void Configure(ICoreLogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger, nameof(logger));
        LoggerProvider.logger = logger;
    }

    /// <summary>
    /// Retrieves the configured logger instance.
    /// </summary>
    /// <returns>The configured ICoreLogger instance.</returns>
    /// <remarks>
    /// This method will throw an InvalidOperationException if called before Configure.
    /// In scenarios where logging is optional, consider checking for null after calling
    /// this method rather than catching the exception.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Thrown when called before Configure has been called to set up the logger.
    /// </exception>
    /// <example>
    /// <code>
    /// // Safe usage pattern:
    /// try
    /// {
    ///     var logger = LoggerProvider.GetLogger();
    ///     logger?.LogInformation("Operation completed");
    /// }
    /// catch (InvalidOperationException)
    /// {
    ///     // Handle the case where logging is not configured
    ///     Console.WriteLine("Logging not configured");
    /// }
    /// 
    /// // Alternative pattern for optional logging:
    /// var logger = LoggerProvider.GetLogger();
    /// logger?.LogInformation("This won't throw but may not log if not configured");
    /// </code>
    /// </example>
    public static ICoreLogger? GetLogger()
    {
        if (logger == null)
        {
            throw new InvalidOperationException("Logger not configured. Call Configure first.");
        }

        return logger;
    }
}