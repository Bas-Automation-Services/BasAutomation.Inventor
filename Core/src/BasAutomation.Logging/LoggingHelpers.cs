using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;

namespace BasAutomation.Logging;

/// <summary>
/// Provides helper methods for configuring and setting up Serilog-based logging infrastructure.
/// </summary>
public class LoggingHelpers
{
    /// <summary>
    /// Retrieves the full path to a folder within the user's application data directory (Roaming).
    /// </summary>
    /// <param name="appDataFolderName">The name of the folder to create/access within the AppData\Roaming directory.</param>
    /// <returns>The full path to the specified folder in the user's AppData\Roaming directory.</returns>
    /// <remarks>
    /// This method does not create the directory if it doesn't exist. It only returns the path.
    /// The returned path will be in the format: C:\Users\{Username}\AppData\Roaming\{appDataFolderName}
    /// </remarks>
    /// <example>
    /// <code>
    /// var logPath = GetAppDataFolder("MyApplication");
    /// // Returns: C:\Users\CurrentUser\AppData\Roaming\MyApplication
    /// </code>
    /// </example>
    public static string GetAppDataFolder(string appDataFolderName)
    {
        // Get the roaming application data folder for the current user
        var roamingFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        // Combine with the specified folder name to create the full path
        var appDataFolder = Path.Combine(roamingFolder, appDataFolderName);
        Directory.CreateDirectory(appDataFolder);
        return appDataFolder;
    }

    /// <summary>
    /// Configures and adds Serilog logging to the service collection with a custom log directory.
    /// </summary>
    /// <param name="services">The IServiceCollection to add logging services to.</param>
    /// <param name="directory">The directory path where log files will be stored.</param>
    /// <param name="logFileBaseName">Optional base name for the log file (e.g. "batchpublisher"). When set, the rolling file is "<paramref name="directory"/>\logs\{name}.txt". When null, falls back to the legacy "logs\.txt" pattern.</param>
    /// <param name="minimumLevel">Global minimum level for the logger (default Debug — same as the legacy behavior).</param>
    /// <param name="fileMinimumLevel">Minimum level the rolling file sink writes (default Information — same as the legacy behavior).</param>
    /// <remarks>
    /// This method configures Serilog with the following settings:
    /// - Trace sink (for debugging) restricted to Debug+
    /// - Rolling file sink with daily rotation
    /// - LogContext enrichment (forwards scope properties from .NET ILogger)
    /// </remarks>
    public static void AddLogging(
        IServiceCollection services,
        string directory,
        string? logFileBaseName = null,
        LogEventLevel minimumLevel = LogEventLevel.Debug,
        LogEventLevel fileMinimumLevel = LogEventLevel.Information)
    {
        var fileName = string.IsNullOrEmpty(logFileBaseName) ? string.Empty : logFileBaseName;

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(minimumLevel)
            .Enrich.FromLogContext()
            .WriteTo.Trace(
                restrictedToMinimumLevel: LogEventLevel.Debug,
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} '{Message:lj}'{NewLine}{Exception}")
            .WriteTo.File(
                Path.Combine(directory, "logs", $"{fileName}.txt"),
                rollingInterval: RollingInterval.Day,
                restrictedToMinimumLevel: fileMinimumLevel)
            .CreateLogger();

        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.ClearProviders();
            loggingBuilder.AddSerilog(dispose: true);
        });

        Log.Logger.Information("Logging initialized");
    }

    /// <summary>
    /// Configures and adds Serilog logging to the service collection using the default application data directory.
    /// </summary>
    /// <param name="services">The IServiceCollection to add logging services to.</param>
    /// <remarks>
    /// This overload automatically determines the log directory based on the entry assembly name.
    /// The log files will be stored in: %APPDATA%\Roaming\{AssemblyName}\logs\
    /// 
    /// This is useful for applications that want a standard logging location without 
    /// manually specifying the directory path.
    /// </remarks>
    /// <example>
    /// <code>
    /// // In Startup.cs or Program.cs
    /// services.AddLogging();
    /// // If the application is named "MyApp", logs will be stored in:
    /// // C:\Users\{Username}\AppData\Roaming\MyApp\logs\
    /// </code>
    /// </example>
    public static void AddLogging(IServiceCollection services)
    {
        var assembly = Assembly.GetEntryAssembly();
        var projectName = assembly.GetName().Name;

        // Get the application data folder path based on the project name
        var directory = GetAppDataFolder(projectName);

        // Call the overload with the determined directory
        AddLogging(services, directory);
    }

    /// <summary>
    /// Configures and adds Serilog logging to the service collection using a specified subdirectory within the application data directory.
    /// </summary>
    /// <param name="services">The IServiceCollection to add logging services to.</param>
    /// <param name="dirName">The name of the subdirectory to create/access within the AppData\Roaming directory.</param>
    /// <remarks>
    /// This method allows for organizing logs into specific subdirectories for better management.
    /// </remarks>
    public static void AddLoggingInSubDirectory(
        IServiceCollection services,
        string dirName,
        string? logFileBaseName = null,
        LogEventLevel minimumLevel = LogEventLevel.Debug,
        LogEventLevel fileMinimumLevel = LogEventLevel.Information)
    {
        var directory = GetAppDataFolder(dirName);

        AddLogging(services, directory, logFileBaseName, minimumLevel, fileMinimumLevel);
    }
}
