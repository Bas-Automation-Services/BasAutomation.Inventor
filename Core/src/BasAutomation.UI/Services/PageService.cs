using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BasAutomation.UI.Services;

public interface IPageService
{
    Type GetPageType(string key);

    Page GetPage(string key);

    void Configure<TVm, TV>()
        where TVm : ObservableObject
        where TV : Page;
}


/// <summary>
/// A page mapping (view-model type -> WPF page type) contributed to the container.
/// Register one via <c>services.AddPage&lt;TVm, TPage&gt;()</c>; both the standalone and
/// the suite <see cref="IPageService"/> compose themselves from every registration, so a
/// module declares its pages once and they light up in whatever host loads it.
/// </summary>
public sealed record PageRegistration(Type ViewModelType, Type PageType);

public class PageService : IPageService
{
    private readonly IServiceProvider serviceProvider;
    private readonly Dictionary<string, Type> pages = new ();

    public PageService(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Builds the page map from all <see cref="PageRegistration"/>s in the container.
    /// This is the composition point that lets <c>AddPage</c> be the single source of truth.
    /// </summary>
    public PageService(IServiceProvider serviceProvider, IEnumerable<PageRegistration> registrations)
        : this(serviceProvider)
    {
        foreach (var registration in registrations)
        {
            Configure(registration.ViewModelType, registration.PageType);
        }
    }

    public Type GetPageType(string key)
    {
        Type pageType;
        lock (pages)
        {
            if (!pages.TryGetValue(key, out pageType))
            {
                throw new ArgumentException($"Page not found: {key}. Did you forget to call PageService.Configure?");
            }
        }

        return pageType;
    }

    public Page GetPage(string key)
    {
        var pageType = GetPageType(key);
        return serviceProvider.GetService(pageType) as Page;
    }

    public void Configure<TVm, TV>()
        where TVm : ObservableObject
        where TV : Page
        => Configure(typeof(TVm), typeof(TV));

    private void Configure(Type viewModelType, Type pageType)
    {
        lock (pages)
        {
            var key = viewModelType.FullName;
            if (pages.ContainsKey(key))
            {
                throw new ArgumentException($"The key {key} is already configured in PageService");
            }

            if (pages.Any(p => p.Value == pageType))
            {
                throw new ArgumentException($"This type is already configured with key {pages.First(p => p.Value == pageType).Key}");
            }

            pages.Add(key, pageType);
        }
    }
}
