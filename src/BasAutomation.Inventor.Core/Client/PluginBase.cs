using System.Reflection;
using BasAutomation.Core;
using BasAutomation.Core.Contracts;
using BasAutomation.Logging;
using BasAutomation.UI.Services;
using BasAutomation.UI.Shell;
using Inventor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Base class for Inventor add-in plugins with dependency injection support.
/// <para>
/// Licensing, update checks and the support contact live in <c>PluginBase.Commercial.cs</c>,
/// reached through the optional partial hooks below. The public build leaves that file out,
/// and the compiler then drops the hook calls.
/// </para>
/// </summary>
public abstract partial class PluginBase : ApplicationAddInServer
{
    /// <summary>Sets <paramref name="licensed"/> to false when the add-in may not run.</summary>
    partial void CheckLicense(ref bool licensed);

    /// <summary>Runs once activation succeeded (the commercial build checks for updates).</summary>
    partial void OnActivated();

    /// <summary>Registers services the commercial build adds (licensing, updates, support).</summary>
    partial void AddCommercialServices(IServiceCollection services, IApplicationDataPath appConfig);

    /// <summary>Sets the support contact shown in the activation error dialog.</summary>
    partial void GetSupportContact(ref string contact);

    /// <summary>
    /// Sets the caption of the unhandled-UI-exception dialog. That dialog is shown by whichever
    /// add-in subscribed first, so it should name the vendor rather than one product.
    /// </summary>
    partial void GetUiErrorCaption(ref string caption);

    /// <summary>Sets <paramref name="defer"/> to true when another host runs this add-in instead.</summary>
    partial void DeferToSuite(ref bool defer);

    /// <summary>
    /// Gets the logger instance for this plugin.
    /// </summary>
    protected ILogger<PluginBase> logger = null!;

    /// <summary>
    /// Gets the unique client ID for this add-in.
    /// </summary>
    public abstract string AddInClientId { get; }

    #region Product identity

    /// <summary>
    /// Gets the product identifier. Identifies the add-in for licensing, update checks,
    /// docs and the support report.
    /// </summary>
    protected virtual string? ProductId => null;

    /// <summary>
    /// Gets the display name of the product (e.g., "Property Editor Pro").
    /// Used in logs and dialogs. Defaults to ProductId.
    /// </summary>
    protected virtual string ProductName => ProductId ?? "Add-in";

    /// <summary>
    /// The add-in's folder name under %APPDATA% (AppConfig.AppDataFolder), set when the host
    /// is built. Shared helpers use it to find the add-in's settings, logs and export files.
    /// </summary>
    public static string AppDataFolderName { get; private set; } = "BasAutomation";

    #endregion

    /// <summary>
    /// Gets the Inventor application instance.
    /// </summary>63
    protected Application? app;

    /// <summary>
    /// Gets the hosted application instance.
    /// </summary>
    protected IHost? appHost;

    private System.Windows.Threading.Dispatcher? uiDispatcher;
    private bool showingUiError;

    private string addinDirectory { get; } = Utilities.GetDllFolder(Assembly.GetExecutingAssembly());
    
    /// <summary>
    /// Called when the add-in is activated by Inventor.
    /// </summary>
    /// <param name="addInSiteObject">The add-in site object provided by Inventor.</param>
    /// <param name="firstTime">True if this is the first time the add-in is loaded.</param>
    public void Activate(ApplicationAddInSite addInSiteObject, bool firstTime)
    {
        app = addInSiteObject.Application;

        var defer = false;
        DeferToSuite(ref defer);
        if (defer)
        {
            app = null;
            return;
        }

        InventorClient.Initialize(app, AddInClientId);

        try
        {
            CreateHostedApp();

            LogEnvironment();

            var licensed = true;
            CheckLicense(ref licensed);
            if (!licensed)
            {
                try
                {
                    appHost?.Dispose();
                }
                catch
                {
                    // ignored
                }
                finally
                {
                    appHost = null;
                    app = null;
                }
                return; // Authentication failed, don't proceed
            }

            AttachUiExceptionSafetyNet();

            Initialize();

            if (firstTime)
            {
                AddToUserInterface();
            }

            if (ShouldStartHostedServices())
            {
                logger.LogInformation("Starting hosted services...");
                appHost!.Start();
            }
            else
            {
                logger.LogInformation("Hosted services start suppressed by {PluginType}", GetType().Name);
            }

            OnActivated();
        }
        catch (Exception ex)
        {
            DetachUiExceptionSafetyNet();

            try
            {
                appHost?.Dispose();
            }
            catch
            {
                // ignored
            }
            finally
            {
                appHost = null;
                app = null;
            }

            WriteActivationErrorLog(ex);
            OnActivationError(ex);
            throw;
        }
    }

    #region UI exception safety net

    /// <summary>
    /// Inventor's main thread runs one WPF dispatcher for the whole process. An exception
    /// that escapes a button click, command, Loaded handler or BeginInvoke callback on it
    /// terminates Inventor, taking the user's unsaved work with it. Every add-in subscribes;
    /// the first subscriber logs it and tells the user, the others see Handled and stay quiet.
    /// Exceptions thrown on a thread-pool thread are not covered: those still end the process.
    /// </summary>
    private void AttachUiExceptionSafetyNet()
    {
        uiDispatcher = System.Windows.Threading.Dispatcher.CurrentDispatcher;
        uiDispatcher.UnhandledException += OnUnhandledUiException;
    }

    private void DetachUiExceptionSafetyNet()
    {
        if (uiDispatcher != null)
        {
            uiDispatcher.UnhandledException -= OnUnhandledUiException;
            uiDispatcher = null;
        }
    }

    private void OnUnhandledUiException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        e.Handled = true;
        logger.LogError(e.Exception, "Unhandled UI exception");

        if (showingUiError)
        {
            return; // an exception storm must not stack dialogs
        }

        var contact = "";
        GetSupportContact(ref contact);
        var caption = "Unexpected error";
        GetUiErrorCaption(ref caption);

        showingUiError = true;
        try
        {
            System.Windows.MessageBox.Show(
                "An unexpected error occurred:\n\n" + e.Exception.Message +
                "\n\nThe error has been written to the log." +
                (contact.Length > 0 ? $" If the problem persists, please contact {contact}." : ""),
                caption,
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
        finally
        {
            showingUiError = false;
        }
    }

    #endregion

    /// <summary>
    /// One line at every start saying exactly what runs where, logged before the licence
    /// check so it is there even when activation stops. Support logs had neither the add-in
    /// version nor the Inventor update (2027.0 vs 2027.1 is invisible in the year alone),
    /// so every customer log needed a round of questions first.
    /// </summary>
    private void LogEnvironment()
    {
        var inventor = app!.SoftwareVersion;
        var addinVersion = GetType().Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        logger.LogInformation(
            "{ProductName} {AddinVersion} on Inventor {InventorName} ({Major}.{Minor}, build {Build}); " +
            "{OS}; .NET {Runtime}; culture {Culture}; machine {Machine}",
            ProductName, addinVersion, inventor.DisplayName, inventor.Major, inventor.Minor, inventor.BuildIdentifier,
            System.Runtime.InteropServices.RuntimeInformation.OSDescription,
            System.Environment.Version, System.Globalization.CultureInfo.CurrentCulture.Name,
            System.Environment.MachineName);
    }

    /// <summary>
    /// Writes activation errors to a log file in the AppData folder.
    /// </summary>
    /// <param name="ex">The exception that occurred during activation.</param>
    protected void WriteActivationErrorLog(Exception ex)
    {
        try
        {
            var appConfig = appHost?.Services.GetService(GetAppConfigType()) as IApplicationDataPath;
            var folder = appConfig != null
                ? LoggingHelpers.GetAppDataFolder(appConfig.AppDataFolder)
                : LoggingHelpers.GetAppDataFolder("BasAutomation");

            var logFile = System.IO.Path.Combine(folder, "activation-error.log");
            System.IO.File.WriteAllText(logFile, $"{DateTime.Now}\n{ex}\n{ex.StackTrace}");
        }
        catch
        {
            // Ignore errors writing the log
        }
    }

    /// <summary>
    /// Called when activation fails. Shows a standard error dialog with exception details.
    /// Override to customize the error UI.
    /// </summary>
    /// <param name="ex">The exception that caused the activation failure.</param>
    protected virtual void OnActivationError(Exception ex)
    {
        var contact = "";
        GetSupportContact(ref contact);

        System.Windows.MessageBox.Show(
            $"Something went wrong while initializing {ProductName}. " +
            (contact.Length > 0 ? $"Please contact {contact} for more information." : "") +
            "\n\nError information:" +
            $"\n{ex}",
            ProductName,
            System.Windows.MessageBoxButton.OK,
            System.Windows.MessageBoxImage.Error);
    }

    private void CreateHostedApp()
    {
        appHost = Host.CreateDefaultBuilder()
            .UseContentRoot(addinDirectory)
            .ConfigureAppConfiguration((_, builder) => ConfigureAppConfiguration(builder))
            .ConfigureServices((context, services) =>
            {
                // Get the app config type that implements IAppDataLocation
                var appConfigType = GetAppConfigType();

                // Get the app config from configuration
                var configSection = context.Configuration.GetSection(appConfigType.Name);
                var appConfig = configSection.Get(appConfigType) as IApplicationDataPath;

                if (appConfig == null)
                {
                    throw new InvalidOperationException($"Configuration section '{appConfigType.Name}' not found or does not implement IApplicationDataPath");
                }

                AppDataFolderName = appConfig.AppDataFolder;

                // add base services
                services.AddSingleton<ICoreLogger, SerilogCoreLogger>();
                services.AddSingleton<IWindowService, WindowService>();
                services.AddSingleton<IFileService, FileService>();

                AddCommercialServices(services, appConfig);

                // Configure window state service options
                services.Configure<WindowServiceOptions>(options =>
                {
                    options.StateDirectory = LoggingHelpers.GetAppDataFolder(appConfig.AppDataFolder);
                    options.EnableStatePersistence = true;
                });

                // add application specific services
                ConfigureServices(context, services);

                // Default shell status routing for Inventor-hosted plugins:
                // forwards every status/progress update to the WPF shell footer
                // AND mirrors it onto Inventor's native status-bar progress bar.
                // Registered after the addin's ConfigureServices so the bridge
                // wins regardless of any earlier IShellStatusService registration;
                // an addin that needs different behavior can re-register it after
                // base.ConfigureServices returns.
                services.TryAddSingleton<ShellStatusService>();
                services.AddSingleton<IShellStatusService>(sp =>
                    new InventorShellStatusBridge(sp.GetRequiredService<ShellStatusService>()));
            })
#if DEBUG
            // Validate lifetimes on EVERY debug run, not only when the hosting
            // environment happens to be Development (the default rule) — a
            // singleton consuming a scoped service must fail the first F5,
            // not lie dormant until a specific launch mode flips it fatal.
            .UseDefaultServiceProvider(o =>
            {
                o.ValidateScopes = true;
                o.ValidateOnBuild = true;
            })
#endif
            .Build();

        logger = appHost.Services.GetRequiredService<ILogger<PluginBase>>();
        appHost.ConfigureCoreLogger();

        logger.LogInformation("Host built successfully");
    }

    /// <summary>
    /// Gets the type of the application configuration class that implements IAppDataLocation.
    /// Override this to specify your app's configuration type.
    /// </summary>
    /// <returns>The Type of the configuration class.</returns>
    protected abstract Type GetAppConfigType();

    /// <summary>
    /// Adds extra configuration sources on top of the defaults (appsettings.json from the
    /// add-in directory, environment variables). No-op unless overridden.
    /// <para>
    /// Sources added here are applied LAST, so they win over appsettings.json. That is the
    /// point: appsettings.json ships inside the install folder, which is not user-writable
    /// and is replaced on every update, so anything a user can change has to live in a
    /// separate file layered on top (e.g. under %AppData%).
    /// </para>
    /// </summary>
    protected virtual void ConfigureAppConfiguration(IConfigurationBuilder builder) { }

    /// <summary>
    /// Adds the add-in's user interface elements to Inventor.
    /// </summary>
    protected abstract void AddToUserInterface();

    /// <summary>
    /// Performs initialization logic for the add-in.
    /// </summary>
    protected abstract void Initialize();

    /// <summary>
    /// Controls whether <see cref="IHost.Start"/> is called after initialization.
    /// Override to delay or skip hosted service startup (e.g., if activation is gated by custom licensing).
    /// </summary>
    protected virtual bool ShouldStartHostedServices() => true;

    /// <summary>
    /// Configures the dependency injection services for the add-in.
    /// </summary>
    /// <param name="context">The host builder context.</param>
    /// <param name="services">The service collection to configure.</param>
    public abstract void ConfigureServices(HostBuilderContext context, IServiceCollection services);

    #region ApplicationAddInServer implementation
    /// <summary>
    /// Called when the add-in is deactivated by Inventor.
    /// </summary>
    public virtual void Deactivate()
    {
        DetachUiExceptionSafetyNet();

        try
        {
            if (appHost != null)
            {
                logger?.LogInformation("Stopping hosted services...");
                appHost.StopAsync().GetAwaiter().GetResult();
            }
        }
        catch (Exception ex)
        {
            try
            {
                logger?.LogWarning(ex, "Error while stopping hosted services during Deactivate");
            }
            catch
            {
                // ignored
            }
        }
        finally
        {
            try
            {
                appHost?.Dispose();
            }
            catch
            {
                // ignored
            }

            appHost = null;
            app = null;
        }
    }

    /// <summary>
    /// Executes a command by ID.
    /// </summary>
    /// <param name="commandId">The ID of the command to execute.</param>
    public void ExecuteCommand(int commandId)
    {

    }

    /// <summary>
    /// Gets or sets the automation object exposed by the add-in.
    /// </summary>
    public virtual object Automation { get; set; } 
    #endregion
}
