using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace MySdworx.Web.FunctionalTests.Utilities;

/// <summary>
/// Utility class for common wait operations that can be used across page objects
/// </summary>
public static class WaitHelper
{
    /// <summary>
    /// Default timeout for wait operations (seconds)
    /// </summary>
    public const int DefaultTimeout = 10;
}