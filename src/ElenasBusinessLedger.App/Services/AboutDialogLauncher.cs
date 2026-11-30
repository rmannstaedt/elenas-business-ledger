using System.Windows;
using ElenasBusinessLedger.App.Views;

namespace ElenasBusinessLedger.App.Services;

// Opens the About dialog from the dashboard and keeps it with the main window.
public sealed class AboutDialogLauncher : IAboutDialogLauncher
{
    public Task ShowAboutAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var dialog = new AboutDialog();
        if (Application.Current?.MainWindow is { } owner)
        {
            dialog.Owner = owner;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }

        dialog.ShowDialog();
        return Task.CompletedTask;
    }
}
