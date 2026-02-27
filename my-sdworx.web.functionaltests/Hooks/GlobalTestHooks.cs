using OpenQA.Selenium;
using Reqnroll;
using MySdworx.Web.FunctionalTests.StepDefinitions;

namespace MySdworx.Web.FunctionalTests.Hooks
{
    [Binding]
    public class GlobalTestHooks
    {
        private BaseTestDefinition? _baseTestDefinition;
        private readonly ScenarioContext _scenarioContext;

        public GlobalTestHooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            _baseTestDefinition = BaseTestDefinition.GetInstance(_scenarioContext);

            _baseTestDefinition.NavigateToLoginPage();
            _baseTestDefinition.AcceptCookiesIfPresent();
        }

        [AfterStep]
        public void AfterStep()
        {
            if (_scenarioContext.StepContext.Status == ScenarioExecutionStatus.TestError
                && _baseTestDefinition != null)
            {
                TakeScreenshot();
            }
        }

        [AfterScenario]
        public void AfterScenario()
        {
            if (_scenarioContext.ScenarioExecutionStatus == ScenarioExecutionStatus.TestError
                && _baseTestDefinition != null)
            {
                TakeScreenshot();
            }

            _baseTestDefinition?.Dispose();
        }

        private void TakeScreenshot()
        {
            try
            {
                var driver = _baseTestDefinition!.WebDriverManager.Driver;
                var screenshot = ((ITakesScreenshot)driver).GetScreenshot();

                // On CI/CD use AGENT_TEMPDIRECTORY, fallback to local TestResults/Screenshots
                var baseDir = Environment.GetEnvironmentVariable("AGENT_TEMPDIRECTORY")
                              ?? Path.Combine(AppContext.BaseDirectory, "TestResults", "Screenshots");

                Directory.CreateDirectory(baseDir);

                var safeName = string.Concat(_scenarioContext.ScenarioInfo.Title
                    .Split(Path.GetInvalidFileNameChars()))
                    .Replace(" ", "_");
                var fileName = $"{safeName}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.png";
                var filePath = Path.Combine(baseDir, fileName);

                screenshot.SaveAsFile(filePath);

                Console.WriteLine($"Screenshot saved: {filePath}");

                // Attaches file to the pipeline job log in Azure DevOps
                Console.WriteLine($"##vso[task.uploadfile]{filePath}");
            }
            catch
            {
                // Never fail the cleanup because of a screenshot error
            }
        }
    }
}
