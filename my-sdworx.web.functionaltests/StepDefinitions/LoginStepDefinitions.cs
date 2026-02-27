using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;
using MySdworx.Web.FunctionalTests.Configuration;

namespace MySdworx.Web.FunctionalTests.StepDefinitions;

[Binding]
public class LoginStepDefinitions
{
    private readonly BaseTestDefinition _baseTestDefinition;

    public LoginStepDefinitions(ScenarioContext scenarioContext)
    {
        _baseTestDefinition = BaseTestDefinition.GetInstance(scenarioContext);
    }

    // Step definitions - login page setup is handled globally

    [When(@"I handle any modal dialogs")]
    public void WhenIHandleAnyModalDialogs()
    {
        _baseTestDefinition.HandleAnyModalDialogs();
    }

    [Then(@"I should be successfully logged in")]
    public void ThenIShouldBeSuccessfullyLoggedIn()
    {
        _baseTestDefinition.VerifySuccessfulLogin();
    }

    [Then(@"I should see the dashboard")]
    public void ThenIShouldSeeTheDashboard()
    {
        _baseTestDefinition.VerifyDashboardVisible();
    }

    [When("Privacy Settings shown I accept it")]
    public void WhenPrivacySettingsShownIAcceptIt()
    {
        _baseTestDefinition.AcceptPrivacySettings();
    }


    [When(@"I log in as ""([^""]*)"" user")]
    public void WhenILogInAsUser(string userType)
    {
        var user = ConfigurationHelper.GetUser(userType);
        var loginResult = _baseTestDefinition.LoginPage.LoginWithTwoFactor(user);

        _baseTestDefinition.ScenarioContext["LoginResult"] = loginResult;
    }

    [When(@"I log in as ""([^""]*)"" user without 2FA")]
    public void WhenILogInAsUserWithout2FA(string userType)
    {
        var user = ConfigurationHelper.GetUser(userType);
        var loginResult = _baseTestDefinition.LoginPage.LoginWithoutTwoFactor(user);

        _baseTestDefinition.ScenarioContext["LoginResult"] = loginResult;
    }

    [Then(@"I should see the Academy link")]
    public void ThenIShouldSeeTheAcademyLink()
    {
        Assert.IsTrue(_baseTestDefinition.DashboardPage.IsAcademyLinkVisible(), "Academy link should be visible on the dashboard");
    }

    [When(@"I wait for the Academy link to be visible")]
    public void WhenIWaitForTheAcademyLinkToBeVisible()
    {
        bool isVisible = _baseTestDefinition.DashboardPage.WaitForAcademyLinkVisible(10);
        _baseTestDefinition.ScenarioContext["AcademyLinkVisible"] = isVisible;
    }

    [Then(@"the Academy link should be visible")]
    public void ThenTheAcademyLinkShouldBeVisible()
    {
        if (_baseTestDefinition.ScenarioContext.ContainsKey("AcademyLinkVisible"))
        {
            var isVisible = (bool)_baseTestDefinition.ScenarioContext["AcademyLinkVisible"];
            Assert.IsTrue(isVisible, "Academy link should be visible");
        }
        else
        {
            Assert.IsTrue(_baseTestDefinition.DashboardPage.IsAcademyLinkVisible(), "Academy link should be visible");
        }
    }


}
