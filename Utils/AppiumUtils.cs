using Microsoft.Extensions.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.IO;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Utility class for common Appium operations
    /// </summary>
    public class AppiumUtils
    {
        private static readonly ILogger<AppiumUtils> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<AppiumUtils>();
        protected AndroidDriver driver;
        protected WebDriverWait? wait;

        // Configuration manager
        private readonly ConfigManager config;

        public AppiumUtils(AndroidDriver driver)
        {
            this.driver = driver;
            this.config = ConfigManager.Instance;
            InitializeWait();
        }

        /// <summary>
        /// Initialize the wait with timeout and polling interval from config
        /// </summary>
        private void InitializeWait()
        {
            // Read timeout and polling interval from config
            int timeoutInSeconds = config.GetIntProperty("test.explicit.wait", 30);
            int pollingIntervalMs = config.GetIntProperty("test.polling.interval", 500);

            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds))
            {
                PollingInterval = TimeSpan.FromMilliseconds(pollingIntervalMs)
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            
            Logger.LogInformation("Wait initialized with timeout: {Timeout} seconds, polling interval: {Interval} ms", 
                timeoutInSeconds, pollingIntervalMs);
        }

        /// <summary>
        /// Wait for element to be visible
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <returns>WebElement when found</returns>
        public IWebElement WaitForElementToBeVisible(By locator)
        {
            Logger.LogInformation("Waiting for element to be visible: {Locator}", locator);
            try
            {
                return wait!.Until(ExpectedConditions.ElementIsVisible(locator));
            }
            catch (WebDriverTimeoutException e)
            {
                Logger.LogError("Element not visible within timeout: {Locator}", locator);
                throw;
            }
        }

        /// <summary>
        /// Wait for element to be clickable
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <returns>WebElement when clickable</returns>
        public IWebElement WaitForElementToBeClickable(By locator)
        {
            Logger.LogInformation("Waiting for element to be clickable: {Locator}", locator);
            try
            {
                return wait!.Until(ExpectedConditions.ElementToBeClickable(locator));
            }
            catch (WebDriverTimeoutException e)
            {
                Logger.LogError("Element not clickable within timeout: {Locator}", locator);
                throw;
            }
        }

        /// <summary>
        /// Wait for element to be clickable (overload for IWebElement)
        /// Note: Using locator-based approach is generally preferred for better reliability
        /// </summary>
        /// <param name="element">WebElement to wait for</param>
        /// <returns>WebElement when clickable</returns>
        public IWebElement WaitForElementToBeClickable(IWebElement element)
        {
            Logger.LogInformation("Waiting for element to be clickable (using element reference)");
            try
            {
                return wait!.Until(ExpectedConditions.ElementToBeClickable(element));
            }
            catch (NoSuchElementException e)
            {
                Logger.LogError(e, "Element not clickable - element not found");
                throw;
            }
            catch (StaleElementReferenceException e)
            {
                Logger.LogError(e, "Element not clickable - stale element reference");
                throw;
            }
            catch (WebDriverTimeoutException e)
            {
                Logger.LogError(e, "Element not clickable within timeout");
                throw;
            }
        }

        /// <summary>
        /// Wait for element to have specific text
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <param name="text">Text to wait for</param>
        /// <returns>WebElement when condition is met</returns>
        public IWebElement WaitForElementToHaveText(By locator, string text)
        {
            Logger.LogInformation("Waiting for element to have text '{Text}': {Locator}", text, locator);
            try
            {
                wait!.Until(ExpectedConditions.TextToBePresentInElementLocated(locator, text));
                return driver.FindElement(locator);
            }
            catch (WebDriverTimeoutException e)
            {
                Logger.LogError("Element text condition not met within timeout: {Locator}", locator);
                throw;
            }
        }



        /// <summary>
        /// Take screenshot and save to specified path
        /// </summary>
        /// <param name="screenshotName">Name of the screenshot file</param>
        /// <returns>Path to the saved screenshot or null if screenshot could not be taken</returns>
        public string? TakeScreenshot(string screenshotName)
        {
            try
            {
                var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                string destinationPath = ScreenshotPathHelper.GenerateScreenshotPath(screenshotName);
                
                screenshot.SaveAsFile(destinationPath);
                Logger.LogInformation("Screenshot saved: {Path}", destinationPath);
                return destinationPath;
            }
            catch (UnknownErrorException e) when (e.Message.Contains("UiAutomator2 server") || e.Message.Contains("instrumentation process is not running"))
            {
                // This is a common error when running tests in a CI/CD environment or without a real device
                Logger.LogWarning("Could not take screenshot: UiAutomator2 server is not running. This is expected in CI/CD environments or when no real device is connected.");
                return null;
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to take screenshot");
                return null;
            }
        }

        /// <summary>
        /// Check if element exists
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <returns>true if element exists, false otherwise</returns>
        public bool IsElementPresent(By locator)
        {
            try
            {
                return driver.FindElement(locator).Displayed;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Click on element if it exists
        /// </summary>
        /// <param name="locator">Element locator</param>
        public void ClickElementIfPresent(By locator)
        {
            if (IsElementPresent(locator))
            {
                try
                {
                    driver.FindElement(locator).Click();
                    Logger.LogInformation("Clicked element: {Locator}", locator);
                }
                catch (Exception e)
                {
                    Logger.LogWarning(e, "Failed to click element: {Locator}", locator);
                }
            }
            else
            {
                Logger.LogInformation("Element not found: {Locator}", locator);
            }
        }

        /// <summary>
        /// Check if element is displayed
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <returns>true if element is displayed, false otherwise</returns>
        public bool IsElementDisplayed(By locator)
        {
            try
            {
                return driver.FindElement(locator).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        }


        /// <summary>
        /// Get text from element
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <returns>Text from element or empty string if element not found</returns>
        public string GetElementText(By locator)
        {
            try
            {
                var element = WaitForElementToBeVisible(locator);
                string text = element.Text;
                Logger.LogInformation("Got text from element {Locator}: {Text}", locator, text);
                return text;
            }
            catch (Exception e)
            {
                Logger.LogWarning(e, "Failed to get text from element: {Locator}", locator);
                return "";
            }
        }

        /// <summary>
        /// Wait for element to be clickable using locator
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <returns>WebElement when clickable</returns>
        protected IWebElement WaitForElement(By locator)
        {
            Logger.LogInformation("Waiting for element to be clickable: {Locator}", locator);
            try
            {
                return wait!.Until(ExpectedConditions.ElementExists(locator));
            }
            catch (NoSuchElementException e)
            {
                Logger.LogError(e, "Element not found: {Locator}", locator);
                throw;
            }
            catch (StaleElementReferenceException e)
            {
                Logger.LogError(e, "Element reference is stale: {Locator}", locator);
                throw;
            }
            catch (WebDriverTimeoutException e)
            {
                Logger.LogError(e, "Element not clickable within timeout: {Locator}", locator);
                throw;
            }
        }

        /// <summary>
        /// Wait for element to be clickable with custom timeout using locator
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <param name="timeoutInSeconds">Custom timeout in seconds</param>
        /// <returns>WebElement when clickable</returns>
        protected IWebElement WaitForElement(By locator, int timeoutInSeconds)
        {
            Logger.LogInformation("Waiting for element to be clickable with custom timeout: {Locator}, {Timeout} seconds", locator, timeoutInSeconds);
            try
            {
                // Create a custom wait with the specified timeout
                var customWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds))
                {
                    PollingInterval = wait!.PollingInterval
                };
                customWait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

                return customWait.Until(ExpectedConditions.ElementExists(locator));
            }
            catch (NoSuchElementException e)
            {
                Logger.LogError(e, "Element not found within {Timeout} seconds: {Locator}", timeoutInSeconds, locator);
                throw;
            }
            catch (StaleElementReferenceException e)
            {
                Logger.LogError(e, "Element reference is stale within {Timeout} seconds: {Locator}", timeoutInSeconds, locator);
                throw;
            }
            catch (WebDriverTimeoutException e)
            {
                Logger.LogError(e, "Element not clickable within {Timeout} seconds: {Locator}", timeoutInSeconds, locator);
                throw;
            }
        }

        /// <summary>
        /// Wait for element to be present in DOM
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <returns>WebElement when found</returns>
        public IWebElement WaitForElementPresence(By locator)
        {
            Logger.LogInformation("Waiting for element presence: {Locator}", locator);
            try
            {
                return wait!.Until(ExpectedConditions.ElementExists(locator));
            }
            catch (WebDriverTimeoutException e)
            {
                Logger.LogError("Element not present within timeout: {Locator}", locator);
                throw;
            }
        }
        /// <summary>
        /// Wait for element to have specific attribute value
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <param name="attribute">Attribute name</param>
        /// <param name="value">Expected attribute value</param>
        protected void WaitForElementAttributeValue(By locator, string attribute, string value)
        {
            Logger.LogInformation("Waiting for element to have attribute {Attribute} with value {Value}", attribute, value);
            try
            {
                // First ensure element is visible
                var element = WaitForElement(locator);
                // Then wait for the attribute to have the expected value
                wait!.Until(driver =>
                {
                    string attributeValue = element.GetAttribute(attribute);
                    return attributeValue != null && attributeValue.Contains(value);
                });
            }
            catch (WebDriverTimeoutException e)
            {
                Logger.LogError("Element with attribute '{Attribute}' and value '{Value}' condition not met within timeout", attribute, value);
                throw;
            }
        }

        /// <summary>
        /// Get element information for logging
        /// </summary>
        /// <param name="element">WebElement to get info for</param>
        /// <returns>String with element information</returns>
        private static string GetElementInfo(IWebElement element)
        {
            try
            {
                // Try to get useful attributes to identify the element
                string id = element.GetAttribute("resource-id");
                string text = element.Text;
                string className = element.GetAttribute("class");

                var info = new System.Text.StringBuilder();
                if (!string.IsNullOrEmpty(id))
                {
                    info.Append($"id='{id}' ");
                }
                if (!string.IsNullOrEmpty(text))
                {
                    info.Append($"text='{text}' ");
                }
                if (!string.IsNullOrEmpty(className))
                {
                    info.Append($"class='{className}'");
                }

                return info.Length > 0 ? info.ToString() : element.ToString();
            }
            catch (Exception)
            {
                // If we can't get attributes, return toString
                return element.ToString();
            }
        }

        /// <summary>
        /// Enter text in a field
        /// </summary>
        /// <param name="locator">Element locator</param>
        /// <param name="text">Text to enter</param>
        public void EnterText(By locator, string text)
        {
            Logger.LogInformation("Entering text in element {Locator}: {Text}", locator, text);

            try
            {
                var visibleElement = WaitForElement(locator);

                Logger.LogDebug("Clearing element: {Locator}", locator);
                visibleElement.Clear();

                Logger.LogDebug("Sending keys to element: {Locator}", locator);
                visibleElement.SendKeys(text);

                Logger.LogDebug("Text entered successfully in: {Locator}", locator);
            }
            catch (Exception e)
            {
                Logger.LogError("Failed to enter text in: {Locator}", locator);
                Logger.LogDebug(e, "Text entry failure details");
                throw;
            }
        }

        /// <summary>
        /// Create and perform a click action at specific coordinates
        /// </summary>
        /// <param name="offsetX">X coordinate</param>
        /// <param name="offsetY">Y coordinate</param>
        public void CreateClickAction(int offsetX, int offsetY)
        {
            Logger.LogInformation("Creating click action at coordinates: {OffsetX},{OffsetY}", offsetX, offsetY);
            
            try
            {
                // Use W3C Actions API for coordinate-based clicking
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.MoveToLocation(offsetX, offsetY)
                       .Click()
                       .Perform();
                
                Logger.LogInformation("Click action performed successfully at coordinates: {OffsetX},{OffsetY}", offsetX, offsetY);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to perform click action at coordinates: {OffsetX},{OffsetY}", offsetX, offsetY);
                throw;
            }
        }

        /// <summary>
        /// Verify that the app is not running in the background after launch
        /// </summary>
        /// <param name="appPackage">The package name of the app</param>
        public static void CheckAppIsNotInBackground(string appPackage)
        {
            Logger.LogInformation("Verifying app is not running in background...");

            try
            {
                // Query the app state
                // 0=Not installed, 1=Not running, 2=Running in background/suspended,
                // 3=Running in background, 4=Running in foreground
                var appState = DriverManager.Driver!.ExecuteScript("mobile: queryAppState", new Dictionary<string, object> { { "appId", appPackage } });

                Logger.LogInformation("App state: {AppState}", appState);

                // Convert to integer for comparison
                int state = 0;
                if (appState is int intState)
                {
                    state = intState;
                }
                else if (appState is string stringState && int.TryParse(stringState, out int parsedState))
                {
                    state = parsedState;
                }

                // Check if the app is running in the foreground (state 4)
                if (state != 4)
                {
                    Logger.LogWarning("App is not running in foreground! Current state: {State}", state);

                    // Try to activate the app again
                    Logger.LogInformation("Attempting to activate app again...");
                    DriverManager.Driver!.ExecuteScript("mobile: activateApp", new Dictionary<string, object> { { "appId", appPackage } });

                    // Check state again
                    appState = DriverManager.Driver!.ExecuteScript("mobile: queryAppState", new Dictionary<string, object> { { "appId", appPackage } });
                    Logger.LogInformation("App state after reactivation: {AppState}", appState);
                }
                else
                {
                    Logger.LogInformation("App is running in foreground as expected");
                }
            }
            catch (Exception e)
            {
                Logger.LogWarning(e, "Failed to verify app state");
            }
        }
    }
}
