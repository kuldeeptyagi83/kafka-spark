using OpenQA.Selenium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Home screen
    /// </summary>
    public class HomePage : BasePage
    {
        private static readonly new ILogger<HomePage> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<HomePage>();

        // Element locators
        private readonly By LogoffButton = By.XPath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/LogoffButton_LTR\"]");
        private readonly By ConfirmLogoffButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton");
        private readonly By StartMeterButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/StartMeter_Button_LTR");
        private readonly By ConfirmStartMeterButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton");
        private readonly By DevicesButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DevicesButton");
        private readonly By NavigateToDeviceButton = By.XPath("//android.view.View[@content-desc='location_svg : configured_connected']");
        private readonly By SettingButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/SettingsButton_LTR");
        private readonly By AreYouSureStartMeterText = By.XPath("//android.widget.TextView[contains(@text, 'Are you sure you want to start the meter?')]");
        private readonly By AreYouSureStartMeterButton = By.XPath("//android.widget.Button[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton']");
        private readonly By MyTripsButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/MyTripsTextView_Compact");
        private readonly By LogOffButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/LogoffButton_LTR");
        private readonly By Vehicle = By.Id(" mtdata_taxi_tablet.mtdata_taxi_tablet:id/CarNumberTextView_LTR");

        /// <summary>
        /// Constructor
        /// </summary>
        public HomePage() : base()
        {
            // Page elements are initialized in BasePage constructor
        }

        /// <summary>
        /// Click logoff button
        /// </summary>
        public void ClickLogoffButton()
        {
            Logger.LogInformation("Clicking logoff button");

            try
            {
                Driver.FindElement(LogoffButton).Click();
                Logger.LogInformation("Logoff button clicked");
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Failed to click logoff button");
                throw;
            }
        }

        /// <summary>
        /// Click confirm logoff button
        /// </summary>
        public void ClickConfirmLogoffButton()
        {
            Logger.LogInformation("Clicking confirm logoff button");
            Driver.FindElement(ConfirmLogoffButton).Click();
            Logger.LogInformation("Confirm logoff button clicked");
        }

        /// <summary>
        /// Click start meter button
        /// </summary>
        public void ClickStartMeterButton()
        {
            Logger.LogInformation("Clicking start meter button");
            Driver.FindElement(StartMeterButton).Click();
            ClickElementIfPresent(AreYouSureStartMeterButton);
            Logger.LogInformation("Start meter button clicked");
        }

        /// <summary>
        /// Click my trips button
        /// </summary>
        public void ClickMyTripsButton()
        {
            Logger.LogInformation("Clicking my trips button");
            Driver.FindElement(MyTripsButton).Click();
            Logger.LogInformation("My trips button clicked");
        }

        /// <summary>
        /// Click setting button
        /// </summary>
        public void ClickSettingButton()
        {
            Logger.LogInformation("Clicking setting button");
            Driver.FindElement(SettingButton).Click();
            Logger.LogInformation("Setting button clicked");
        }

        /// <summary>
        /// Navigate to Devices page
        /// </summary>
        /// <returns>DevicesPage instance for method chaining</returns>
        public DevicesPage NavigateToDevices()
        {
            Logger.LogInformation("Navigating to Devices page");

            try
            {
                WaitForElementPresence(NavigateToDeviceButton);
                Driver.FindElement(NavigateToDeviceButton).Click();
                Logger.LogInformation("Devices button clicked");

                // Return a new DevicesPage instance to allow for method chaining
                return new DevicesPage();
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Failed to navigate to Devices page");
                throw;
            }
        }

        /// <summary>
        /// Navigate to Devices page and ensure Shadow Meter is connected
        /// </summary>
        /// <returns>DevicesPage instance for method chaining</returns>
        public DevicesPage NavigateToDevicesAndConnectShadowMeter()
        {
            Logger.LogInformation("Navigating to Devices page and connecting Shadow Meter");

            try
            {
                // Navigate to Devices page and get the DevicesPage instance
                var devicesPage = NavigateToDevices();

                // Check if shadow meter is connected and connect if needed
                if (!devicesPage.IsShadowMeterConnected())
                {
                    devicesPage.ClickConnectByDeviceName(TestConstants.BluetoothTerminalName);
                }

                return devicesPage;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Failed to connect Shadow Meter");
                throw;
            }
        }

        /// <summary>
        /// Check if home page is displayed
        /// </summary>
        /// <returns>true if home page is displayed, false otherwise</returns>
        public bool IsHomePageDisplayed()
        {
            try
            {
                WaitForElement(LogOffButton, 30);
                Logger.LogInformation("Home page is displayed");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Home page is not displayed");
                return false;
            }
        }

        public bool CheckVehicleIsDisplayed()
        {
            try
            {
                WaitForElement(Vehicle, 30);
                Logger.LogInformation("Vehicle is displayed");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Vehicle is not displayed");
                return false;
            }
        }

  
    }
}
