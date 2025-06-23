using OpenQA.Selenium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Fare Breakdown screen
    /// </summary>
    public class FareBreakdownPage : BasePage
    {
        private static readonly new ILogger<FareBreakdownPage> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<FareBreakdownPage>();
        
        // Element locators
        private readonly By FareBreakdownTitle = By.XPath("//android.widget.TextView[contains(@text, 'Fare Breakdown')]");
        
        // Coordinates for buttons that may need to be clicked using coordinates
        private const int RetryButtonX = 455;
        private const int RetryButtonY = 1100;
        
        private const int EndTripButtonX = 1403;
        private const int EndTripButtonY = 1100;
        
        /// <summary>
        /// Constructor
        /// </summary>
        public FareBreakdownPage() : base()
        {
            Logger.LogInformation("FareBreakdownPage initialized");
        }
        
        /// <summary>
        /// Check if Fare Breakdown page is displayed
        /// </summary>
        public bool IsFareBreakdownPageDisplayed()
        {
            try
            {
                bool isDisplayed = IsElementDisplayed(FareBreakdownTitle);
                if (isDisplayed)
                {
                    Logger.LogInformation("Fare Breakdown page is displayed");
                }
                else
                {
                    Logger.LogWarning("Fare Breakdown page is not displayed");
                }
                return isDisplayed;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Fare Breakdown page is not displayed");
                return false;
            }
        }

        /// <summary>
        /// Click retry button using coordinates
        /// </summary>
        public void ClickRetryButton()
        {
            CreateClickAction(RetryButtonX, RetryButtonY);
            Logger.LogInformation("Retry button clicked");
        }

        /// <summary>
        /// Click end trip button using coordinates
        /// </summary>
        public void ClickEndTripButton()
        {
            CreateClickAction(EndTripButtonX, EndTripButtonY);
            Logger.LogInformation("End trip button clicked");
        }
    }
}
