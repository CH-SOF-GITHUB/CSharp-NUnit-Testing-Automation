using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace csharp_webApp_automation_testing
{
    public class Tests
    {

        // Define a WebDriver instance
        private IWebDriver driver;
        private string baseUrl = "https://duckduckgo.com/";

        [SetUp]
        public void Setup()        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(15);
            Console.WriteLine("Setup method executed before each test.");
        }

        [Test]
        public void TestDuckduckgo()
        {   
            Console.WriteLine("TestDuckduckgo executed...");
            
            driver.Navigate().GoToUrl(baseUrl);

            var searchBox = driver.FindElement(By.Name("q"));

            searchBox.SendKeys("selenium webdriver in visual studio");

            searchBox.SendKeys(Keys.Enter);

            var expectedTitle = "selenium webdriver in visual studio at DuckDuckGo";
            var actualTitle = driver.Title;

            Assert.That(actualTitle, Is.EqualTo(expectedTitle), "Page title does not match the expected value.");

            Console.WriteLine("Vous avez la page de recherche de DuckDuckGo avec le titre attendu : " + actualTitle);
        }

        [TearDown]
        public void Teardown()
        {
            if(driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
            Console.WriteLine("Teardown method executed after each test.");
        }
    }
}
