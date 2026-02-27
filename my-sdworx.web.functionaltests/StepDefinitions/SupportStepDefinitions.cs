using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace MySdworx.Web.FunctionalTests.StepDefinitions
{
    [Binding]
    public class SupportStepDefinitions
    {
        private readonly BaseTestDefinition _baseTestDefinition;
        public SupportStepDefinitions(ScenarioContext scenarioContext)
        {
            _baseTestDefinition = BaseTestDefinition.GetInstance(scenarioContext);
        }

        [Then("All dialogbox closed")]
        public void ThenAllDialogboxClosed()
        {
            _baseTestDefinition.DialogboxPage.CloseHelpImproveMysdworxDialogIfVisible();
        }


        [When("I click Need Help button")]
        public void WhenIClickNeedHelpButton()
        {
            _baseTestDefinition.DashboardPage.ClickNeedHelpButton();
            _baseTestDefinition.DashboardPage.ClickLogATicketMenuItem();

        }

        [Then("I see Support form with options I need help for and I need help with")]
        public void ThenISeeSupportFormWithOptionsINeedHelpForAndINeedHelpWith()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsSupportFormVisible());
            Assert.IsTrue(_baseTestDefinition.DashboardPage.ContainsHelpSectionTexts());
        }
    }
}
