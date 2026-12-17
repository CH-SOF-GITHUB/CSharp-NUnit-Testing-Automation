using OpenQA.Selenium;
using csharp_webApp_automation_testing.Demoblaze.Configuration;
using csharp_webApp_automation_testing.Demoblaze.Drivers;

namespace csharp_webApp_automation_testing.Demoblaze.Tests;

public abstract class BaseTest
{
    private IWebDriver? _driver;

    protected IWebDriver Driver => _driver ?? throw new InvalidOperationException("The WebDriver has not been initialized.");

    [SetUp]
    public void SetUp()
    {
        _driver = WebDriverFactory.CreateChromeDriver();
        _driver.Manage().Timeouts().ImplicitWait = DemoblazeSettings.ImplicitWait;
        Console.WriteLine("WebDriver initialized and configured...");
    }

    [TearDown]
    public void TearDown()
    {
        if (_driver is null)
        {
            return;
        }

        try
        {
            _driver.Quit();
            Console.WriteLine("WebDriver quit successfully...");
        }
        finally
        {
            _driver.Dispose();
            _driver = null;
        }
    }
}
