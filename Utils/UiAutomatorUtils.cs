using Microsoft.Extensions.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Examples of using UiAutomator selectors with Appium to click elements based on text
    /// </summary>
    public class UiAutomatorUtils : AppiumUtils
    {
        private static readonly ILogger<UiAutomatorUtils> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<UiAutomatorUtils>();
        protected readonly AndroidDriver Driver;
        private readonly WebDriverWait Wait;

        public UiAutomatorUtils(AndroidDriver driver) : base(driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        /// <summary>
        /// Click element by exact text match using UiSelector
        /// </summary>
        /// <param name="text">The exact text to match</param>
        public void ClickByExactText(string text)
        {
            Logger.LogInformation("Clicking element with exact text: {Text}", text);
            try
            {
                // UiSelector to find element by exact text
                string uiSelectorString = $"new UiSelector().text(\"{text}\")";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked element with text: {Text}", text);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click element with text: {Text}", text);
                throw;
            }
        }

        /// <summary>
        /// Click element by partial text match using UiSelector
        /// </summary>
        /// <param name="partialText">The partial text to match</param>
        public void ClickByPartialText(string partialText)
        {
            Logger.LogInformation("Clicking element with partial text: {PartialText}", partialText);
            try
            {
                // UiSelector to find element by partial text
                string uiSelectorString = $"new UiSelector().textContains(\"{partialText}\")";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked element containing text: {PartialText}", partialText);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click element containing text: {PartialText}", partialText);
                throw;
            }
        }

        /// <summary>
        /// Click element by text that starts with a specific string using UiSelector
        /// </summary>
        /// <param name="startText">The starting text to match</param>
        public void ClickByTextStartsWith(string startText)
        {
            Logger.LogInformation("Clicking element with text starting with: {StartText}", startText);
            try
            {
                // UiSelector to find element by text that starts with
                string uiSelectorString = $"new UiSelector().textStartsWith(\"{startText}\")";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked element with text starting with: {StartText}", startText);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click element with text starting with: {StartText}", startText);
                throw;
            }
        }

        /// <summary>
        /// Click element by text using UiSelector with multiple conditions
        /// </summary>
        /// <param name="text">The text to match</param>
        /// <param name="className">The class name to match</param>
        public void ClickByTextAndClassName(string text, string className)
        {
            Logger.LogInformation("Clicking element with text: {Text} and class name: {ClassName}", text, className);
            try
            {
                // UiSelector to find element by text and class name
                string uiSelectorString = $"new UiSelector().text(\"{text}\").className(\"{className}\")";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked element with text: {Text} and class name: {ClassName}", text, className);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click element with text: {Text} and class name: {ClassName}", text, className);
                throw;
            }
        }

        /// <summary>
        /// Click element by text that is clickable using UiSelector
        /// </summary>
        /// <param name="text">The text to match</param>
        public void ClickByTextAndClickable(string text)
        {
            Logger.LogInformation("Clicking clickable element with text: {Text}", text);
            try
            {
                // UiSelector to find element by text that is clickable
                string uiSelectorString = $"new UiSelector().text(\"{text}\").clickable(true)";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked clickable element with text: {Text}", text);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click clickable element with text: {Text}", text);
                throw;
            }
        }

        /// <summary>
        /// Click element by text using UiSelector with index
        /// </summary>
        /// <param name="text">The text to match</param>
        /// <param name="index">The index of the element if multiple elements match</param>
        public void ClickByTextWithIndex(string text, int index)
        {
            Logger.LogInformation("Clicking element with text: {Text} at index: {Index}", text, index);
            try
            {
                // UiSelector to find element by text with index
                string uiSelectorString = $"new UiSelector().text(\"{text}\").instance({index})";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked element with text: {Text} at index: {Index}", text, index);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click element with text: {Text} at index: {Index}", text, index);
                throw;
            }
        }

        /// <summary>
        /// Click element by text using UiSelector with resource ID
        /// </summary>
        /// <param name="text">The text to match</param>
        /// <param name="resourceId">The resource ID to match</param>
        public void ClickByTextAndResourceId(string text, string resourceId)
        {
            Logger.LogInformation("Clicking element with text: {Text} and resource ID: {ResourceId}", text, resourceId);
            try
            {
                // UiSelector to find element by text and resource ID
                string uiSelectorString = $"new UiSelector().text(\"{text}\").resourceId(\"{resourceId}\")";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked element with text: {Text} and resource ID: {ResourceId}", text, resourceId);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click element with text: {Text} and resource ID: {ResourceId}", text, resourceId);
                throw;
            }
        }

        /// <summary>
        /// Click element by text using UiSelector with description
        /// </summary>
        /// <param name="text">The text to match</param>
        public void ClickByTextOrDescription(string text)
        {
            Logger.LogInformation("Clicking element with text or description: {Text}", text);
            try
            {
                // UiSelector to find element by text or description
                string uiSelectorString = $"new UiSelector().textOrDescription(\"{text}\")";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked element with text or description: {Text}", text);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click element with text or description: {Text}", text);
                throw;
            }
        }

        /// <summary>
        /// Click element by text using UiSelector with parent-child relationship
        /// </summary>
        /// <param name="parentText">The text of the parent element</param>
        /// <param name="childText">The text of the child element to click</param>
        public void ClickChildByParentText(string parentText, string childText)
        {
            Logger.LogInformation("Clicking child element with text: {ChildText} under parent with text: {ParentText}", childText, parentText);
            try
            {
                // UiSelector to find child element by parent text and child text
                string uiSelectorString = $"new UiSelector().text(\"{parentText}\").childSelector(new UiSelector().text(\"{childText}\"))";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiSelectorString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully clicked child element with text: {ChildText} under parent with text: {ParentText}", childText, parentText);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to click child element with text: {ChildText} under parent with text: {ParentText}", childText, parentText);
                throw;
            }
        }

        /// <summary>
        /// Click element by text using UiSelector with scrolling
        /// </summary>
        /// <param name="text">The text to match</param>
        public void ClickByTextWithScroll(string text)
        {
            Logger.LogInformation("Scrolling to and clicking element with text: {Text}", text);
            try
            {
                // UiScrollable to scroll to the element with the given text
                string uiScrollableString = $"new UiScrollable(new UiSelector().scrollable(true)).scrollIntoView(new UiSelector().text(\"{text}\"))";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiScrollableString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully scrolled to and clicked element with text: {Text}", text);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to scroll to and click element with text: {Text}", text);
                throw;
            }
        }

        /// <summary>
        /// Click element by text using UiSelector with scrolling to the beginning
        /// </summary>
        /// <param name="text">The text to match</param>
        public void ClickByTextWithScrollToBeginning(string text)
        {
            Logger.LogInformation("Scrolling to beginning and clicking element with text: {Text}", text);
            try
            {
                // UiScrollable to scroll to the beginning and find the element with the given text
                string uiScrollableString = $"new UiScrollable(new UiSelector().scrollable(true)).scrollToBeginning(10).scrollIntoView(new UiSelector().text(\"{text}\"))";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiScrollableString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully scrolled to beginning and clicked element with text: {Text}", text);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to scroll to beginning and click element with text: {Text}", text);
                throw;
            }
        }

        /// <summary>
        /// Click element by text using UiSelector with scrolling to the end
        /// </summary>
        /// <param name="text">The text to match</param>
        public void ClickByTextWithScrollToEnd(string text)
        {
            Logger.LogInformation("Scrolling to end and clicking element with text: {Text}", text);
            try
            {
                // UiScrollable to scroll to the end and find the element with the given text
                string uiScrollableString = $"new UiScrollable(new UiSelector().scrollable(true)).scrollToEnd(10).scrollIntoView(new UiSelector().text(\"{text}\"))";
                var element = Driver.FindElement(MobileBy.AndroidUIAutomator(uiScrollableString));
                Wait.Until(ExpectedConditions.ElementToBeClickable(element));
                element.Click();
                Logger.LogInformation("Successfully scrolled to end and clicked element with text: {Text}", text);
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to scroll to end and click element with text: {Text}", text);
                throw;
            }
        }
    }
}
