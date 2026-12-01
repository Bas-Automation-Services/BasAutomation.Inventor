using System.Windows.Controls;
using System.Windows.Navigation;
using BasAutomation.UI.Contracts;
using BasAutomation.UI.Extensions;
using Microsoft.Extensions.Logging;

namespace BasAutomation.UI.Services;

public interface INavigationService
{
    event EventHandler<string> Navigated;

    bool CanGoBack { get; }

    void Initialize(Frame shellFrame);

    bool NavigateTo(string pageKey, object parameter = null, bool clearNavigation = false);

    void GoBack();

    void UnsubscribeNavigation();

    void CleanNavigation();
}


public class NavigationService(ILogger<NavigationService> logger, IPageService pageService)
    : INavigationService
{
    private Frame frame;
    private object lastParameterUsed;

    public event EventHandler<string> Navigated;

    public bool CanGoBack => frame?.CanGoBack ?? false;

    /// <summary>
    /// Binds the service to a shell window's frame. Safe to call again with a different
    /// frame — the previous one is detached first.
    ///
    /// <para>This used to no-op whenever a frame was already set. The service is scoped,
    /// so it outlives a single shell window, and nothing ever called
    /// <see cref="UnsubscribeNavigation"/>: reopening the window therefore navigated the
    /// first, already-closed frame and the new window came up empty.</para>
    /// </summary>
    public void Initialize(Frame shellFrame)
    {
        if (ReferenceEquals(frame, shellFrame))
        {
            return;
        }

        if (frame != null)
        {
            frame.Navigated -= OnNavigated;
        }

        frame = shellFrame;

        if (frame != null)
        {
            frame.Navigated += OnNavigated;
        }
    }

    public void UnsubscribeNavigation()
    {
        if (frame == null)
        {
            return;
        }

        frame.Navigated -= OnNavigated;
        frame = null;
    }

    public void GoBack()
    {
        if (frame.CanGoBack)
        {
            var vmBeforeNavigation = frame.GetDataContext();
            frame.GoBack();
            if (vmBeforeNavigation is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedFrom();
            }
        }
    }

    public bool NavigateTo(string pageKey, object parameter = null, bool clearNavigation = false)
    {
        if (frame == null)
        {
            // Nothing to navigate — better a logged no-op than a NullReferenceException
            // from inside a Loaded handler, which is where this would surface.
            logger.LogWarning("NavigateTo({Key}) with no frame bound; call Initialize first", pageKey);
            return false;
        }

        var pageType = pageService.GetPageType(pageKey);

        logger.LogInformation("Navigating to {0} - {1}", pageKey, pageType.FullName);

        if (frame.Content?.GetType() != pageType || (parameter != null && !parameter.Equals(lastParameterUsed)))
        {
            frame.Tag = clearNavigation;
            var page = pageService.GetPage(pageKey);
            var navigated = frame.Navigate(page, parameter);
            if (navigated)
            {
                lastParameterUsed = parameter;
                var dataContext = frame.GetDataContext();
                if (dataContext is INavigationAware navigationAware)
                {
                    navigationAware.OnNavigatedFrom();
                }
            }

            return navigated;
        }

        return false;
    }

    public void CleanNavigation()
        => frame.CleanNavigation();

    private void OnNavigated(object sender, NavigationEventArgs e)
    {
        if (sender is Frame frame)
        {
            bool clearNavigation = frame.Tag is bool tag && tag;
            if (clearNavigation)
            {
                frame.CleanNavigation();
            }

            var dataContext = frame.GetDataContext();
            if (dataContext is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo(e.ExtraData);
            }

            var navigatedViewModelName = dataContext?.GetType().FullName ?? string.Empty;
            Navigated?.Invoke(sender, navigatedViewModelName);
        }
    }
}
