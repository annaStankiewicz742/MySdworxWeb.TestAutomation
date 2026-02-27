using MySdworx.Web.FunctionalTests.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace MySdworx.Web.FunctionalTests.PageObjects
{
    public class DialogboxPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly WebDriverManager _webDriverManager;

        public DialogboxPage(WebDriverManager webDriverManager)
        {
            _driver = webDriverManager.Driver;
            _wait = webDriverManager.Wait;
            _webDriverManager = webDriverManager;
        }

        private IWebElement QSIWebResponsiveDialogBox => _webDriverManager.WaitForElementVisible(By.CssSelector(".QSIWebResponsive-creative-container-fade"), 5);


        private IWebElement QSIWebResponsiveCloseButton => _webDriverManager.WaitForElementVisible(By.CssSelector("button[data-type='target'][class*='QSIWebResponsiveDialog-Layout1-']"), 5);

        public bool HelpImproveMysdworxDialogVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => QSIWebResponsiveDialogBox.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public void CloseHelpImproveMysdworxDialogIfVisible()
        {
            try
            {
                if (HelpImproveMysdworxDialogVisible())
                {
                    var closeButtons = _driver.FindElements(By.CssSelector("button[data-type='target'][class*='QSIWebResponsiveDialog-Layout1-']"));
                    if (closeButtons.Count >= 2)
                    {
                        closeButtons[1].Click(); // Click the second button
                    }
                    else if (closeButtons.Count > 0)
                    {
                        closeButtons[0].Click(); // Fallback to first button if only one exists
                    }
                }
            }
            catch (Exception)
            {
                // Dialog might have closed or close button not found
            }
        }
    }
}
