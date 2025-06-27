using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using System;
using MTIDriverAppTestAutomation.Utils;
using Microsoft.Extensions.Logging;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Base page class that all page objects extend
    /// Extends AndroidActions to provide access to Android-specific actions
    /// </summary>
    public abstract class BasePage : AndroidActions
    {
        protected static readonly ILogger Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<BasePage>();
        protected static readonly By ClearButtonLocator = By.XPath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/ButtonTextButton\" and @text='CLR']");

        // Default timeout for element initialization
        private static readonly TimeSpan ElementTimeout = TimeSpan.FromSeconds(15);

        /// <summary>
        /// Constructor
        /// </summary>
        protected BasePage() : base(DriverManager.Driver)
        {
            Logger.LogInformation("Initialized {PageName}", GetType().Name);
        }
        
        /// <summary>
        /// Get the driver instance
        /// </summary>
        protected new AndroidDriver Driver => base.Driver;

        /// <summary>
        /// Click clear button
        /// </summary>
        public void ClickClearButton()
        {
            Logger.LogInformation("Clicking clear button");
            var clearButton = Driver.FindElement(ClearButtonLocator);
            clearButton.Click();
            Logger.LogInformation("Clear button clicked");
        }

        /// <summary>
        /// Enter text by clicking on virtual keyboard buttons
        /// </summary>
        /// <param name="text">Text to enter</param>
        public void ClearAndEnterText(string text)
        {
            ClickClearButton();
            Logger.LogInformation("Entering text: {Text}", text);
            string buttonIdentifier = ".//android.widget.Button[@text='@BUTTON@']";
            char[] textEntered = text.ToCharArray();
            foreach (char c in textEntered)
            {
                try
                {
                    Driver.FindElement(By.XPath(buttonIdentifier.Replace("@BUTTON@", c.ToString()))).Click();
                }
                catch (Exception e)
                {
                    Logger.LogWarning(e, "Failed to click button for character: {Character}", c);
                }
            }
        }
    }
}
