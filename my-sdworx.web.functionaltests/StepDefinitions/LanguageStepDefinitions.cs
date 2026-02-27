using Reqnroll;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MySdworx.Web.FunctionalTests.StepDefinitions
{
    [Binding]
    internal class LanguageStepDefinitions
    {
        private readonly BaseTestDefinition _baseTestDefinition;

        public LanguageStepDefinitions(ScenarioContext scenarioContext) 
        { 
                _baseTestDefinition = BaseTestDefinition.GetInstance(scenarioContext);
        }

        [Then("I set language ENG")]
        public void ThenISetLanguageENG()
        {
            _baseTestDefinition.DashboardPage.CheckAndSetEnglishLanguage();
        }

        [When("I set {string} language")]
        public void ThenISetLanguage(string language)
        {
            _baseTestDefinition.DashboardPage.CheckAndSetLanguage(language);
        }

        [Then("I see {string} in main menu")]
        public void WhenISeeInMainMenu(string menuText)
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsDashboardMenuTextDisplayed(menuText), $"Expected menu text '{menuText}' was not found in the main menu");
        }

        [When("Page is refreshed")]
        public void WhenPageIsRefreshed()
        {
            _baseTestDefinition.RefreshPage();
        }

    }
}
