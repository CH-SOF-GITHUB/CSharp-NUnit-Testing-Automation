using OpenQA.Selenium;

namespace csharp_webApp_automation_testing.Demoblaze.Pages;

public abstract class BasePage(IWebDriver driver)
{
    protected IWebDriver Driver { get; } = driver;
}
