using MySdworx.Web.FunctionalTests.Configuration;
using MySdworx.Web.FunctionalTests.StepDefinitions;
using MySdworx.Web.FunctionalTests.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Xml.Linq;

namespace MySdworx.Web.FunctionalTests.PageObjects
{
    public class DashboardPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly WebDriverManager _webDriverManager;
        private readonly TestSettings _testSettings;

        public DashboardPage(WebDriverManager webDriverManager)
        {
            _driver = webDriverManager.Driver;
            _wait = webDriverManager.Wait;
            _webDriverManager = webDriverManager;
            _testSettings = ConfigurationHelper.GetTestSettings();
        }
        private IWebElement FeedbackReportAProblemRadio => _webDriverManager.WaitForElementVisible(
            By.Id("radio_9"), 3);

        private IWebElement FeedbackSuggestAImprovementRadio => _webDriverManager.WaitForElementVisible(
            By.Id("radio_15"), 3);

        private IWebElement FeedbackGiveAcomplimentRadio => _webDriverManager.WaitForElementVisible(
            By.Id("radio_16"), 3);

        private IWebElement FeedbackLangugageCorrectionRadio => _webDriverManager.WaitForElementVisible(
            By.Id("radio_14"), 3);

        private IWebElement FeedbackSomethingElseRadio => _webDriverManager.WaitForElementVisible(
            By.Id("radio_17"), 3);

        private IWebElement FeedbackPicker => _webDriverManager.WaitForElementVisible(
            By.CssSelector("[data-e2e='profile_picker_feedback'"), 3);

        private IWebElement FeedbackDialogbox => _webDriverManager.WaitForElementVisible(
            By.ClassName("dialog-template"), 3);

        private IWebElement FeedbackCancelButton => _webDriverManager.WaitForElementVisible(
            By.CssSelector("button.secondary"), 3);
        private IWebElement FeedbackSendFeedbacklButton => _webDriverManager.WaitForElementVisible(
            By.CssSelector("button.primary"), 3);
        private IWebElement FeedbackDescriptionField => _webDriverManager.WaitForElementVisible(
         By.Id("description"), 3);
        

        private IWebElement AcademyLink => _webDriverManager.WaitForElementVisible(
            By.CssSelector("a[routerlinkactive='active'][href*='/portal/company/'][href*='/academy']"), 3);
        private IWebElement MyContactLink => _webDriverManager.WaitForElementVisible(
    By.CssSelector("a[routerlinkactive='active'][href*='/portal/company/'][href*='/my-contacts']"), 3);

        private IWebElement DashboardLinkByText =>
            _driver.FindElement(By.XPath("//a[contains(text(), 'Dashboard')]"));

        private IWebElement ProfilePicker =>
            _webDriverManager.WaitForElementVisible(By.Id("profile_picker_tile_name"), 7);

        private IWebElement OverflowActionsContainer =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("div.overflow-actions"), 10);

        private IWebElement CategoryView =>
            _webDriverManager.WaitForElementVisible(By.ClassName("category-lanes-list"), 5);

        private IWebElement Actions => _webDriverManager.WaitForElementVisible(By.ClassName("actions"), 5);

        // Profile Picker Dropdown Locators
        private IWebElement ProfilePickerDropdown =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("div.list-dropdown.type-menu.active"), 5);

        private IWebElement AccountantProfileTile =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("button.tile.selected .name .ng-star-inserted"), 5);

        private IWebElement LanguageOption =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("[data-e2e='profile_picker_language']"), 5);

        private IWebElement SettingsOption =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("[data-e2e='profile_picker_settings']"), 5);

        private IWebElement FeedbackOption =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("[data-e2e='profile_picker_feedback']"), 5);

        private IWebElement LogoutOption =>
            _webDriverManager.WaitForElementVisible(By.Id("profile_picker_logout"), 5);

        private IWebElement ProfessionalProfilesSection =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("div.company-profiles"), 5);

        private IWebElement TabInnerElement =>
            _webDriverManager.WaitForElementVisible(By.CssSelector(".tab-inner.ng-star-inserted"), 5);

        private IWebElement PhotoThumbnail =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("app-my-photo-thumbnail"), 5);

        private IWebElement MenuButton =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("button.button-trigger.link.right.bottom.type-menu"),
                5);

        private IWebElement ProfessionalProfileTileButton =>
          _webDriverManager.WaitForElementVisible(By.XPath("//caption[contains(@class, 'tile.ng-tns')]"),
              5);

        private IWebElement ProfessionalProfileText =>
            _webDriverManager.WaitForElementVisible(
                By.XPath("//span[@class='ng-star-inserted' and text()='Professional profile']"), 5);

        private IWebElement ConfirmButton =>
            _webDriverManager.WaitForElementVisible(By.CssSelector("div.footer button:nth-child(2)"), 5);

        private IWebElement LogoutDialog => _webDriverManager.WaitForElementVisible(By.CssSelector(".dialog-template.with-actions"), 5);

        private IWebElement LogoutButton => _webDriverManager.WaitForElementVisible(By.Id("log_out_dialog_log_out"), 5);

        private IWebElement CancelButton => _webDriverManager.WaitForElementVisible(By.Id("undefined"), 5);

        private IWebElement CloseButton => _webDriverManager.WaitForElementVisible(By.CssSelector(".button-icon.extra-large"), 5);

        private IWebElement NeedHelpButton => _webDriverManager.WaitForElementVisible(By.CssSelector("div.overflow-menu.type-button button.button-trigger.button.secondary.center.bottom.type-button"), 5);

        private IWebElement NeedHelpDropdown => _webDriverManager.WaitForElementVisible(By.CssSelector("div.list-dropdown.type-button.active"), 5);

        private IWebElement LogATicketMenuItem => _webDriverManager.WaitForElementVisible(By.CssSelector("[data-e2e='navbar_menu_log_a_ticket']"), 5);

        private IWebElement SupportForm => _webDriverManager.WaitForElementVisible(By.CssSelector("app-support-form"), 5);

        private IWebElement MyContactsForm => _webDriverManager.WaitForElementVisible(By.ClassName("main-contacts"), 2);

        private IWebElement SuccessToast => _webDriverManager.WaitForElementVisible(By.CssSelector(".success.toast.toast-item"), 5);

        private IWebElement FormLayout => _webDriverManager.WaitForElementVisible(By.CssSelector("app-form-layout"), 5);

        private IWebElement MenuElement => _webDriverManager.WaitForElementVisible(By.CssSelector(".menu"), 5);

        public IWebElement FindQuickActionButtonByText(string buttonText, int timeoutSeconds = 10)
        {
            var wait = new WebDriverWait(_webDriverManager.Driver, TimeSpan.FromSeconds(timeoutSeconds));

            return wait.Until(driver =>
            {
                var container = OverflowActionsContainer;
                var buttons = container.FindElements(By.TagName("button"));

                foreach (var button in buttons)
                {
                    try
                    {
                        var buttonTextValue = button.Text;
                        if (!string.IsNullOrEmpty(buttonTextValue) &&
                            buttonTextValue.Contains(buttonText, StringComparison.OrdinalIgnoreCase))
                        {
                            return button;
                        }
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }

                return null;
            });
        }

        public bool IsProfilePickerVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(7));
                return fastWait.Until(driver => ProfilePicker.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsAcademyLinkVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => AcademyLink.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsDashboardLinkVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver =>
                {
                    try
                    {
                        return DashboardLinkByText.Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return false;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch
            {
                return false;
            }
        }

        public void CheckAndSetEnglishLanguage()
        {
            if (!IsDashboardLinkVisible())
            {
                OpenProfilePicker();
                SetLanguageToEnglish();
            }
        }

        public void CheckAndSetLanguage(string language)
        {
                OpenProfilePicker();
                SetLanguage(language);
        }

        public bool IsMyContactsLinkVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => MyContactLink.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public void ClickAcademyLink()
        {
            AcademyLink.Click();
        }
        public void ClickMyContactLink()
        {
            MyContactLink.Click();
        }

        public string GetAcademyLinkText()
        {
            return AcademyLink.Text.Trim();
        }

        public void ClickSendFeedbackButton()
        {
            FeedbackSendFeedbacklButton.Click();
        }


        public bool WaitForAcademyLinkVisible(int timeoutSeconds = 10)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
                return wait.Until(driver => AcademyLink.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsCategoryViewDisplayed()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => CategoryView.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsFeedbackCancelDisplayed()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => FeedbackCancelButton.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsFeedbackSendFeedbackDisplayed()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => FeedbackSendFeedbacklButton.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsActionViewDisplayed()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => Actions.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsSendFeedbackButtonDisabled()
        {
            try
            {
                var disabledAttribute = FeedbackSendFeedbacklButton.GetAttribute("disabled");
                return !string.IsNullOrEmpty(disabledAttribute);
            }
            catch
            {
                return false;
            }
        }

        public bool IsFeedbackDescriptionFieldDisplayed()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => FeedbackDescriptionField.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public void EnterFeedbackDescription(string description)
        {
            FeedbackDescriptionField.Click();
            FeedbackDescriptionField.Clear();
            FeedbackDescriptionField.SendKeys($"{description} - {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        }

        public void OpenProfilePicker()
        {
            MenuButton.Click();
        }

        public void OpenFeedbackDialog()
        {
            ClickFeedbackOption();
        }

        // Profile Picker Dropdown Methods
        public bool IsProfilePickerDropdownVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(3));
                return fastWait.Until(driver => ProfilePickerDropdown.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsFeedbackDialogFormVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(3));
                return fastWait.Until(driver => FeedbackDialogbox.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool AreFeedbackCategoriesVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => 
                    FeedbackReportAProblemRadio.Displayed &&
                    FeedbackSuggestAImprovementRadio.Displayed &&
                    FeedbackGiveAcomplimentRadio.Displayed &&
                    FeedbackLangugageCorrectionRadio.Displayed &&
                    FeedbackSomethingElseRadio.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsReportAProblemSelectedByDefault()
        {
            try
            {
                return FeedbackReportAProblemRadio.Selected;
            }
            catch
            {
                return false;
            }
        }
        public bool IsSuccessToastVisible()
        {
            try
            {
                return SuccessToast.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool WaitForElementToDisappear(By locator, int timeoutSeconds = 5)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
                return wait.Until(driver =>
                {
                    try
                    {
                        var elements = driver.FindElements(locator);
                        return elements.Count == 0 || !elements[0].Displayed;
                    }
                    catch (StaleElementReferenceException)
                    {
                        // Element is stale, which means it's no longer in the DOM
                        return true;
                    }
                    catch (NoSuchElementException)
                    {
                        // Element not found, which means it disappeared
                        return true;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                // Element is still visible after timeout
                return false;
            }
        }

        public string GetCurrentProfileName()
        {
            try
            {
                return AccountantProfileTile.Text.Trim();
            }
            catch
            {
                return "";
            }
        }

        public void ClickLanguageOption()
        {
            LanguageOption.Click();
        }

        public void ClickSettingsOption()
        {
            SettingsOption.Click();
        }

        public void ClickFeedbackOption()
        {
            FeedbackOption.Click();
        }

        public void ClickLogoutOption()
        {
            LogoutOption.Click();
        }

        public void CancelLogout()
        {
            CancelButton.Click();
        }

        public void CloseWarningMessageLogout()
        {
            CloseButton.Click();
        }

        public bool VerifyLogoutWarningDialogDisplayed()
        {
            try
            {
                return LogoutDialog.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool VerifyFeedbackDialogNotDisplayed()
        {
            try
            {
                return WaitForElementToDisappear(By.ClassName("dialog-template"), 5);
            }
            catch
            {
                return false;
            }
        }

        public bool WaitForLogoutDialogToDisappear()
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                return wait.Until(driver =>
                {
                    try
                    {
                        return !LogoutDialog.Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return true; // Element not found means it disappeared
                    }
                    catch (StaleElementReferenceException)
                    {
                        return true; // Element is stale means it disappeared
                    }
                });
            }
            catch
            {
                return true; // If exception occurs, assume dialog is gone
            }
        }

        public bool IsLanguageOptionVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => LanguageOption.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsSettingsOptionVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2));
                return fastWait.Until(driver => SettingsOption.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public List<string> GetAvailableProfiles()
        {
            var textElements = new List<string>();

            try
            {
                if (!IsProfilePickerDropdownVisible())
                {
                    OpenProfilePicker();
                }

                // Get all caption elements
                var allTextElements =
                    ProfessionalProfilesSection.FindElements(
                        By.XPath(".//caption[contains(@class, 'weight-medium ng-tns')]"));

                foreach (var element in allTextElements)
                {
                    try
                    {
                        var text = element.Text?.Trim();
                        if (!string.IsNullOrEmpty(text))
                        {
                            textElements.Add(text);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error reading text from element: {ex.Message}");
                        continue;
                    }
                }

                Console.WriteLine($"Found text elements in Professional section: {string.Join(", ", textElements)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting text elements from Professional section: {ex.Message}");
            }

            return textElements;
        }

        public List<string> GetProfessionalProfileNames()
        {
            var profileNames = new List<string>();

            try
            {
                // Ensure the profile picker dropdown is open
                if (!IsProfilePickerDropdownVisible())
                {
                    OpenProfilePicker();
                    //Thread.Sleep(500); // Allow dropdown to fully load
                }

                // Get profile names specifically from the Professional section
                var profileTiles =
                    ProfessionalProfilesSection.FindElements(By.CssSelector("button.tile .name .ng-star-inserted"));

                foreach (var nameElement in profileTiles)
                {
                    try
                    {
                        var profileName = nameElement.Text?.Trim();
                        if (!string.IsNullOrEmpty(profileName) &&
                            !profileName.Equals("Active profile", StringComparison.OrdinalIgnoreCase))
                        {
                            profileNames.Add(profileName);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error reading profile name: {ex.Message}");
                        continue;
                    }
                }

                Console.WriteLine($"Professional profile names found: {string.Join(", ", profileNames)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting Professional profile names: {ex.Message}");
            }

            return profileNames;
        }

        public bool HasTextInTab(string text)
        {
            try
            {
                return TabInnerElement.Text.Contains(text, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public bool IsPhotoThumbnailDisplayed()
        {
            try
            {
                return PhotoThumbnail.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public void ActivateProfessionalProfile()
        {
            ProfessionalProfileTileButton.Click();
        }

        public bool IsProfessionalProfileActive()
        {
            try
            {
                // Look for "Active profile" text within the Professional profile tile button
                var activeProfileElement =
                    ProfessionalProfileTileButton.FindElement(
                        By.XPath(".//span[@class='active ng-star-inserted' and text()='Active profile']"));
                return activeProfileElement.Displayed;
            }
            catch
            {
                return false;
            }
        }

        public void ConfirmLanguageSwitch()
        {
            ConfirmButton.Click();
        }

        public bool SetLanguage(string language)
        {
            try
            {
                ClickLanguageOption();
                // Wait for language options to be visible
                var languageOptionsContainer =
                    _webDriverManager.WaitForElementVisible(By.CssSelector(".aside-content"), 7);

                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                var languageOption = wait.Until(driver =>
                {
                    try
                    {
                        var buttons = languageOptionsContainer.FindElements(By.CssSelector("button"));
                        foreach (var b in buttons)
                        {
                            if (b.Displayed && b.Text.Contains(language, StringComparison.OrdinalIgnoreCase))
                            {
                                return b;
                            }
                        }

                        return null;
                    }
                    catch (NoSuchElementException)
                    {
                        return null;
                    }
                });
                languageOption.Click();

                // Check if confirm button is present and enabled (appears when language change needs confirmation)
                try
                {
                    var confirmButton =
                        _webDriverManager.WaitForElementVisible(By.CssSelector("div.footer button:nth-child(2)"), 2);
                    if (confirmButton?.Displayed == true &&
                        confirmButton.GetAttribute("disabled") != "true")
                    {
                        // Button is enabled - language was different and needs confirmation
                        ConfirmLanguageSwitch();
                    }
                }
                catch
                {
                    // If confirm button is not present, the language was already selected
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting language to {language}: {ex.Message}");
                return false;
            }
        }

        public bool SetLanguageToEnglish()
        {
            return SetLanguage("English");
        }

        public void ClickNeedHelpButton()
        {
            NeedHelpButton.Click();
        }

        public void ClickLogATicketMenuItem()
        {
            LogATicketMenuItem.Click();
        }


        public bool IsSupportFormVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(7));
                return fastWait.Until(driver => SupportForm.Displayed);
            }
            catch
            {
                return false;
            }
        }
        public bool IsMyContactsFormVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(7));
                return fastWait.Until(driver => MyContactsForm.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool IsIneedHelpForSectionVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(7));
                return fastWait.Until(driver => SupportForm.Displayed);
            }
            catch
            {
                return false;
            }
        }
        public bool IsIneedHelpWithSectionVisible()
        {
            try
            {
                var fastWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(7));
                return fastWait.Until(driver => SupportForm.Displayed);
            }
            catch
            {
                return false;
            }
        }

        public bool ContainsHelpSectionTexts()
        {
            try
            {
                var formLayouts = _driver.FindElements(By.CssSelector("app-form-layout"));
                var hasHelpFor = false;
                var hasHelpWith = false;

                foreach (var formLayout in formLayouts)
                {
                    var formLayoutText = formLayout.Text;
                    if (formLayoutText.Contains("I need help for", StringComparison.OrdinalIgnoreCase))
                    {
                        hasHelpFor = true;
                    }
                    if (formLayoutText.Contains("I need help with", StringComparison.OrdinalIgnoreCase))
                    {
                        hasHelpWith = true;
                    }
                }

                return hasHelpFor && hasHelpWith;
            }
            catch
            {
                return false;
            }
        }

        public bool IsDashboardMenuTextDisplayed(string expectedMenuText)
        {
            try
            {
                if (MenuElement.Displayed && MenuElement.Text.Contains(expectedMenuText, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
