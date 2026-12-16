namespace csharp_webApp_automation_testing
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            Console.WriteLine("Setup method executed before each test.");
        }

        [Test]
        public void Test1()
        {   
            Console.WriteLine("Test1 executed.");
        }

        [TearDown]
        public void Teardown()
        {
            Console.WriteLine("Teardown method executed after each test.");
        }
    }
}
