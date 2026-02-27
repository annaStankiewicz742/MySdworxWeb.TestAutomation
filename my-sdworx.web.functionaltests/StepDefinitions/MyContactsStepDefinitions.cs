using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;
using System;

namespace MySdworx.Web.FunctionalTests.StepDefinitions
{
    [Binding]
    public class MyContactsStepDefinitions
    {
        private readonly BaseTestDefinition _baseTestDefinition;
        public MyContactsStepDefinitions(ScenarioContext scenarioContext)
        {
            _baseTestDefinition = BaseTestDefinition.GetInstance(scenarioContext);
        }

        [When("I click My contacts button")]
        public void WhenIClickMyContactsButton()
        {
            _baseTestDefinition.VerifyMyContactsVisible();
            _baseTestDefinition.DashboardPage.ClickMyContactLink();
        }

        [Then("I see My contacts form with contacts list")]
        public void ThenISeeMyContactsFormWithContactsList()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsMyContactsFormVisible());

        }
    }
}
