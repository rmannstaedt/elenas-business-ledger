using System.IO;
using System.Reflection;

namespace ElenasBusinessLedger.App.Services;

// Provides assembly metadata and the packaged license for the About dialog.
public static class ApplicationInfo
{
    public const string ProductName = "Elena's Business Ledger";
    public const string AboutMenuText = "About " + ProductName;

    public static string Version =>
        typeof(ApplicationInfo).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
        ?? typeof(ApplicationInfo).Assembly.GetName().Version?.ToString()
        ?? "unknown";

    public static string AboutText => $"{ProductName}{Environment.NewLine}Version {Version}";

    // Reads the license embedded in this build so About can display it offline.
    public static string LicenseText
    {
        get
        {
            using var stream = typeof(ApplicationInfo).Assembly.GetManifestResourceStream("ElenasBusinessLedger.App.License")
                ?? throw new InvalidOperationException("The Ledger license text is missing from this build.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
