using Reqnroll;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MySdworx.Web.FunctionalTests.StepDefinitions
{
    [Binding]
    public class DefaultDeeplinksProfessionalStepDefinitions
    {
        private readonly BaseTestDefinition _baseTestDefinition;
        private string DefaultDeeplinkFirst = "Deeplink test forms overview";
        private string DefaultDeeplinkSecond = "Deeplink test forms manage";
        public DefaultDeeplinksProfessionalStepDefinitions(ScenarioContext scenarioContext)
        {
            _baseTestDefinition = BaseTestDefinition.GetInstance(scenarioContext);
        }

        [Then("I should see the default deeplinks for professional persona")]
        public void ThenIShouldSeeTheDefaultDeeplinksForProfessionalPersona()
        {
            Assert.IsNotNull(_baseTestDefinition.DashboardPage.FindQuickActionButtonByText(DefaultDeeplinkFirst));
            Assert.IsNotNull(_baseTestDefinition.DashboardPage.FindQuickActionButtonByText(DefaultDeeplinkSecond));
        }

        [Then("Profesional profile set")]
        public void ThenProfesionalProfileSet()
        {
            _baseTestDefinition.DashboardPage.ActivateProfessionalProfile();
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsProfessionalProfileActive());
        }

    }
}
