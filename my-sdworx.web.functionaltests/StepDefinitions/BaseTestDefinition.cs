using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;
using MySdworx.Web.FunctionalTests.PageObjects;
using MySdworx.Web.FunctionalTests.Utilities;
using MySdworx.Web.FunctionalTests.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Text.Json;
using System.Linq;
using System.Collections.Concurrent;

namespace MySdworx.Web.FunctionalTests.StepDefinitions
{
    public class NetworkResponse
    {
        public string Url { get; set; } = "";
        public string ResponseBody { get; set; } = "";
        public string Method { get; set; } = "";
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    // Helper class for common test functionality - not a step definition class
    public class BaseTestDefinition
    {
        private const string TEST_HELPER_KEY = "SharedTestHelper";
        public readonly WebDriverManager WebDriverManager;
        public readonly LoginPage LoginPage;
        public readonly DashboardPage DashboardPage;
        public readonly TestSettings TestSettings;
        public readonly DialogboxPage DialogboxPage;
        public readonly PrivacySettingsPage PrivacySettingsPage;
        public readonly ScenarioContext ScenarioContext;
        private readonly ConcurrentBag<NetworkResponse> _networkResponses = new();

        private BaseTestDefinition(ScenarioContext scenarioContext)
        {
            ScenarioContext = scenarioContext;
            WebDriverManager = new WebDriverManager();
            LoginPage = new LoginPage(WebDriverManager);
            DashboardPage = new DashboardPage(WebDriverManager);
            TestSettings = ConfigurationHelper.GetTestSettings();
            DialogboxPage = new DialogboxPage(WebDriverManager);
            PrivacySettingsPage = new PrivacySettingsPage(WebDriverManager);
        }

        public static BaseTestDefinition GetInstance(ScenarioContext scenarioContext)
        {
            // Check if BaseTestDefinition already exists in the scenario context
            if (scenarioContext.ContainsKey(TEST_HELPER_KEY))
            {
                return scenarioContext.Get<BaseTestDefinition>(TEST_HELPER_KEY);
            }

            // Create new instance and store it in scenario context
            var testHelper = new BaseTestDefinition(scenarioContext);
            scenarioContext.Set(testHelper, TEST_HELPER_KEY);
            return testHelper;
        }

        // Common step definition methods that can be called by step definition classes

        public void SwitchToPrivacySettingsIFrame()
        {
            PrivacySettingsPage.SwitchToConsentIframe();
        }

        public bool SetLanguage(string language)
        {
            return DashboardPage.SetLanguage(language);
        }

        public void NavigateToLoginPage()
        {
            LoginPage.NavigateToLoginPage();
        }

        public void AcceptCookiesIfPresent()
        {
            LoginPage.AcceptCookiesIfPresent();
        }

        public void HandleAnyModalDialogs()
        {
            LoginPage.HandleAnyModalIfPresent();
        }

        public void VerifySuccessfulLogin()
        {
            Assert.IsTrue(DashboardPage.IsProfilePickerVisible(), "User should be logged in");
        }

        public void VerifyDashboardVisible()
        {
            Assert.IsTrue(DashboardPage.IsDashboardLinkVisible(), "My Contacts should be visible after successful login");
        }

        public void VerifyMyContactsVisible()
        {
            Assert.IsTrue(DashboardPage.IsMyContactsLinkVisible(), "Dashboard should be visible after successful login");
        }

        public void AcceptPrivacySettings()
        {
            Assert.IsTrue(PrivacySettingsPage.AcceptPrivacySettings(), "Privacy settings should be successfully accepted");
        }
     
        public void PrepareToMonitorNetworkRequests()
        {
            var chromeDriver = WebDriverManager.Driver as ChromeDriver;
            if (chromeDriver == null)
            {
                throw new InvalidOperationException("Network monitoring requires ChromeDriver");
            }

            try
            {
                // Clear any existing responses
                _networkResponses.Clear();

                // Store monitoring start time
                ScenarioContext["NetworkResponses"] = _networkResponses;
                ScenarioContext["MonitoringStartTime"] = DateTime.Now;

                Console.WriteLine($"Network monitoring initialized at {DateTime.Now:HH:mm:ss.fff}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to initialize network monitoring: {ex.Message}");
                throw;
            }
        }

        public void ValidateParameterInNetworkResponse(string responseUrlContains, string parameterName, string expectedValue)
        {
            // Collect network responses
            CollectNetworkResponsesFromDevTools();

            // Check captured responses for the specific parameter
            var networkResponses = ScenarioContext.Get<ConcurrentBag<NetworkResponse>>("NetworkResponses");

            Console.WriteLine($"Checking {networkResponses.Count} captured responses for parameter '{parameterName}' = '{expectedValue}' in responses containing '{responseUrlContains}'");

            bool parameterFound = false;
            string? matchingUrl = null;

            foreach (var response in networkResponses)
            {
                // Check if this is the response we're looking for (e.g., "Account" response)
                if (response.Url.Contains(responseUrlContains, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Checking response from {response.Url}");
                    
                    // Check URL parameters first
                    if (CheckUrlParameter(response.Url, parameterName, expectedValue))
                    {
                        parameterFound = true;
                        matchingUrl = response.Url;
                        Console.WriteLine($"✓ Found {parameterName}={expectedValue} in URL parameters of {response.Url}");
                        break;
                    }

                    // Check response body
                    if (CheckResponseBodyParameter(response.ResponseBody, parameterName, expectedValue))
                    {
                        parameterFound = true;
                        matchingUrl = response.Url;
                        Console.WriteLine($"✓ Found {parameterName}={expectedValue} in response body of {response.Url}");
                        break;
                    }

                    Console.WriteLine($"Parameter {parameterName}={expectedValue} not found in {response.Url}");
                }
            }

            if (!parameterFound)
            {
                // Debug output for captured responses
                Console.WriteLine($"=== Debug: Network Responses for '{responseUrlContains}' ===");
                var matchingResponses = networkResponses.Where(r => 
                    r.Url.Contains(responseUrlContains, StringComparison.OrdinalIgnoreCase)).ToList();

                if (matchingResponses.Any())
                {
                    foreach (var response in matchingResponses)
                    {
                        Console.WriteLine($"URL: {response.Url}");
                        
                        // Show URL parameters
                        if (response.Url.Contains("?"))
                        {
                            var queryPart = response.Url.Substring(response.Url.IndexOf("?") + 1);
                            Console.WriteLine($"  URL Parameters: {queryPart}");
                        }
                        
                        // Show response body preview
                        var bodyPreview = response.ResponseBody.Length > 300 ? 
                            response.ResponseBody.Substring(0, 300) + "..." : response.ResponseBody;
                        Console.WriteLine($"  Response Body Preview: {bodyPreview}");
                        Console.WriteLine();
                    }
                }
                else
                {
                    Console.WriteLine($"No responses found containing '{responseUrlContains}' in URL");
                    Console.WriteLine("Available responses:");
                    foreach (var response in networkResponses.Take(10))
                    {
                        Console.WriteLine($"  - {response.Url}");
                    }
                }

                Assert.Fail($"Parameter '{parameterName}' with value '{expectedValue}' was not found in any '{responseUrlContains}' response");
            }

            Console.WriteLine($"✓ Parameter validation passed: {parameterName}={expectedValue} found in {matchingUrl}");
        }

        private bool CheckUrlParameter(string url, string parameterName, string expectedValue)
        {
            if (string.IsNullOrEmpty(url) || !url.Contains("?"))
                return false;

            try
            {
                var queryString = url.Substring(url.IndexOf("?") + 1);
                var parameters = queryString.Split('&');

                foreach (var param in parameters)
                {
                    var parts = param.Split('=');
                    if (parts.Length == 2)
                    {
                        var name = Uri.UnescapeDataString(parts[0]);
                        var value = Uri.UnescapeDataString(parts[1]);

                        Console.WriteLine($"  URL Parameter: {name} = {value}");

                        if (name.Equals(parameterName, StringComparison.OrdinalIgnoreCase) &&
                            value.Equals(expectedValue, StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing URL parameters: {ex.Message}");
            }

            return false;
        }

        private bool CheckResponseBodyParameter(string responseBody, string parameterName, string expectedValue)
        {
            if (string.IsNullOrEmpty(responseBody))
                return false;

            try
            {
                // Check if it's JSON
                if (responseBody.TrimStart().StartsWith("{") || responseBody.TrimStart().StartsWith("["))
                {
                    using var document = JsonDocument.Parse(responseBody);
                    return CheckJsonForParameter(document.RootElement, parameterName, expectedValue, "");
                }
                else
                {
                    // Check as plain text
                    var searchPattern = $"\"{parameterName}\":\"{expectedValue}\"";
                    var searchPattern2 = $"{parameterName}={expectedValue}";
                    
                    return responseBody.Contains(searchPattern, StringComparison.OrdinalIgnoreCase) ||
                           responseBody.Contains(searchPattern2, StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (JsonException)
            {
                // Not valid JSON, check as text
                var searchPattern = $"\"{parameterName}\":\"{expectedValue}\"";
                var searchPattern2 = $"{parameterName}={expectedValue}";
                
                return responseBody.Contains(searchPattern, StringComparison.OrdinalIgnoreCase) ||
                       responseBody.Contains(searchPattern2, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking response body: {ex.Message}");
                return false;
            }
        }

        private bool CheckJsonForParameter(JsonElement element, string parameterName, string expectedValue, string path)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var property in element.EnumerateObject())
                    {
                        var currentPath = string.IsNullOrEmpty(path) ? property.Name : $"{path}.{property.Name}";
                        
                        // Check if this property matches our parameter
                        if (property.Name.Equals(parameterName, StringComparison.OrdinalIgnoreCase))
                        {
                            var value = property.Value.ValueKind == JsonValueKind.String ? 
                                property.Value.GetString() : property.Value.ToString();
                            
                            Console.WriteLine($"  JSON Parameter: {currentPath} = {value}");
                            
                            if (value != null && value.Equals(expectedValue, StringComparison.OrdinalIgnoreCase))
                            {
                                return true;
                            }
                        }

                        // Recursively check nested objects/arrays
                        if (CheckJsonForParameter(property.Value, parameterName, expectedValue, currentPath))
                        {
                            return true;
                        }
                    }
                    break;

                case JsonValueKind.Array:
                    for (int i = 0; i < element.GetArrayLength(); i++)
                    {
                        var currentPath = $"{path}[{i}]";
                        if (CheckJsonForParameter(element[i], parameterName, expectedValue, currentPath))
                        {
                            return true;
                        }
                    }
                    break;
            }

            return false;
        }

        private void CollectNetworkResponsesFromDevTools()
        {
            try
            {
                var chromeDriver = WebDriverManager.Driver as ChromeDriver;

                var monitoringStartTime = ScenarioContext.Get<DateTime>("MonitoringStartTime");
                var collectionStartTime = DateTime.Now;
                var timeSinceMonitoring = collectionStartTime - monitoringStartTime;

                Console.WriteLine($"Starting network response collection at {collectionStartTime:HH:mm:ss.fff}");
                Console.WriteLine($"Time since monitoring started: {timeSinceMonitoring.TotalSeconds:F1} seconds");

                // Get performance logs which include network activity
                var logs = chromeDriver?.Manage().Logs.GetLog("performance");

                if (logs != null)
                {
                    Console.WriteLine($"Found {logs.Count} performance log entries");

                    foreach (var logEntry in logs)
                    {
                        try
                        {
                            var logData = JsonDocument.Parse(logEntry.Message);
                            var message = logData.RootElement.GetProperty("message");
                            var method = message.GetProperty("method").GetString();

                            if (method == "Network.responseReceived")
                            {
                                var paramsObj = message.GetProperty("params");
                                var response = paramsObj.GetProperty("response");
                                var url = response.GetProperty("url").GetString();

                                // Filter for relevant URLs - exclude static assets
                                if (!string.IsNullOrEmpty(url) && !url.Contains("static") && !url.Contains(".css") &&
                                    !url.Contains(".js") && !url.Contains("favicon") && !url.Contains(".png") &&
                                    !url.Contains(".jpg") && !url.Contains(".gif") && !url.Contains("analytics"))
                                {
                                    Console.WriteLine($"Found relevant response: {url}");

                                    // Try to get response body
                                    try
                                    {
                                        string? responseBody = null;

                                        // Use JavaScript fetch to get response body
                                        var jsExecutor = (IJavaScriptExecutor)WebDriverManager.Driver;
                                        var responseBodyScript = $@"
                                            return fetch('{url}', {{
                                                method: 'GET',
                                                credentials: 'include'
                                            }})
                                            .then(response => response.text())
                                            .catch(err => 'FetchError: ' + err.message);
                                        ";

                                        var fetchResult = jsExecutor.ExecuteAsyncScript(responseBodyScript) as string;
                                        if (!string.IsNullOrEmpty(fetchResult) && !fetchResult.StartsWith("FetchError:"))
                                        {
                                            responseBody = fetchResult;
                                            Console.WriteLine($"Got response body via fetch ({responseBody.Length} chars)");
                                        }

                                        if (!string.IsNullOrEmpty(responseBody))
                                        {
                                            var networkResponse = new NetworkResponse
                                            {
                                                Url = url,
                                                ResponseBody = responseBody,
                                                Method = "Network-Performance",
                                                Timestamp = DateTime.Now
                                            };

                                            _networkResponses.Add(networkResponse);
                                            Console.WriteLine($"✓ Captured response for {url} ({responseBody.Length} chars)");
                                        }
                                        else
                                        {
                                            Console.WriteLine($"⚠️ Could not get response body for {url}");
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Error processing response for {url}: {ex.Message}");
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error processing log entry: {ex.Message}");
                        }
                    }

                    Console.WriteLine($"Collected {_networkResponses.Count} network responses");
                }
                else
                {
                    Console.WriteLine("Chrome driver is null, cannot collect performance logs");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error collecting network responses: {ex.Message}");
            }
        }

        public void RefreshPage()
        {
            WebDriverManager.Refresh();
        }

        public void Dispose()
        {
            WebDriverManager?.Dispose();
        }
    }
}
