using AventStack.ExtentReports;
using csharp_webApp_automation_testing.Demoblaze.Configuration;
using csharp_webApp_automation_testing.Demoblaze.Drivers;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace csharp_webApp_automation_testing.Demoblaze.Tests;

public abstract class BaseTest
{
    private IWebDriver? _driver;

    protected IWebDriver Driver => _driver ?? throw new InvalidOperationException("The WebDriver has not been initialized.");
    protected ExtentTest Test { get; private set; } = null!;

    [SetUp]
    public void SetUp()
    {
        Test = ExtentReportManager.Extent.CreateTest(TestContext.CurrentContext.Test.Name);

        _driver = WebDriverFactory.CreateChromeDriver();
        _driver.Manage().Timeouts().ImplicitWait = DemoblazeSettings.ImplicitWait;
    }

    [TearDown]
    public void TearDown()
    {
        var status = TestContext.CurrentContext.Result.Outcome.Status;
        var message = TestContext.CurrentContext.Result.Message;

        try
        {
            if (status == TestStatus.Passed)
                Test.Pass("Test Passed.");
            else if (status == TestStatus.Failed)
                Test.Fail($"Test Failed : {message}");
        }
        finally
        {
            if (_driver is not null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }
    }
}