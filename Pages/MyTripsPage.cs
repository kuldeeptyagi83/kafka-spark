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
        private readonly By _titleLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView");
        private readonly By _backButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/BackButton");
        private readonly By _refreshButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/RefreshButton");
        private readonly By _tripListLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TripList");
        private readonly By _tripNumberLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TripNumberTextView");
        private readonly By _tripIssuesButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TripIssuesButton");
        private readonly By _paymentsButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/PaymentsButton");
        private readonly By _homeButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/HomeButton");
        private readonly By _pauseTripButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/PauseTripButton");
        private readonly By _endTripButtonLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/EndTripButton");
        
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
                WaitForElementToBeVisible(_titleLocator);
                IWebElement title = Driver.FindElement(_titleLocator);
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
        /// Click refresh button
        /// </summary>
        public void ClickRefreshButton()
        {
            Logger.LogInformation("Clicking refresh button");
            Driver.FindElement(_refreshButtonLocator).Click();
        }
        
        /// <summary>
        /// Get list of trips
        /// </summary>
        /// <returns>List of trip elements</returns>
        public IList<IWebElement> GetTripList()
        {
            WaitForElementToBeVisible(_tripListLocator);
            var elements = Driver.FindElements(By.XPath("//android.widget.ListView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/TripList']/android.widget.LinearLayout"));
            return elements.Cast<IWebElement>().ToList();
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
        /// Verify My Trips section elements
        /// </summary>
        /// <returns>True if all elements are displayed, false otherwise</returns>
        public bool VerifyMyTripsSectionElements()
        {
            Logger.LogInformation("Verifying My Trips section elements");
            try
            {
                // Verify title
                WaitForElementToBeVisible(_titleLocator);
                bool titleDisplayed = Driver.FindElement(_titleLocator).Displayed;
                Logger.LogInformation("Title displayed: {TitleDisplayed}", titleDisplayed);

                // Verify trip list
                WaitForElementToBeVisible(_tripListLocator);
                bool tripListDisplayed = Driver.FindElement(_tripListLocator).Displayed;
                Logger.LogInformation("Trip list displayed: {TripListDisplayed}", tripListDisplayed);

                // Verify trip number
                WaitForElementToBeVisible(_tripNumberLocator);
                bool tripNumberDisplayed = Driver.FindElement(_tripNumberLocator).Displayed;
                Logger.LogInformation("Trip number displayed: {TripNumberDisplayed}", tripNumberDisplayed);

                return titleDisplayed && tripListDisplayed && tripNumberDisplayed;
            }
            catch (Exception ex)
            {
                Logger.LogWarning(ex, "Failed to verify My Trips section elements");
                return false;
            }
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
                WaitForElementToBeVisible(_tripIssuesButtonLocator);
                bool tripIssuesButtonDisplayed = Driver.FindElement(_tripIssuesButtonLocator).Displayed;
                Logger.LogInformation("Trip Issues button displayed: {TripIssuesButtonDisplayed}", tripIssuesButtonDisplayed);

                // Verify Payments button
                WaitForElementToBeVisible(_paymentsButtonLocator);
                bool paymentsButtonDisplayed = Driver.FindElement(_paymentsButtonLocator).Displayed;
                Logger.LogInformation("Payments button displayed: {PaymentsButtonDisplayed}", paymentsButtonDisplayed);

                // Verify Home button
                WaitForElementToBeVisible(_homeButtonLocator);
                bool homeButtonDisplayed = Driver.FindElement(_homeButtonLocator).Displayed;
                Logger.LogInformation("Home button displayed: {HomeButtonDisplayed}", homeButtonDisplayed);

                // Verify Pause Trip button
                WaitForElementToBeVisible(_pauseTripButtonLocator);
                bool pauseTripButtonDisplayed = Driver.FindElement(_pauseTripButtonLocator).Displayed;
                Logger.LogInformation("Pause Trip button displayed: {PauseTripButtonDisplayed}", pauseTripButtonDisplayed);

                // Verify End Trip button
                WaitForElementToBeVisible(_endTripButtonLocator);
                bool endTripButtonDisplayed = Driver.FindElement(_endTripButtonLocator).Displayed;
                Logger.LogInformation("End Trip button displayed: {EndTripButtonDisplayed}", endTripButtonDisplayed);

                return tripIssuesButtonDisplayed && paymentsButtonDisplayed && homeButtonDisplayed && 
                       pauseTripButtonDisplayed && endTripButtonDisplayed;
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
                WaitForElementToBeVisible(_tripNumberLocator);
                string tripNumber = Driver.FindElement(_tripNumberLocator).Text;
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
                WaitForElementToBeVisible(_tripIssuesButtonLocator);
                Driver.FindElement(_tripIssuesButtonLocator).Click();
                Logger.LogInformation("Trip Issues button clicked");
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
                WaitForElementToBeVisible(_paymentsButtonLocator);
                Driver.FindElement(_paymentsButtonLocator).Click();
                Logger.LogInformation("Payments button clicked");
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
                WaitForElementToBeVisible(_homeButtonLocator);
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
                WaitForElementToBeVisible(_pauseTripButtonLocator);
                Driver.FindElement(_pauseTripButtonLocator).Click();
                Logger.LogInformation("Pause Trip button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click Pause Trip button");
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
                WaitForElementToBeVisible(_endTripButtonLocator);
                Driver.FindElement(_endTripButtonLocator).Click();
                Logger.LogInformation("End Trip button clicked");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to click End Trip button");
                throw;
            }
        }
    }
}
