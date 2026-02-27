using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;

namespace MySdworx.Web.FunctionalTests.Configuration;

public class TestSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string BrowserType { get; set; } = "Chrome";
    public int ImplicitWait { get; set; } = 10;
    public int PageLoadTimeout { get; set; } = 30;
    public int ElementTimeout { get; set; } = 10;
    public bool RunInHeadlessMode { get; set; } = true;
    public bool UsePipelineCredentials { get; set; } = false;
}

public class UserConfiguration
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string TwoFactorSecret { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class AppSettings
{
    public TestSettings TestSettings { get; set; } = new();
    public Dictionary<string, UserConfiguration> Users { get; set; } = new();
}

public static class ConfigurationHelper
{
    private static IConfiguration? _configuration;
    
    public static IConfiguration Configuration
    {
        get
        {
            if (_configuration == null)
            {
                // Get the assembly location and work from there
                var assemblyLocation = System.Reflection.Assembly.GetExecutingAssembly().Location;
                var assemblyDirectory = Path.GetDirectoryName(assemblyLocation);
                
                Console.WriteLine($"Assembly directory: {assemblyDirectory}");
                
                // Check for appsettings.json in the assembly directory
                var configFile = Path.Combine(assemblyDirectory ?? "", "appsettings.json");
                var localConfigFile = Path.Combine(assemblyDirectory ?? "", "appsettings.local.json");
                
                if (File.Exists(configFile))
                {
                    Console.WriteLine($"Found appsettings.json at: {configFile}");
                    
                    var builder = new ConfigurationBuilder()
                        .SetBasePath(assemblyDirectory ?? "")
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                        .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true); // Local overrides
                        
                    _configuration = builder.Build();
                    
                    // Log which config files are being used
                    if (File.Exists(localConfigFile))
                    {
                        Console.WriteLine($"✅ Using local credentials from: appsettings.local.json");
                    }
                    else
                    {
                        Console.WriteLine($"ℹ️ No local config found. Using appsettings.json or pipeline credentials.");
                    }
                    
                    // Test if configuration is loaded by reading a specific key
                    var testValue = _configuration["TestSettings:BrowserType"];
                    Console.WriteLine($"Test config read - BrowserType: {testValue}");
                }
                else
                {
                    Console.WriteLine($"appsettings.json not found at: {configFile}");
                    // Create a minimal configuration with defaults
                    var builder = new ConfigurationBuilder();
                    _configuration = builder.Build();
                }
            }
            return _configuration;
        }
    }
    
    public static AppSettings GetAppSettings()
    {
        // Debug: Print raw configuration values before binding
        Console.WriteLine($"Raw config - TestSettings:RunInHeadlessMode = {Configuration["TestSettings:RunInHeadlessMode"]}");
        Console.WriteLine($"Raw config - TestSettings:BaseUrl = {Configuration["TestSettings:BaseUrl"]}");
        Console.WriteLine($"Raw config - TestSettings:BrowserType = {Configuration["TestSettings:BrowserType"]}");
        
        var appSettings = new AppSettings();
        Configuration.Bind(appSettings);
        return appSettings;
    }
    
    public static UserConfiguration GetUser(string userKey)
    {
        var testSettings = GetTestSettings();
        
        // Check if we should use pipeline credentials
        var usePipelineCredentials = testSettings.UsePipelineCredentials || 
                                   !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TF_BUILD")) ||
                                   !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"));
        
        if (usePipelineCredentials)
        {
            return GetUserFromPipeline(userKey);
        }
        
        // Use local appsettings.json
        var appSettings = GetAppSettings();
        if (appSettings.Users.TryGetValue(userKey, out var user))
        {
            return user;
        }
        throw new ArgumentException($"User '{userKey}' not found in configuration");
    }
    
    private static UserConfiguration GetUserFromPipeline(string userKey)
    {
        // Get credentials from environment variables (pipeline variables)
        var username = Environment.GetEnvironmentVariable($"Users__{userKey}__Username");
        var password = Environment.GetEnvironmentVariable($"Users__{userKey}__Password");
        var twoFactorSecret = Environment.GetEnvironmentVariable($"Users__{userKey}__TwoFactorSecret");
        var displayName = Environment.GetEnvironmentVariable($"Users__{userKey}__DisplayName");
        
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            throw new ArgumentException($"Pipeline credentials for user '{userKey}' not found. " +
                                      $"Please ensure Users__{userKey}__Username and Users__{userKey}__Password are set as pipeline variables.");
        }
        
        return new UserConfiguration
        {
            Username = username,
            Password = password,
            TwoFactorSecret = twoFactorSecret ?? "",
            DisplayName = displayName ?? userKey
        };
    }
    
    public static TestSettings GetTestSettings()
    {
        // First try to load from configuration, then apply defaults
        var appSettings = GetAppSettings();
        var testSettings = appSettings.TestSettings;
        
        // Apply defaults if not set in configuration
        if (string.IsNullOrEmpty(testSettings.BaseUrl))
            testSettings.BaseUrl = "https://my.acc.sdworx.com/portal";
        if (string.IsNullOrEmpty(testSettings.BrowserType))
            testSettings.BrowserType = "Chrome";
        if (testSettings.ImplicitWait == 0)
            testSettings.ImplicitWait = 5;  // Increased from 3 to 5
        if (testSettings.PageLoadTimeout == 0)
            testSettings.PageLoadTimeout = 30;  // Increased from 15 to 30
        if (testSettings.ElementTimeout == 0)
            testSettings.ElementTimeout = 10;  // Increased from 5 to 10
        
        // Override with environment variables if present
        var baseUrl = Environment.GetEnvironmentVariable("TestSettings__BaseUrl");
        var browserType = Environment.GetEnvironmentVariable("TestSettings__BrowserType");
        var runInHeadlessMode = Environment.GetEnvironmentVariable("TestSettings__RunInHeadlessMode");
        var usePipelineCredentials = Environment.GetEnvironmentVariable("TestSettings__UsePipelineCredentials");
        
        if (!string.IsNullOrEmpty(baseUrl))
            testSettings.BaseUrl = baseUrl;
        if (!string.IsNullOrEmpty(browserType))
            testSettings.BrowserType = browserType;
        if (!string.IsNullOrEmpty(runInHeadlessMode) && bool.TryParse(runInHeadlessMode, out var headlessMode))
            testSettings.RunInHeadlessMode = headlessMode;
        if (!string.IsNullOrEmpty(usePipelineCredentials) && bool.TryParse(usePipelineCredentials, out var pipelineCredentials))
            testSettings.UsePipelineCredentials = pipelineCredentials;
        
        // Debug: Print all configuration values
        Console.WriteLine($"DEBUG - TestSettings loaded:");
        Console.WriteLine($"  BaseUrl: {testSettings.BaseUrl}");
        Console.WriteLine($"  BrowserType: {testSettings.BrowserType}");
        Console.WriteLine($"  RunInHeadlessMode: {testSettings.RunInHeadlessMode}");
        Console.WriteLine($"  ImplicitWait: {testSettings.ImplicitWait}");
        
        return testSettings;
    }
}