using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using MySdworx.Web.FunctionalTests.Configuration;

namespace MySdworx.Web.FunctionalTests.Utilities;

public class WebDriverManager : IDisposable
{
    private IWebDriver? _driver;
    private WebDriverWait? _wait;
    private readonly TestSettings _testSettings;


    public WebDriverManager()
    {
        _testSettings = ConfigurationHelper.GetTestSettings();
        
        // Debug: Print configuration values
        Console.WriteLine($"Browser Type: {_testSettings.BrowserType}");
        Console.WriteLine($"RunInHeadlessMode: {_testSettings.RunInHeadlessMode}");
        Console.WriteLine($"Base URL: {_testSettings.BaseUrl}");
    }

    public IWebDriver Driver
    {
        get
        {
            if (_driver == null)
            {
                InitializeDriver();
            }
            return _driver!;
        }
    }

    public WebDriverWait Wait
    {
        get
        {
            if (_wait == null)
            {
                _wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(_testSettings.ElementTimeout));
            }
            return _wait;
        }
    }

    private void InitializeDriver()
    {
        switch (_testSettings.BrowserType.ToLower())
        {
            case "chrome":
                var chromeOptions = new ChromeOptions();
                chromeOptions.AddArguments(
                    "--no-sandbox",
                    "--disable-dev-shm-usage",
                    "--disable-gpu",
                    "--disable-web-security",
                    "--disable-features=VizDisplayCompositor",
                    "--disable-extensions",
                    "--disable-plugins",
                    "--disable-images"
                );
                
                // Check if headless mode should be enabled
                if (_testSettings.RunInHeadlessMode)
                {
                    chromeOptions.AddArguments(
                        "--headless",
                        "--window-size=1920,1200",  // Larger window size for headless
                        "--start-maximized",        // Start maximized
                        "--disable-background-timer-throttling",
                        "--disable-backgrounding-occluded-windows",
                        "--disable-renderer-backgrounding"
                    );
                }
                else
                {
                    chromeOptions.AddArguments(
                        "--start-maximized",        // Start maximized for non-headless
                        "--window-size=1920,1200"
                    );
                }
                
                _driver = new ChromeDriver(chromeOptions);
                break;

            case "edge":
                var edgeOptions = new EdgeOptions();
                edgeOptions.AddArguments(
                    "--no-sandbox",
                    "--disable-dev-shm-usage",
                    "--disable-gpu",
                    "--disable-web-security",
                    "--disable-features=VizDisplayCompositor",
                    "--disable-extensions",
                    "--disable-plugins",
                    "--disable-images"
                );
                
                // Check if headless mode should be enabled
                if (_testSettings.RunInHeadlessMode)
                {
                    edgeOptions.AddArguments(
                        "--headless",
                        "--window-size=1920,1200",  // Larger window size for headless
                        "--disable-background-timer-throttling",
                        "--disable-backgrounding-occluded-windows",
                        "--disable-renderer-backgrounding"
                    );
                }
                else
                {
                    edgeOptions.AddArguments(
                        "--start-maximized",        // Start maximized for non-headless
                        "--window-size=1920,1200"
                    );
                }
                
                _driver = new EdgeDriver(edgeOptions);
                break;

            default:
                throw new ArgumentException($"Browser type '{_testSettings.BrowserType}' is not supported");
        }

        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(_testSettings.ImplicitWait);
        _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(_testSettings.PageLoadTimeout);
        
        // Ensure large window size, especially important for headless mode
        if (_testSettings.RunInHeadlessMode)
        {
            _driver.Manage().Window.Size = new System.Drawing.Size(1920, 1200);
            Console.WriteLine($"Set window size to: {_driver.Manage().Window.Size.Width}x{_driver.Manage().Window.Size.Height}");
        }
        else
        {
            _driver.Manage().Window.Maximize();
            Console.WriteLine($"Maximized window size: {_driver.Manage().Window.Size.Width}x{_driver.Manage().Window.Size.Height}");
        }
    }



    public void NavigateToUrl(string url)
    {
        Driver.Navigate().GoToUrl(url);
    }

    public void Refresh()
    {
        Driver.Navigate().Refresh();
    }

    public void WaitForPageLoad(By? elementLocator = null, int? timeoutSeconds = null)
    {
        var timeout = timeoutSeconds ?? _testSettings.ElementTimeout;
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout));

        // First wait for document ready state
        wait.Until(driver => ((IJavaScriptExecutor)driver).ExecuteScript("return document.readyState")?.Equals("complete") == true);

        // If element locator is provided, wait for element to be visible
        if (elementLocator != null)
        {
            try
            {
                wait.Until(ExpectedConditions.ElementIsVisible(elementLocator));
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine($"Warning: Element {elementLocator} was not visible within {timeout} seconds after page load");
            }
        }
    }

    public void WaitForPageLoad(int timeoutSeconds)
    {
        WaitForPageLoad(null, timeoutSeconds);
    }

    public IWebElement WaitForElementVisible(By locator, int? timeoutSeconds = null)
    {
        var timeout = timeoutSeconds ?? _testSettings.ElementTimeout;
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout));

        return wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }

    public IWebElement WaitForElementVisible(WebElement locator, int? timeoutSeconds = null)
    {
        var timeout = timeoutSeconds ?? _testSettings.ElementTimeout;
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout));

        wait.Until(driver => locator != null && locator.Displayed);
        return locator;
    }

    public IWebElement WaitForElementPresent(By locator, int? timeoutSeconds = null)
    {
        var timeout = timeoutSeconds ?? _testSettings.ElementTimeout;
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout));

        return wait.Until(ExpectedConditions.ElementExists(locator));
    }

    public IWebElement WaitForElementClickable(By locator, int? timeoutSeconds = null)
    {
        var timeout = timeoutSeconds ?? _testSettings.ElementTimeout;
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout));

        return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }

    public bool WaitForElementsVisible(By[] locators, int? timeoutSeconds = null)
    {
        try
        {
            foreach (var locator in locators)
            {
                WaitForElementVisible(locator, timeoutSeconds);
            }
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool WaitForElementToDisappear(By locator, int? timeoutSeconds = null)
    {
        try
        {
            var timeout = timeoutSeconds ?? _testSettings.ElementTimeout;
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout));

            return wait.Until(ExpectedConditions.InvisibilityOfElementLocated(locator));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool WaitForPageTitle(string titleText, int? timeoutSeconds = null)
    {
        try
        {
            var timeout = timeoutSeconds ?? _testSettings.ElementTimeout;
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeout));

            return wait.Until(ExpectedConditions.TitleContains(titleText));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool HandleCookieConsentModal(int timeoutSeconds = 3)
    {
        try
        {
            var cookieAcceptSelectors = new[]
            {
                By.Id("onetrust-accept-btn-handler")
            };

            foreach (var selector in cookieAcceptSelectors)
            {
                try
                {
                    var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
                    var acceptButton = wait.Until(ExpectedConditions.ElementToBeClickable(selector));

                    if (acceptButton != null && acceptButton.Displayed && acceptButton.Enabled)
                    {
                        acceptButton.Click();
                        Console.WriteLine($"Cookie consent modal found and accepted using selector: {selector}");

                        Thread.Sleep(500);
                        return true;
                    }
                }
                catch (WebDriverTimeoutException)
                {
                    continue;
                }
                catch (ElementNotInteractableException)
                {
                    continue;
                }
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling cookie consent modal: {ex.Message}");
            return false;
        }
    }

    public bool HandleGenericModal(int timeoutSeconds = 3)
    {
        try
        {
            var modalCloseSelectors = new[]
            {
                By.Id("onetrust-accept-btn-handler")
            };

            foreach (var selector in modalCloseSelectors)
            {
                try
                {
                    var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
                    var closeButton = wait.Until(ExpectedConditions.ElementToBeClickable(selector));

                    if (closeButton != null && closeButton.Displayed && closeButton.Enabled)
                    {
                        closeButton.Click();
                        Console.WriteLine($"Modal found and closed using selector: {selector}");

                        Thread.Sleep(500);
                        return true;
                    }
                }
                catch (WebDriverTimeoutException)
                {
                    continue;
                }
                catch (ElementNotInteractableException)
                {
                    continue;
                }
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling generic modal: {ex.Message}");
            return false;
        }
    }

    public bool HandleAllModals(int timeoutSeconds = 3)
    {
        bool handledAnyModal = false;

        if (HandleCookieConsentModal(timeoutSeconds))
        {
            handledAnyModal = true;
        }
        return handledAnyModal;
    }
    public void WaitForPageLoadAndHandleModals(By? elementLocator = null, int? pageLoadTimeout = null, int modalTimeout = 5)
    {
        WaitForPageLoad(elementLocator, pageLoadTimeout);
        HandleAllModals(modalTimeout);
    }

    public void WaitForPageLoadAndHandleModals(int? pageLoadTimeout, int modalTimeout = 5)
    {
        WaitForPageLoad(null, pageLoadTimeout);
        HandleAllModals(modalTimeout);
    }

    public void Dispose()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }
}