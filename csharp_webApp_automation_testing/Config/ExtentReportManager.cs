using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;

namespace csharp_webApp_automation_testing;

[SetUpFixture]
public class ExtentReportManager
{
    public static ExtentReports Extent { get; private set; } = null!;

    private static string FindProjectRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);

        // Remonte les dossiers jusqu'à trouver le .csproj
        while (dir is not null && dir.GetFiles("*.csproj").Length == 0)
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? AppContext.BaseDirectory;
    }

    [OneTimeSetUp]
    public void GlobalSetup()
    {
        // Rapport généré
        var reportDir = Path.Combine(FindProjectRoot(), "Reports");
        Directory.CreateDirectory(reportDir);
        var reportPath = Path.Combine(reportDir, "ExtentReport.html");

        var sparkReporter = new ExtentSparkReporter(reportPath);
        sparkReporter.Config.DocumentTitle = "Rapport d'Automatisation - Demoblaze";
        sparkReporter.Config.ReportName = "Tests Fonctionnels NUnit & Selenium";

        Extent = new ExtentReports();
        Extent.AttachReporter(sparkReporter);
        Extent.AddSystemInfo("Application", "Demoblaze");
        Extent.AddSystemInfo("Framework", "NUnit + Selenium C#");

        TestContext.Progress.WriteLine($"Rapport Extent : {reportPath}");
    }

    [OneTimeTearDown]
    public void GlobalTeardown()
    {
        Extent.Flush();
    }
}