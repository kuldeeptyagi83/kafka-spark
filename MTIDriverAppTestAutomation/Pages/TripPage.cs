using OpenQA.Selenium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Trip screen
    /// </summary>
    public class TripPage : BasePage
    {
        private static readonly new ILogger<TripPage> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<TripPage>();
        
        // Element locators
        private readonly By HomeButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button");
        
        /// <summary>
        /// Constructor
        /// </summary>
        public TripPage() : base()
        {
            Logger.LogInformation("TripPage initialized");
        }

        /// <summary>
        /// Click home button
        /// </summary>
        public void ClickHomeButton()
        {
            Logger.LogInformation("Clicking home button");
            Driver.FindElement(HomeButton).Click();
            Logger.LogInformation("Home button clicked");
        }
    }
}
