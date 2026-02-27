using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace MySdworx.Web.FunctionalTests.StepDefinitions
{
    [Binding]
    public class UserLogoutStepDefinitions
    {
        private readonly BaseTestDefinition _baseTestDefinition;
        public UserLogoutStepDefinitions(ScenarioContext scenarioContext)
        {
            _baseTestDefinition = BaseTestDefinition.GetInstance(scenarioContext);
        }

        [When("I log out")]
        public void WhenILogOut()
        {
            _baseTestDefinition.DashboardPage.OpenProfilePicker();
            _baseTestDefinition.DashboardPage.ClickLogoutOption();
        }

        [Then("I should see a warning message before logging out")]
        public void ThenIShouldSeeAWarningMessageBeforeLoggingOut()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.VerifyLogoutWarningDialogDisplayed());
        }

        [When("I click close button warning message closed")]
        public void WhenIClickCloseButtonWarningMessageClosed()
        {
            _baseTestDefinition.DashboardPage.CloseWarningMessageLogout();
            Assert.IsTrue(_baseTestDefinition.DashboardPage.WaitForLogoutDialogToDisappear());
        }

        [When("I click Cancel button warning message closed")]
        public void WhenIClickCancelButtonWarningMessageClosed()
        {
            _baseTestDefinition.DashboardPage.CancelLogout();
            Assert.IsTrue(_baseTestDefinition.DashboardPage.WaitForLogoutDialogToDisappear());

        }

    }
}