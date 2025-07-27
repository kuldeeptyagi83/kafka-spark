using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using Microsoft.Extensions.Logging;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Custom selector utilities for Android elements
    /// Provides methods to convert standard selectors to custom selectors
    /// </summary>
    public static class CustomSelectors
    {
        private static readonly ILogger Logger = LoggingConfig.CreateLogger(typeof(CustomSelectors));

        /// <summary>
        /// Convert android.widget.Button[text="Start Meter"] to custom selector
        /// </summary>
        /// <param name="text">Button text to find</param>
        /// <returns>By selector for the button</returns>
        public static By ButtonByText(string text)
        {
            Logger.LogDebug("Creating custom selector for button with text: {Text}", text);
            
            // Multiple selector strategies for better reliability
            var selectors = new[]
            {
                // Primary: XPath with exact text match
                By.XPath($"//android.widget.Button[@text='{text}']"),
                
                // Fallback 1: XPath with contains for partial match
                By.XPath($"//android.widget.Button[contains(@text, '{text}')]"),
                
                // Fallback 2: Generic clickable element with text
                By.XPath($"//*[@text='{text}' and @clickable='true']"),
                
                // Fallback 3: Any element with the text (broadest match)
                By.XPath($"//*[contains(@text, '{text}')]")
            };

            return new CompositeBy(selectors);
        }

        /// <summary>
        /// Convert android.widget.TextView[text="Some Text"] to custom selector
        /// </summary>
        /// <param name="text">TextView text to find</param>
        /// <returns>By selector for the TextView</returns>
        public static By TextViewByText(string text)
        {
            Logger.LogDebug("Creating custom selector for TextView with text: {Text}", text);
            
            var selectors = new[]
            {
                By.XPath($"//android.widget.TextView[@text='{text}']"),
                By.XPath($"//android.widget.TextView[contains(@text, '{text}')]"),
                By.XPath($"//*[@text='{text}']")
            };

            return new CompositeBy(selectors);
        }

        /// <summary>
        /// Convert android.widget.EditText[resource-id="id"] to custom selector
        /// </summary>
        /// <param name="resourceId">Resource ID to find</param>
        /// <returns>By selector for the EditText</returns>
        public static By EditTextByResourceId(string resourceId)
        {
            Logger.LogDebug("Creating custom selector for EditText with resource-id: {ResourceId}", resourceId);
            
            var selectors = new[]
            {
                By.Id(resourceId),
                By.XPath($"//android.widget.EditText[@resource-id='{resourceId}']"),
                By.XPath($"//*[@resource-id='{resourceId}']")
            };

            return new CompositeBy(selectors);
        }

        /// <summary>
        /// Generic method to create custom selector for any Android widget by text
        /// </summary>
        /// <param name="widgetType">Android widget type (e.g., "Button", "TextView", "EditText")</param>
        /// <param name="text">Text to find</param>
        /// <returns>By selector for the widget</returns>
        public static By WidgetByText(string widgetType, string text)
        {
            Logger.LogDebug("Creating custom selector for {WidgetType} with text: {Text}", widgetType, text);
            
            var selectors = new[]
            {
                By.XPath($"//android.widget.{widgetType}[@text='{text}']"),
                By.XPath($"//android.widget.{widgetType}[contains(@text, '{text}')]"),
                By.XPath($"//*[@text='{text}']")
            };

            return new CompositeBy(selectors);
        }

        /// <summary>
        /// Generic method to create custom selector for any Android widget by resource ID
        /// </summary>
        /// <param name="widgetType">Android widget type (e.g., "Button", "TextView", "EditText")</param>
        /// <param name="resourceId">Resource ID to find</param>
        /// <returns>By selector for the widget</returns>
        public static By WidgetByResourceId(string widgetType, string resourceId)
        {
            Logger.LogDebug("Creating custom selector for {WidgetType} with resource-id: {ResourceId}", widgetType, resourceId);
            
            var selectors = new[]
            {
                By.Id(resourceId),
                By.XPath($"//android.widget.{widgetType}[@resource-id='{resourceId}']"),
                By.XPath($"//*[@resource-id='{resourceId}']")
            };

            return new CompositeBy(selectors);
        }

        /// <summary>
        /// Create custom selector for clickable elements by text (any widget type)
        /// </summary>
        /// <param name="text">Text to find</param>
        /// <returns>By selector for clickable element</returns>
        public static By ClickableByText(string text)
        {
            Logger.LogDebug("Creating custom selector for clickable element with text: {Text}", text);
            
            var selectors = new[]
            {
                By.XPath($"//*[@text='{text}' and @clickable='true']"),
                By.XPath($"//*[contains(@text, '{text}') and @clickable='true']"),
                By.XPath($"//android.widget.Button[@text='{text}']"),
                By.XPath($"//android.widget.Button[contains(@text, '{text}')]")
            };

            return new CompositeBy(selectors);
        }

        /// <summary>
        /// Create custom selector with multiple attributes
        /// </summary>
        /// <param name="widgetType">Android widget type</param>
        /// <param name="attributes">Dictionary of attributes and their values</param>
        /// <returns>By selector for the widget</returns>
        public static By WidgetByAttributes(string widgetType, Dictionary<string, string> attributes)
        {
            Logger.LogDebug("Creating custom selector for {WidgetType} with attributes: {Attributes}", 
                widgetType, string.Join(", ", attributes.Select(kv => $"{kv.Key}='{kv.Value}'")));
            
            var attributeConditions = attributes.Select(kv => $"@{kv.Key}='{kv.Value}'");
            var xpathCondition = string.Join(" and ", attributeConditions);
            
            var selectors = new[]
            {
                By.XPath($"//android.widget.{widgetType}[{xpathCondition}]"),
                By.XPath($"//*[{xpathCondition}]")
            };

            return new CompositeBy(selectors);
        }

        /// <summary>
        /// Parse standard Android selector string and convert to custom selector
        /// Example: "android.widget.Button[text='Start Meter']" -> ButtonByText("Start Meter")
        /// </summary>
        /// <param name="selectorString">Standard Android selector string</param>
        /// <returns>By selector</returns>
        public static By ParseAndroidSelector(string selectorString)
        {
            Logger.LogDebug("Parsing Android selector string: {SelectorString}", selectorString);
            
            try
            {
                // Parse pattern: android.widget.WidgetType[attribute="value"]
                var match = System.Text.RegularExpressions.Regex.Match(
                    selectorString, 
                    @"android\.widget\.(\w+)\[(\w+)=[""']([^""']+)[""']\]"
                );

                if (match.Success)
                {
                    string widgetType = match.Groups[1].Value;
                    string attribute = match.Groups[2].Value;
                    string value = match.Groups[3].Value;

                    Logger.LogDebug("Parsed - Widget: {Widget}, Attribute: {Attribute}, Value: {Value}", 
                        widgetType, attribute, value);

                    return attribute.ToLower() switch
                    {
                        "text" => WidgetByText(widgetType, value),
                        "resource-id" => WidgetByResourceId(widgetType, value),
                        _ => By.XPath($"//android.widget.{widgetType}[@{attribute}='{value}']")
                    };
                }
                else
                {
                    Logger.LogWarning("Could not parse Android selector string: {SelectorString}", selectorString);
                    // Fallback to XPath
                    return By.XPath(selectorString);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error parsing Android selector string: {SelectorString}", selectorString);
                // Fallback to XPath
                return By.XPath(selectorString);
            }
        }
    }

    /// <summary>
    /// Composite By selector that tries multiple selectors in order
    /// </summary>
    public class CompositeBy : By
    {
        private readonly By[] _selectors;
        private static readonly ILogger Logger = LoggingConfig.CreateLogger<CompositeBy>();

        public CompositeBy(params By[] selectors)
        {
            _selectors = selectors ?? throw new ArgumentNullException(nameof(selectors));
        }

        public override IWebElement FindElement(ISearchContext context)
        {
            var exceptions = new List<Exception>();

            foreach (var selector in _selectors)
            {
                try
                {
                    Logger.LogDebug("Trying selector: {Selector}", selector);
                    var element = selector.FindElement(context);
                    Logger.LogDebug("✓ Element found with selector: {Selector}", selector);
                    return element;
                }
                catch (NoSuchElementException ex)
                {
                    Logger.LogDebug("✗ Element not found with selector: {Selector}", selector);
                    exceptions.Add(ex);
                }
                catch (Exception ex)
                {
                    Logger.LogDebug(ex, "Error with selector: {Selector}", selector);
                    exceptions.Add(ex);
                }
            }

            Logger.LogWarning("No element found with any of the {Count} selectors", _selectors.Length);
            throw new NoSuchElementException($"Unable to locate element using any of the {_selectors.Length} selectors. " +
                $"Last exception: {exceptions.LastOrDefault()?.Message}");
        }

        public override System.Collections.ObjectModel.ReadOnlyCollection<IWebElement> FindElements(ISearchContext context)
        {
            foreach (var selector in _selectors)
            {
                try
                {
                    Logger.LogDebug("Trying selector for elements: {Selector}", selector);
                    var elements = selector.FindElements(context);
                    if (elements.Count > 0)
                    {
                        Logger.LogDebug("✓ {Count} elements found with selector: {Selector}", elements.Count, selector);
                        return elements;
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogDebug(ex, "Error with selector: {Selector}", selector);
                }
            }

            Logger.LogDebug("No elements found with any selector, returning empty collection");
            return new System.Collections.ObjectModel.ReadOnlyCollection<IWebElement>(new List<IWebElement>());
        }

        public override string ToString()
        {
            return $"CompositeBy({string.Join(" OR ", _selectors.Select(s => s.ToString()))})";
        }
    }

    /// <summary>
    /// Extension methods for easier usage of custom selectors
    /// </summary>
    public static class CustomSelectorExtensions
    {
        /// <summary>
        /// Find element using custom button selector
        /// </summary>
        /// <param name="driver">WebDriver instance</param>
        /// <param name="buttonText">Button text to find</param>
        /// <returns>WebElement</returns>
        public static IWebElement FindButtonByText(this AppiumDriver driver, string buttonText)
        {
            return driver.FindElement(CustomSelectors.ButtonByText(buttonText));
        }

        /// <summary>
        /// Find element using custom TextView selector
        /// </summary>
        /// <param name="driver">WebDriver instance</param>
        /// <param name="text">TextView text to find</param>
        /// <returns>WebElement</returns>
        public static IWebElement FindTextViewByText(this AppiumDriver driver, string text)
        {
            return driver.FindElement(CustomSelectors.TextViewByText(text));
        }

        /// <summary>
        /// Find element using parsed Android selector
        /// </summary>
        /// <param name="driver">WebDriver instance</param>
        /// <param name="selectorString">Android selector string</param>
        /// <returns>WebElement</returns>
        public static IWebElement FindByAndroidSelector(this AppiumDriver driver, string selectorString)
        {
            return driver.FindElement(CustomSelectors.ParseAndroidSelector(selectorString));
        }

        /// <summary>
        /// Check if element exists using custom selector
        /// </summary>
        /// <param name="driver">WebDriver instance</param>
        /// <param name="selector">By selector</param>
        /// <returns>True if element exists</returns>
        public static bool ElementExists(this AppiumDriver driver, By selector)
        {
            try
            {
                driver.FindElement(selector);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
    }
}
