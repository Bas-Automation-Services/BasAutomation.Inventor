using Microsoft.Extensions.DependencyInjection;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Base class for Inventor commands that need access to DI services.
/// The ServiceProvider is injected when the command is registered.
/// </summary>
public abstract class ServiceAwareInventorCommandBase : InventorCommandBase
{
    private IServiceProvider? serviceProvider;

    /// <summary>
    /// Gets the service provider. Throws if not initialized.
    /// </summary>
    protected IServiceProvider ServiceProvider
    {
        get
        {
            if (serviceProvider == null)
                throw new InvalidOperationException($"ServiceProvider not initialized for command {GetType().Name}. Ensure Initialize() was called.");

            return serviceProvider;
        }
    }

    /// <summary>
    /// Initializes the command with the service provider.
    /// Called by the plugin infrastructure when registering commands.
    /// </summary>
    internal void Initialize(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        OnInitialized();
    }

    /// <summary>
    /// Called after the service provider has been initialized.
    /// Override to perform any initialization that requires services.
    /// </summary>
    protected virtual void OnInitialized()
    {
    }

    /// <summary>
    /// Gets a required service from the DI container.
    /// </summary>
    protected T GetService<T>() where T : notnull
    {
        return ServiceProvider.GetRequiredService<T>();
    }

    /// <summary>
    /// Creates a new DI scope.
    /// </summary>
    protected IServiceScope CreateScope()
    {
        return ServiceProvider.CreateScope();
    }

    protected ServiceAwareInventorCommandBase()
    {

    }
}
