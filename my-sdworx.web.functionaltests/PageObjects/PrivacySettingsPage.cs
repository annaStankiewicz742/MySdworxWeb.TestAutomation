        using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using MySdworx.Web.FunctionalTests.Utilities;
using MySdworx.Web.FunctionalTests.Configuration;
using System;

namespace MySdworx.Web.FunctionalTests.PageObjects
{
    public class PrivacySettingsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly WebDriverManager _webDriverManager;
        private readonly TestSettings _testSettings;

        public PrivacySettingsPage(WebDriverManager webDriverManager)
        {
            _driver = webDriverManager.Driver;
            _wait = webDriverManager.Wait;
            _webDriverManager = webDriverManager;
            _testSettings = ConfigurationHelper.GetTestSettings();
        }

        private IWebElement LanguageButton => _webDriverManager.WaitForElementVisible(By.Id("uc-language-button"), 3);
        private IWebElement DenyButton => _webDriverManager.WaitForElementClickable(By.Id("deny"), 3);
        private IWebElement AcceptAllButton => _webDriverManager.WaitForElementClickable(By.Id("accept"), 3);
        private IWebElement? DialogBox => GetUcMainDialogFromShadowRoot();
        private IWebElement ConsentIframe => _driver.FindElement(By.Id("uc-cross-domain-consent-sharing-bridge"));

        public void SwitchToConsentIframe()
        {
            try
            {
                _driver.SwitchTo().DefaultContent();
                var frames = _driver.FindElements(By.Id("uc-cross-domain-consent-sharing-bridge"));
                if (frames.Count > 0)
                {
                    _driver.SwitchTo().Frame(frames[0]);
                }
            }
            catch
            {
                // iframe not present - ignore
            }
        }


        public void ClickLanguageButton()
        {
            LanguageButton.Click();
        }

        public void ClickDenyButton()
        {
            DenyButton.Click();
        }

        public void ClickAcceptAllButton()
        {
            ClickAcceptAllInShadowRoot();
        }

        public bool IsLanguageButtonVisible()
        {
            try
            {
                var elements = _driver.FindElements(By.Id("uc-language-button"));
                return elements.Count > 0 && elements[0].Displayed;
            }
            catch { return false; }
        }

        public bool IsDenyButtonVisible()
        {
            try
            {
                var elements = _driver.FindElements(By.Id("deny"));
                return elements.Count > 0 && elements[0].Displayed;
            }
            catch { return false; }
        }

        public bool IsAcceptAllButtonVisible()
        {
            try
            {
                var elements = _driver.FindElements(By.Id("accept"));
                return elements.Count > 0 && elements[0].Displayed;
            }
            catch { return false; }
        }

        public bool IsDialogBoxVisible()
        {
            return IsUcMainDialogVisibleInShadowRoot();
        }

        public string GetDialogBoxText()
        {
            var dialog = GetUcMainDialogFromShadowRoot();
            return dialog?.Text ?? string.Empty;
        }

        public bool AcceptPrivacySettings()
        {
            if (IsDialogBoxVisible())
            {
                ClickAcceptAllButton();

                if (!IsDialogBoxVisible())
                {
                    return true;
                }
                return false;
            }
            return false;
        }

        public IWebElement? GetUcMainDialogFromShadowRoot()
        {
            var js = (IJavaScriptExecutor)_driver;
            var script = @"
                const aside = document.querySelector('aside#usercentrics-cmp-ui');
                if (!aside || !aside.shadowRoot) return null;
                return aside.shadowRoot.querySelector('#uc-main-dialog');
            ";
            return js.ExecuteScript(script) as IWebElement;
        }

        public bool IsUcMainDialogVisibleInShadowRoot()
        {
            var dialog = GetUcMainDialogFromShadowRoot();
            return dialog != null && dialog.Displayed;
        }

        public bool ClickElementInShadowRoot(string selector)
        {
            var js = (IJavaScriptExecutor)_driver;
            var script = $@"
                const aside = document.querySelector('aside#usercentrics-cmp-ui');
                if (!aside || !aside.shadowRoot) return false;
                const element = aside.shadowRoot.querySelector('{selector}');
                if (element && element.offsetParent !== null) {{
                    element.click();
                    return true;
                }}
                return false;
            ";
            return (bool)(js.ExecuteScript(script) ?? false);
        }

        public bool ClickAcceptAllInShadowRoot()
        {
            return ClickElementInShadowRoot("#accept");
        }

        public bool ClickDenyInShadowRoot()
        {
            return ClickElementInShadowRoot("#deny");
        }
    }
}
