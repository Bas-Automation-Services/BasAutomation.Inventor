using System.Windows;
using BasAutomation.Core.Settings;
using BasAutomation.UI.Helpers;

namespace BasAutomation.UI.Controls;

/// <summary>
/// Asks Save / Discard / Cancel when the user leaves a Settings page with unsaved edits.
/// <see cref="SettingsToolbar"/> and <see cref="Shell.ShellWindowBase"/> call it for any
/// page whose view model is an <see cref="IUnsavedSettingsPage"/>.
/// </summary>
public partial class UnsavedChangesDialog : Window
{
    private UnsavedChangesChoice _choice = UnsavedChangesChoice.Cancel;

    public UnsavedChangesDialog()
    {
        // The shared library is renamed per add-in; follow its runtime name.
        var assembly = typeof(UnsavedChangesDialog).Assembly.GetName().Name;
        WpfApplicationHelper.EnsureSharedResourcesMerged(new Uri($"pack://application:,,,/{assembly};component/Resources.xaml"));

        InitializeComponent();
    }

    /// <summary>Shows the dialog over the active window; Cancel when closed.</summary>
    public static UnsavedChangesChoice Ask()
    {
        var dialog = new UnsavedChangesDialog
        {
            Owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive),
        };
        dialog.ShowDialog();
        return dialog._choice;
    }

    /// <summary>True when <paramref name="page"/> may be left; asks first when it holds unsaved edits.</summary>
    public static Task<bool> ConfirmLeaveAsync(IUnsavedSettingsPage page) => UnsavedChanges.ConfirmLeaveAsync(page, Ask);

    private void Save_Click(object sender, RoutedEventArgs e) => Close(UnsavedChangesChoice.Save);

    private void Discard_Click(object sender, RoutedEventArgs e) => Close(UnsavedChangesChoice.Discard);

    private void Close(UnsavedChangesChoice choice)
    {
        _choice = choice;
        DialogResult = true;
    }
}
