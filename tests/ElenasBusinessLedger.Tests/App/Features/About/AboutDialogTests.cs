using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using ElenasBusinessLedger.App.Services;
using ElenasBusinessLedger.App.Views;

namespace ElenasBusinessLedger.Tests.App.Features.About;

// Checks that About exposes the packaged license through its accessible disclosure control.
public sealed class AboutDialogTests
{
    [Fact]
    public void MitLicenseCanBeExpandedAndReadOffline()
    {
        WpfTestThread.Run(() =>
        {
            var dialog = new AboutDialog();
            try
            {
                Assert.Equal(ApplicationInfo.AboutMenuText, dialog.Title);
                var disclosure = Assert.IsType<Expander>(dialog.FindName("LicenseDetails"));
                Assert.Equal("MIT License", disclosure.Header);
                Assert.False(disclosure.IsExpanded);

                var peer = new ExpanderAutomationPeer(disclosure);
                var control = Assert.IsAssignableFrom<IExpandCollapseProvider>(peer.GetPattern(PatternInterface.ExpandCollapse));
                control.Expand();

                Assert.True(disclosure.IsExpanded);
                var text = Assert.IsType<TextBox>(disclosure.Content);
                Assert.True(text.IsReadOnly);
                Assert.StartsWith("MIT License", text.Text, StringComparison.Ordinal);
                Assert.Contains("Permission is hereby granted", text.Text, StringComparison.Ordinal);
            }
            finally
            {
                dialog.Close();
            }
        });
    }
}
