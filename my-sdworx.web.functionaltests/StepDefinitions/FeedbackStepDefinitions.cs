using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace MySdworx.Web.FunctionalTests.StepDefinitions
{
    [Binding]
    public class FeedbackStepDefinitions
    {
        private readonly BaseTestDefinition _baseTestDefinition;

        public FeedbackStepDefinitions(ScenarioContext scenarioContext)
        {
            _baseTestDefinition = BaseTestDefinition.GetInstance(scenarioContext);
        }

        [When("Select send feedback option")]
        public void WhenSelectSendFeedbackOption()
        {
            _baseTestDefinition.DashboardPage.OpenFeedbackDialog();
        }

        [Then("I see Send feedback form")]
        public void ThenISeeSendFeedbackForm()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsFeedbackDialogFormVisible(), "Feedback dialog should be visible");
        }

        [Then("Available elements - send feedback CTA \\(disabled), list with categories,report a problem: is selected by default, cancel CTA, text field")]
        public void ThenAvailableElements_SendFeedbackCTADisabledListWithCategoriesReportAProblemIsSelectedByDefaultCancelCTATextField()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsSendFeedbackButtonDisabled(), "Send back button disabled");
            Assert.IsTrue(_baseTestDefinition.DashboardPage.AreFeedbackCategoriesVisible(), "Category list visible");
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsReportAProblemSelectedByDefault(), "Report a problem is selected by default");
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsFeedbackCancelDisplayed(), "Cancel button visible");
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsFeedbackDescriptionFieldDisplayed(), "Text field visible");
        }

        [When("I choose any category")]
        public void WhenIChooseAnyCategory()
        {
        }

        [When("Type in the text field")]
        public void WhenTypeInTheTextField()
        {
            _baseTestDefinition.DashboardPage.EnterFeedbackDescription("This is a test feedback message.");
        }

        [When("Select send feedback CTA")]
        public void WhenSelectSendFeedbackCTA()
        {
            _baseTestDefinition.DashboardPage.ClickSendFeedbackButton();
        }

        [Then("Feedback is sent and modal closed automatically")]
        public void ThenFeedbackIsSentAndModalClosedAutomatically()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.VerifyFeedbackDialogNotDisplayed(), "Feedback dialog should not be visible");

        }

        //[Then("Dasboard is visible")]
        //public void ThenDasboardIsVisible()
        //{
        //}

        [Then("Successful toast message is shown")]
        public void ThenSuccessfulToastMessageIsShown()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsSuccessToastVisible());
        }
    }
}
