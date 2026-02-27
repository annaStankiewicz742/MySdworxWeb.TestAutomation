using Reqnroll;

namespace MySdworx.Web.FunctionalTests;

[Binding]
public class TestContext
{
    // Global test setup and teardown can be added here
    
    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        // Code to run before the entire test run
        Console.WriteLine("Starting test execution...");
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        // Code to run after the entire test run
        Console.WriteLine("Test execution completed.");
    }
}