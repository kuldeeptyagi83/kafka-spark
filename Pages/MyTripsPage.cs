using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    public class MyTripsPage : BasePage
    {
        private static readonly new ILogger Logger = LoggerFactory.Create(builder => builder.AddConsole())
            .CreateLogger<MyTripsPage>();

        // Page elements
        private readonly By _titleLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView_Compact");
        private readonly By _tripNumberLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/StatusTextView_Compact");
        private readonly By _backButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/BackButton");
        private readonly By _goOnDutyLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Plot_Button_LTR");
        private readonly By _tripIssuesButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/NewQuery_Button_LTR");
        private readonly By _paymentsButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/ShowPaymentViewButton_LTR");
        private readonly By _homeButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button_LTR");


        // Coordinates for buttons that need to be clicked using coordinates
        private const int PAUSE_TRIP_BUTTON_X = 1063;
        private const int PAUSE_TRIP_BUTTON_Y = 808;
        private const int END_TRIP_BUTTON_X = 1713;
        private const int END_TRIP_BUTTON_Y = 820;
        private const int PAYMENTS_TRIP_BUTTON_X = 540;
        private const int PAYMENTS_TRIP_BUTTON_Y = 1070;

        
       // Area plot not available
        private const int ACKNOWLEDGE_BUTTON_X = 935;
        private const int ACKNOWLEDGE_BUTTON_Y = 1065;
        // Assigned booking button coordinates
        private const int ASSIGNED_BOOKING_BUTTON_X = 700;
        private const int ASSIGNED_BOOKING_BUTTON_Y = 1043;

        // Constructor
        public MyTripsPage() : base()
        {
            Logger.LogInformation("MyTripsPage initialized");
        }

        // Page methods

        /// <summary>
        /// Check if My Trips page is displayed
        /// </summary>
        /// <returns>True if My Trips page is displayed, false otherwise</returns>
        public bool IsMyTripsPageDisplayed()
        {
            try
            {

                IWebElement title = WaitForElementToBeVisible(_titleLocator);
                return title.Text.Contains("My Trips");
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Failed to verify My Trips page");
                return false;
            }
        }

        /// <summary>
        /// Click back button
        /// </summary>
        public void ClickBackButton()
        {
            Logger.LogInformation("Clicking back button");
            Driver.FindElement(_backButtonLocator).Click();
        }


        /// <summary>
        /// Verify all buttons on My Trips page
        /// </summary>
        public void VerifyAllMyTripsButtons()
        {
            Logger.LogInformation("Verifying all buttons on My Trips page");

            // Get all buttons on the page
            var elements = Driver.FindElements(By.XPath("//android.widget.Button"));
            IList<IWebElement> buttons = elements.Cast<IWebElement>().ToList();

            // Log the text of each button
            foreach (IWebElement button in buttons)
            {
                try
                {
                    string buttonText = button.Text;
                    Logger.LogInformation("Found button: {ButtonText}", buttonText);

                    // Verify button is displayed and enabled
                    if (button.Displayed && button.Enabled)
                    {
                        Logger.LogInformation("Button '{ButtonText}' is displayed and enabled", buttonText);
                    }
                    else
                    {
                        Logger.LogWarning("Button '{ButtonText}' is not displayed or not enabled", buttonText);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogWarning(ex, "Failed to verify button");
                }
            }

            Logger.LogInformation("All buttons on My Trips page verified");
        }

        /// <summary>
        /// Verify My Trips bottom panel buttons
        /// </summary>
        /// <returns>True if all buttons are displayed, false otherwise</returns>
        public bool VerifyMyTripsBottomPanelButtons()
        {
            Logger.LogInformation("Verifying My Trips bottom panel buttons");
            try
            {
                // Verify Trip Issues button
                bool tripIssuesButtonDisplayed = WaitForElementToBeVisible(_tripIssuesButtonLocator).Displayed;
                Logger.LogInformation("Trip Issues button displayed: {TripIssuesButtonDisplayed}", tripIssuesButtonDisplayed);

                // Verify Payments button
                bool paymentsButtonDisplayed = WaitForElementToBeVisible(_paymentsButtonLocator).Displayed;
                Logger.LogInformation("Payments button displayed: {PaymentsButtonDisplayed}", paymentsButtonDisplayed);

                // Verify Home button
                bool homeButtonDisplayed = WaitForElementToBeVisible(_homeButtonLocator).Displayed;
                Logger.LogInformation("Home button displayed: {HomeButtonDisplayed}", homeButtonDisplayed);

                // Verify go on Duty button
                bool _goOnDutyLocatorDisplayed = WaitForElementToBeVisible(_goOnDutyLocator).Displayed;
                Logger.LogInformation("Go ON duty button displayed: {GoOnDutyButtonDisplayed}", _goOnDutyLocatorDisplayed);

                return tripIssuesButtonDisplayed && paymentsButtonDisplayed && homeButtonDisplayed &&
                       _goOnDutyLocatorDisplayed;
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Failed to verify My Trips bottom panel buttons");
                return false;
            }
        }

        /// <summary>
        /// Get trip number
        /// </summary>
        /// <returns>Trip number as string</returns>
        public string GetTripNumber()
        {
            Logger.LogInformation("Getting trip number");
            try
            {
                string tripNumber = WaitForElementToBeVisible(_tripNumberLocator).Text;
                Logger.LogInformation("Trip number: {TripNumber}", tripNumber);
                return tripNumber;
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Failed to get trip number");
                return string.Empty;
            }
        }

        /// <summary>
        /// Click Trip Issues button
        /// </summary>
        public void ClickTripIssuesButton()
        {
            Logger.LogInformation("Clicking Trip Issues button");
            try
            {
                WaitForElementToBeVisible(_tripIssuesButtonLocator).Click();
                Logger.LogInformation("Trip Issues button clicked");
                clickCloseForTripAndPaymentsButton();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Trip Issues button");
                throw;
            }
        }

        /// <summary>
        /// Click Payments button
        /// </summary>
        public void ClickPaymentsButton()
        {
            Logger.LogInformation("Clicking Payments button");
            try
            {
                Driver.FindElement(_paymentsButtonLocator).Click();
                Logger.LogInformation("Payments button clicked");
                clickCloseForTripAndPaymentsButton();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Payments button");
                throw;
            }
        }

        /// <summary>
        /// Click Home button
        /// </summary>
        public void ClickHomeButton()
        {
            Logger.LogInformation("Clicking Home button");
            try
            {
                Driver.FindElement(_homeButtonLocator).Click();
                Logger.LogInformation("Home button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Home button");
                throw;
            }
        }

        /// <summary>
        /// Click Pause Trip button
        /// </summary>
        public void ClickPauseTripButton()
        {
            Logger.LogInformation("Clicking Pause Trip button");
            try
            {
                CreateClickAction(PAUSE_TRIP_BUTTON_X, PAUSE_TRIP_BUTTON_Y);
                Logger.LogInformation("Pause Trip button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Pause Trip button");
                throw;
            }
        }

        public void ClickAcknowledgeButton()
        {
            Logger.LogInformation("Clicking Acknowledge button");
            try
            {
                CreateClickAction(ACKNOWLEDGE_BUTTON_X, ACKNOWLEDGE_BUTTON_Y);
                Logger.LogInformation("Acknowledge button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Pause Trip button");
                throw;
            }
        }

        public void ClickAssignedBookingButton()
        {
            Logger.LogInformation("Clicking Assigned Booking button");
            try
            {
                CreateClickAction(ASSIGNED_BOOKING_BUTTON_X, ASSIGNED_BOOKING_BUTTON_Y);
                Logger.LogInformation("Assigned Booking button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Assigned Booking button");
                throw;
            }
        }

                public void ClickAssignedBookingButton1()
        {
            Logger.LogInformation("Clicking Assigned Booking button");
            try
            {
                CreateClickAction(698, 1040);
                Logger.LogInformation("Assigned Booking button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Assigned Booking button");
                throw;
            }
        }

        /// <summary>
        /// Click End Trip button
        /// </summary>
        public void ClickEndTripButton()
        {
            Logger.LogInformation("Clicking End Trip button");
            try
            {
                CreateClickAction(END_TRIP_BUTTON_X, END_TRIP_BUTTON_Y);
                Logger.LogInformation("End Trip button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click End Trip button");
                throw;
            }
        }
        
              public void ClickGoOnDutyButton()
        {
            Logger.LogInformation("Clicking Go On Duty button");
            try
            {
                Driver.FindElement(_goOnDutyLocator).Click();
                Logger.LogInformation("Go On Duty button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Go On Duty button");
                throw;
            }
        }
        
                public void clickCloseForTripAndPaymentsButton()
        {
            Logger.LogInformation("Clicking close button");
            try
            {
                CreateClickAction(PAYMENTS_TRIP_BUTTON_X, PAYMENTS_TRIP_BUTTON_Y);
                Logger.LogInformation("Close button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Close button");
                throw;
            }
        }
    }
}
