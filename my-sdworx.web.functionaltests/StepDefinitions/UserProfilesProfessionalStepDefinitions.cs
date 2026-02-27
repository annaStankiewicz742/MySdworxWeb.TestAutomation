using System;
using Reqnroll;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MySdworx.Web.FunctionalTests.StepDefinitions
{
    [Binding]
    public class UserProfilesProfessionalStepDefinitions
    {
        private readonly BaseTestDefinition _baseTestDefinition;
        public UserProfilesProfessionalStepDefinitions(ScenarioContext scenarioContext)
        {
            _baseTestDefinition = BaseTestDefinition.GetInstance(scenarioContext);
        }

        [Then("I should see url contains {string}")]
        public void ThenIShouldSeeUrlContains(string expectedUrl)
        {
            Assert.IsTrue(
                _baseTestDefinition.WebDriverManager.Driver.Url.Contains(expectedUrl, StringComparison.OrdinalIgnoreCase));
        }


        [Then("I see category view")]
        public void ThenISeeCategoryView()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsCategoryViewDisplayed());
        }

        [Then("I see applications")]
        public void ThenISeeApplications()
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsActionViewDisplayed());
        }

        [Then("Go to profile picker")]
        public void ThenGoToProfilePicker()
        {
            _baseTestDefinition.DashboardPage.OpenProfilePicker();
        }

        [Then("I should see only professional profile")]
        public void ThenIShouldSeeOnlyProfessionalProfile()
        {
            var profiles = _baseTestDefinition.DashboardPage.GetAvailableProfiles();
            Assert.AreEqual(1, profiles.Count, "There should be only one profile available.");
            Assert.AreEqual("PROFESSIONAL", profiles[0], "The available profile should be 'Professional'.");
        }

        [Then("I go to settings")]
        public void ThenIGoToSettings()
        {
            _baseTestDefinition.DashboardPage.ClickSettingsOption();
        }

        [Then("I dont see employee tab")]
        public void ThenIDontSeeEmployeeTab()
        {
            Assert.IsFalse(_baseTestDefinition.DashboardPage.HasTextInTab("Employer's"));
        }

        [Then("I dont see profile photo")]
        public void ThenIDontSeeProfilePhoto()
        {
            Assert.IsFalse(_baseTestDefinition.DashboardPage.IsPhotoThumbnailDisplayed());
        }

    }
}
