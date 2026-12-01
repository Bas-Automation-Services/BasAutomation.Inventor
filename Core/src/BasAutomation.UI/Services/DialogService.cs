using System.Windows;
using Microsoft.Win32;

namespace BasAutomation.UI.Services;

/// <summary>
/// Service for displaying dialogs in a WPF application
/// </summary>
public interface IDialogService
{
    /// <summary>
    /// Shows a confirmation dialog with Yes and No buttons
    /// </summary>
    /// <param name="title">The dialog title</param>
    /// <param name="message">The message to display</param>
    /// <param name="yesButtonText">Text for the Yes/Confirm button</param>
    /// <param name="noButtonText">Text for the No/Cancel button</param>
    /// <returns>True if Yes was selected, false otherwise</returns>
    Task<bool> ShowConfirmationAsync(string title, string message);

    /// <summary>
    /// Shows an information dialog with an OK button
    /// </summary>
    /// <param name="title">The dialog title</param>
    /// <param name="message">The message to display</param>
    Task ShowInfoAsync(string title, string message);

    /// <summary>
    /// Shows an error dialog with an OK button
    /// </summary>
    /// <param name="title">The dialog title</param>
    /// <param name="message">The error message to display</param>
    Task ShowErrorAsync(string title, string message);

    /// <summary>
    /// Shows a save file dialog.
    /// </summary>
    /// <param name="title">The dialog title</param>
    /// <param name="filter">File filter (e.g., "JSON Files|*.json|All Files|*.*")</param>
    /// <param name="defaultExtension">Default file extension</param>
    /// <returns>The selected file path, or null if cancelled</returns>
    string? ShowSaveFileDialog(string title, string filter, string defaultExtension);

    /// <summary>
    /// Shows an open file dialog.
    /// </summary>
    /// <param name="title">The dialog title</param>
    /// <param name="filter">File filter (e.g., "JSON Files|*.json|All Files|*.*")</param>
    /// <returns>The selected file path, or null if cancelled</returns>
    string? ShowOpenFileDialog(string title, string filter);
}

/// <summary>
/// WPF implementation of IDialogService using standard MessageBox
/// </summary>
public class DialogService : IDialogService
{
    public Task<bool> ShowConfirmationAsync(string title, string message)
    {
        var result = MessageBox.Show(
            message,
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        return Task.FromResult(result == MessageBoxResult.Yes);
    }

    public Task ShowInfoAsync(string title, string message)
    {
        MessageBox.Show(
            message,
            title,
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        return Task.CompletedTask;
    }

    public Task ShowErrorAsync(string title, string message)
    {
        MessageBox.Show(
            message,
            title,
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        return Task.CompletedTask;
    }

    public string? ShowSaveFileDialog(string title, string filter, string defaultExtension)
    {
        var dialog = new SaveFileDialog
        {
            Title = title,
            Filter = filter,
            DefaultExt = defaultExtension
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public string? ShowOpenFileDialog(string title, string filter)
    {
        var dialog = new OpenFileDialog
        {
            Title = title,
            Filter = filter
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
