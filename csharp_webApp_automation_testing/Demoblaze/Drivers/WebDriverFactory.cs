using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace csharp_webApp_automation_testing.Demoblaze.Drivers;

internal static class WebDriverFactory
{
    public static IWebDriver CreateChromeDriver()
    {
        var driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        return driver;
    }
}
