using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BasAutomation.UI.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Declares a page (view-model -> WPF page) once. The registration is picked up by
    /// whatever <see cref="IPageService"/> the host composes — standalone or suite — so
    /// there is no separate per-host wiring to keep in sync (or forget).
    /// </summary>
    public static IServiceCollection AddPage<TVm, TPage>(this IServiceCollection services)
        where TVm : ObservableObject
        where TPage : Page
    {
        services.AddSingleton(new PageRegistration(typeof(TVm), typeof(TPage)));
        return services;
    }

    /// <summary>
    /// Registers the per-scope UI services every addin needs:
    /// <see cref="INavigationService"/> and <see cref="IDialogService"/>.
    /// Uses <c>TryAdd</c> so callers that have already wired their own
    /// implementations win.
    /// </summary>
    /// <remarks>
    /// Singletons that every addin also needs (<c>ICoreLogger</c>,
    /// <c>IFileService</c>, <c>IWindowService</c>, <c>ShellStatusService</c> /
    /// <c>IShellStatusService</c>) are already registered by
    /// <c>PluginBase.CreateHostedApp</c>, so this extension only covers the
    /// scoped-lifetime services that don't fit that singleton-only path.
    /// </remarks>
    public static IServiceCollection AddBasAutomationUiDefaults(this IServiceCollection services)
    {
        services.TryAddScoped<INavigationService, NavigationService>();
        services.TryAddScoped<IDialogService, DialogService>();
        // Default page service composed from AddPage<>() registrations. TryAdd so a host
        // that composes its own (e.g. the suite, which registers last) still wins.
        services.TryAddScoped<IPageService>(sp => new PageService(sp, sp.GetServices<PageRegistration>()));
        return services;
    }
}
