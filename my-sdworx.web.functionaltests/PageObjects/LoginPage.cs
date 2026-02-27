using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using MySdworx.Web.FunctionalTests.Utilities;
using MySdworx.Web.FunctionalTests.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MySdworx.Web.FunctionalTests.PageObjects;

public class LoginPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;
    private readonly WebDriverManager _webDriverManager;
    private readonly TestSettings _testSettings;
    private readonly DashboardPage _dashboardPage;

    public LoginPage(WebDriverManager webDriverManager)
    {
        _driver = webDriverManager.Driver;
        _wait = webDriverManager.Wait;
        _webDriverManager = webDriverManager;
        _testSettings = ConfigurationHelper.GetTestSettings();
        _dashboardPage = new DashboardPage(_webDriverManager);
    }

    private IWebElement EmailAddressTextField => _webDriverManager.WaitForElementVisible(By.Id("lp_login-email"), 3);
    private IWebElement NextButton => _webDriverManager.WaitForElementClickable(By.Id("lp_next"), 3);
    private IWebElement PasswordField => _webDriverManager.WaitForElementVisible(By.Id("lp_login-password"), 3);
    private IWebElement TwoFactorCodeField => _webDriverManager.WaitForElementVisible(By.CssSelector("input.otp-input[type='tel'][autocomplete='one-time-code']"), 3);
    private IWebElement SubmitTwoFactorButton => _webDriverManager.WaitForElementClickable(By.Id("submit-form-button"), 3);
    private IWebElement TwoFactorField => _webDriverManager.WaitForElementVisible(By.CssSelector("app-login-second-factor-verify-app"), 2);
    private IWebElement DashboardElement => _webDriverManager.WaitForElementVisible(By.CssSelector("a[routerlinkactive='active'][href*='/portal/company/']:not([href*='/academy'])"), 10);
    private IWebElement ErrorMessage => _driver.FindElement(By.CssSelector(".error-message"));
    private IWebElement AcceptCookiesButton => _driver.FindElement(By.Id("onetrust-accept-btn-handler"));

    private IWebElement AppConfirmedButton => _driver.FindElement(By.Id("app-confirmed"));

    public bool IsAppConfirmedVisible()
    {
        try
        {
            return AppConfirmedButton.Displayed;
        }
        catch
        {
            return false;
        }
    }

    public void ClickAppConfirmedIfVisible()
    {
        try
        {
            var elements = _driver.FindElements(By.Id("app-confirmed"));
            if (elements.Count > 0 && elements[0].Displayed)
            {
                elements[0].Click();
            }
        }
        catch
        {
            // Element not present or not clickable - ignore
        }
    }

    public void NavigateToLoginPage()
    {
        var emailFieldLocator = By.Id("lp_login-email");

        _driver.Navigate().GoToUrl($"{_testSettings.BaseUrl}");
        _webDriverManager.HandleAllModals(2);
        _webDriverManager.WaitForElementVisible(emailFieldLocator, 3);
    }

    public void EnterUsername(string username)
    {
        EmailAddressTextField.Clear();
        EmailAddressTextField.SendKeys(username);
    }

    public void ClickNextButton()
    {
        NextButton.Click();
        _ = PasswordField;
    }

    public void EnterPassword(string password)
    {
        PasswordField.Clear();
        PasswordField.SendKeys(password);
    }

    public void ClickLoginButton()
    {
        NextButton.Click();
        if (!IsAppConfirmedVisible())
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(3));

            try
            {
                // Wait for either 2FA element or Dashboard element to appear
                wait.Until(driver =>
                {
                    try
                    {
                        return TwoFactorField.Displayed || DashboardElement.Displayed;
                    }
                    catch (Exception)
                    {
                        // If elements are not found, continue waiting
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                // Neither 2FA nor dashboard appeared - this might indicate an error
            }
        }
        if (IsAppConfirmedVisible())
        {
            ClickAppConfirmedIfVisible();
        }
    }

    public void EnterTwoFactorCode(string code)
    {
        TwoFactorCodeField.Clear();
        TwoFactorCodeField.SendKeys(code);
    }

    public void ClickVerifyTwoFactorButton()
    {
        SubmitTwoFactorButton.Click();
        _ = DashboardElement;
    }

    public bool IsTwoFactorPageDisplayed()
    {
        try
        {
            return TwoFactorField.Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool IsErrorMessageDisplayed()
    {
        try
        {
            var errorElement = _driver.FindElement(By.CssSelector(".error-message"));
            return errorElement.Displayed;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }

    public string GetErrorMessage()
    {
        var errorElement = _driver.FindElement(By.CssSelector(".error-message"));
        return errorElement.Text;
    }

    public bool IsLoggedIn()
    {
        try
        {
            return DashboardElement.Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool LoginWithTwoFactor(UserConfiguration user)
    {
        try
        {
            EnterUsername(user.Username);
            ClickNextButton();

            EnterPassword(user.Password);
            ClickLoginButton();

            if (!IsTwoFactorPageDisplayed())
            {
                    return IsLoggedIn();
            }

            string twoFactorCode = TwoFactorAuthGenerator.GenerateTotpCode(user.TwoFactorSecret);
            EnterTwoFactorCode(twoFactorCode);
            ClickVerifyTwoFactorButton();

            return IsLoggedIn();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Login failed: {ex.Message}");
            return false;
        }
    }

    public bool LoginWithoutTwoFactor(UserConfiguration user)
    {
        try
        {
            EnterUsername(user.Username);
            ClickNextButton();

            EnterPassword(user.Password);
            ClickLoginButton();

            return IsLoggedIn();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Login without 2FA failed: {ex.Message}");
            return false;
        }
    }

    public bool AcceptCookiesIfPresent()
    {
        return _webDriverManager.HandleCookieConsentModal();
    }

    public bool HandleAnyModalIfPresent()
    {
        return _webDriverManager.HandleAllModals();
    }

    public bool WaitForElementVisible(By elementLocator, int timeoutSeconds = 10)
    {
        try
        {
            _webDriverManager.WaitForElementVisible(elementLocator, timeoutSeconds);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void WaitForPageLoadWithElement(By elementLocator, int timeoutSeconds = 10)
    {
        _webDriverManager.WaitForPageLoad(elementLocator, timeoutSeconds);
    }
}