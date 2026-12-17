using OpenQA.Selenium;
using csharp_webApp_automation_testing.Demoblaze.Configuration;

namespace csharp_webApp_automation_testing.Demoblaze.Pages;

public sealed class HomePage(IWebDriver driver) : BasePage(driver)
{
    public string Title => Driver.Title;
    public string Url => Driver.Url;

    // Définir Les locateurs By
    private readonly By HomeLink = By.PartialLinkText("Home");
    private readonly By ContactLink = By.PartialLinkText("Contact");
    private readonly By AboutUsLink = By.PartialLinkText("About us");
    private readonly By CartLink = By.PartialLinkText("Cart");
    private readonly By LogInLink = By.PartialLinkText("Log in");
    private readonly By SignUpLink = By.PartialLinkText("Sign up");
    private readonly By NavBarBrand = By.Id("nava");

    public void Open()
    {
        Driver.Navigate().GoToUrl(DemoblazeSettings.BaseUrl);
    }

    public void clickNavBarLink(String link)
    {
        switch(link)
        {
            case "Home":
                Driver.FindElement(HomeLink).Click();
                Console.WriteLine("In NavBar, Link `", link, "` is clicked !");
                break;
            case "Contact":
                Driver.FindElement(ContactLink).Click();
                Console.WriteLine("In NavBar, Link `", link, "` is clicked !");
                break;
            case "About us":
                Driver.FindElement(AboutUsLink).Click();
                Console.WriteLine("In NavBar, Link `", link, "` is clicked !");
                break;
            case "Cart":
                Driver.FindElement(CartLink).Click();
                Console.WriteLine("In NavBar, Link `", link, "` is clicked !");
                break;
            case "Log in":
                Driver.FindElement(LogInLink).Click();
                Console.WriteLine("In NavBar, Link `", link, "` is clicked !");
                break;
            case "Sign up":
                Driver.FindElement(SignUpLink).Click();
                Console.WriteLine("In NavBar, Link `", link, "` is clicked !");
                break;
            default:
                throw new ArgumentException("Link is not exist in Home page");
        }
    }

    public String getNavbarTitle()
    {
        return Driver.FindElement(NavBarBrand).Text;
    }


}
