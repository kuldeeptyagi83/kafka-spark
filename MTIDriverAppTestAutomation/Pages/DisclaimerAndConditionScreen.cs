using OpenQA.Selenium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Disclaimer screen
    /// </summary>
    public class DisclaimerAndConditionScreen : BasePage
    {
        private static readonly new ILogger<DisclaimerAndConditionScreen> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<DisclaimerAndConditionScreen>();

        // Element locators
        private readonly By TitleTextView = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView");
        private readonly By AcceptButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton");
        private readonly By CancelButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton");
        private readonly By AcknowledgeButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/CenterBottomMenu_View");

        /// <summary>
        /// Constructor
        /// </summary>
        public DisclaimerAndConditionScreen() : base()
        {
            // Page elements are initialized in BasePage constructor
        }

        /// <summary>
        /// Click the Accept button on the disclaimer page
        /// </summary>
        public void ClickDisclaimerAcceptButton()
        {
            WaitForElementAttributeValue(Driver.FindElement(TitleTextView), "text", "Disclaimer");
            Driver.FindElement(AcceptButton).Click();
        }

        /// <summary>
        /// Click the Cancel/Decline button on the disclaimer page
        /// </summary>
        public void ClickDisclaimerCancelButton()
        {
            WaitForElementAttributeValue(Driver.FindElement(TitleTextView), "text", "Disclaimer");
            Driver.FindElement(CancelButton).Click();
        }

        /// <summary>
        /// Click the Accept button on the Terms and Conditions page
        /// </summary>
        public void ClickTnCAcceptButton()
        {
            WaitForElementAttributeValue(Driver.FindElement(TitleTextView), "text", "Terms And Conditions");
            Driver.FindElement(AcceptButton).Click();
        }

        /// <summary>
        /// Click the Cancel/Decline button on the Terms and Conditions page
        /// </summary>
        public void ClickTnCCancelButton()
        {
            WaitForElementAttributeValue(Driver.FindElement(TitleTextView), "text", "Terms And Conditions");
            Driver.FindElement(CancelButton).Click();
        }

        /// <summary>
        /// Click the Acknowledge button on the disclaimer page
        /// </summary>
        public void ClickAcknowledgeButton()
        {
            Driver.FindElement(AcknowledgeButton).Click();
        }

        /// <summary>
        /// Verify the disclaimer page is displayed
        /// </summary>
        /// <returns>true if the disclaimer page is displayed, false otherwise</returns>
        public bool IsDisclaimerScreenDisplayed()
        {
            try
            {
                // Use the method that combines waiting for visibility and attribute value
                WaitForElementAttributeValue(Driver.FindElement(TitleTextView), "text", "Disclaimer");
                Logger.LogInformation("Disclaimer page is displayed");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Disclaimer page is not displayed");
                return false;
            }
        }

        /// <summary>
        /// Verify the Terms and Conditions page is displayed
        /// </summary>
        /// <returns>true if the Terms and Conditions page is displayed, false otherwise</returns>
        public bool IsTermsAndConditionScreenDisplayed()
        {
            try
            {
                // Use the method that combines waiting for visibility and attribute value
                WaitForElementAttributeValue(Driver.FindElement(TitleTextView), "text", "Terms And Conditions");
                Logger.LogInformation("Terms and Conditions page is displayed");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Terms and Conditions page is not displayed");
                return false;
            }
        }
    }
}
