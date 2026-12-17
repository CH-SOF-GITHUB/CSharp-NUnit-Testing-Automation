using csharp_webApp_automation_testing.Demoblaze.Pages;
using System.Reflection;

namespace csharp_webApp_automation_testing.Demoblaze.Tests;

public sealed class HomePageTests : BaseTest
{
    [Test]
    public void HomePage_DisplaysStoreTitle()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        Assert.That(homePage.Title, Is.EqualTo("STORE"));

        Console.WriteLine("Demoblaze - Test Passed - Title of home page is {0}", homePage.Title);
    }

    [Test]
    public void HomePage_HasCorrectUrl()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        Assert.That(homePage.Url, Is.EqualTo("https://www.demoblaze.com/"));

        Console.WriteLine("Demoblaze - Test Passed - Title of home page is {0}", homePage.Url);
    }

    [Test]
    public void HomePage_HasCorrectNavbarTitle()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        var title = homePage.getNavbarTitle();

        Assert.That(title, Is.EqualTo("PRODUCT STORE"));

        Console.WriteLine("Demoblaze - Test Passed - Title of home page NavBar is {0}", title);
    }

    [Test]
    public void HomePage_OpenHomePage()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        homePage.clickNavBarLink("Home");

        var title = homePage.Title;

        Assert.That(title, Is.EqualTo("STORE"));

        Console.WriteLine("Demoblaze - Test Passed - Title of home page is {0}", homePage.Title);

        var url = homePage.Url;

        Assert.That(url, Is.EqualTo("https://www.demoblaze.com/index.html"));

        Console.WriteLine("Demoblaze - Test Passed - Title of home page is {0}", homePage.Url);
    }

    [Test]
    public void HomePage_OpenContactPage()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        homePage.clickNavBarLink("Contact");

        var title = homePage.Title;

        Assert.That(title, Is.EqualTo("STORE"));

        Console.WriteLine("Demoblaze - Test Passed - Title of contact page is {0}", homePage.Title);

        var url = homePage.Url;

        Assert.That(url, Is.EqualTo("https://www.demoblaze.com/"));

        Console.WriteLine("Demoblaze - Test Passed - Title of contact page is {0}", homePage.Url);
    }

    [Test]
    public void HomePage_OpenAboutUsPage()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        homePage.clickNavBarLink("About us");

        var title = homePage.Title;

        Assert.That(title, Is.EqualTo("STORE"));

        Console.WriteLine("Demoblaze - Test Passed - Title of about us page is {0}", homePage.Title);

        var url = homePage.Url;

        Assert.That(url, Is.EqualTo("https://www.demoblaze.com/"));

        Console.WriteLine("Demoblaze - Test Passed - Title of about us page is {0}", homePage.Url);
    }

    [Test]
    public void HomePage_OpenCartPage()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        homePage.clickNavBarLink("Cart");

        var title = homePage.Title;

        Assert.That(title, Is.EqualTo("STORE"));

        Console.WriteLine("Demoblaze - Test Passed - Title of cart page is {0}", homePage.Title);

        var url = homePage.Url;

        Assert.That(url, Is.EqualTo("https://www.demoblaze.com/cart.html"));

        Console.WriteLine("Demoblaze - Test Passed - Title of cart page is {0}", homePage.Url);
    }

    [Test]
    public void HomePage_OpenLogInPage()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        homePage.clickNavBarLink("Log in");

        var title = homePage.Title;

        Assert.That(title, Is.EqualTo("STORE"));

        Console.WriteLine("Demoblaze - Test Passed - Title of log in page is {0}", homePage.Title);

        var url = homePage.Url;

        Assert.That(url, Is.EqualTo("https://www.demoblaze.com/"));

        Console.WriteLine("Demoblaze - Test Passed - Title of log in page is {0}", homePage.Url);
    }

    [Test]
    public void HomePage_OpenSignUpPage()
    {
        var homePage = new HomePage(Driver);

        homePage.Open();

        homePage.clickNavBarLink("Sign up");

        var title = homePage.Title;

        Assert.That(title, Is.EqualTo("STORE"));

        Console.WriteLine("Demoblaze - Test Passed - Title of sign up page is {0}", homePage.Title);

        var url = homePage.Url;

        Assert.That(url, Is.EqualTo("https://www.demoblaze.com/"));

        Console.WriteLine("Demoblaze - Test Passed - Title of sign up page is {0}", homePage.Url);
    }
}
