using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BasAutomation.Logging;

/// <summary>
/// Provides extension methods for configuring logging in the application.
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Configures the core logger for the application by retrieving the ICoreLogger service
    /// and setting it as the global logger provider.
    /// </summary>
    /// <param name="host">The IHost instance containing the configured services.</param>
    /// <remarks>
    /// This method should be called after the host is built but before the application starts.
    /// It ensures that the core logging infrastructure is properly initialized and available
    /// throughout the application lifecycle.
    /// </remarks>
    /// <example>
    /// <code>
    /// var host = Host.CreateDefaultBuilder(args)
    ///     .ConfigureServices(services =>
    ///     {
    ///         services.AddSingleton&lt;ICoreLogger, SerilogCoreLogger&gt;();
    ///     })
    ///     .Build();
    /// 
    /// host.ConfigureCoreLogger();
    /// host.Run();
    /// </code>
    /// </example>
    public static void ConfigureCoreLogger(this IHost host)
    {
        // Retrieve the ICoreLogger implementation from the dependency injection container
        var logger = host.Services.GetRequiredService<ICoreLogger>();

        // Configure the global LoggerProvider with the retrieved logger instance
        // This makes the logger available throughout the application via LoggerProvider
        LoggerProvider.Configure(logger);
    }
}