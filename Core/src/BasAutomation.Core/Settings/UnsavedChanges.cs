namespace BasAutomation.Core.Settings;

/// <summary>The answer to "save your changes before leaving?".</summary>
public enum UnsavedChangesChoice
{
    Save,
    Discard,
    Cancel,
}

/// <summary>
/// A Settings page that can hold unsaved edits. Implementing it is all a page does:
/// the shared Settings toolbar (Back) and shell window (close) ask Save / Discard /
/// Cancel before leaving it.
/// </summary>
public interface IUnsavedSettingsPage
{
    /// <summary>True when the page holds edits that aren't saved. May first copy the page's fields onto the settings.</summary>
    bool HasUnsavedChanges();

    Task SaveChangesAsync();

    /// <summary>Puts everything back to how it was when the page opened (or last saved).</summary>
    Task DiscardChangesAsync();
}

/// <summary>Leaving a Settings page: ask only when something changed, then save or discard, or stay.</summary>
public static class UnsavedChanges
{
    /// <summary>True when the page may be left; the save or discard has finished by then.</summary>
    public static async Task<bool> ConfirmLeaveAsync(IUnsavedSettingsPage page, Func<UnsavedChangesChoice> ask)
    {
        if (!page.HasUnsavedChanges())
            return true;

        switch (ask())
        {
            case UnsavedChangesChoice.Save:
                await page.SaveChangesAsync();
                return true;
            case UnsavedChangesChoice.Discard:
                await page.DiscardChangesAsync();
                return true;
            default:
                return false;
        }
    }
}
