using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Devices screen
    /// </summary>
    public class DevicesPage : BasePage
    {
        private static readonly new ILogger<DevicesPage> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<DevicesPage>();

        // Page title
        private readonly By DevicesPageTitle = By.XPath("//android.widget.TextView[@text='Devices']");

        // Back button
        private readonly By BackButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Close_Button_Left");

        // Shadow Meter row elements
        private readonly By ShadowMeterDevice = By.XPath("//android.widget.TextView[@text='Shadow Meter']");
        private readonly By ShadowMeterDisconnectedStatus = By.XPath("//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Disconnected_TextView']");
        private readonly By ShadowMeterConnectedStatus = By.XPath("//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Connected_TextView']");
        private readonly By ShadowMeterConnectButton = By.XPath("//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/ConnectButton']");
        private readonly By ShadowMeterDisconnectButton = By.XPath("//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DisconnectButton']");

        // Bluetooth/terminal dropdown for Shadow Meter
        private readonly By ShadowMeterBluetoothDropdown = By.XPath("//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceAddress_Spinner']");

        // Unable to connect Shadow Meter
        private readonly By ShadowMeterUnableText = By.XPath("//android.widget.TextView[contains(@text, 'Unable to connect Shadow Meter')]");
        private readonly By AcknowledgeButton = By.XPath("//android.widget.Button[contains(@text, 'Acknowledge')]");

        /// <summary>
        /// Constructor
        /// </summary>
        public DevicesPage() : base()
        {
            // Call the BasePage constructor which will initialize driver, wait, and finger from AndroidActions
            // Page elements are initialized in BasePage constructor
        }

        /// <summary>
        /// Check if Devices page is displayed
        /// </summary>
        /// <returns>true if Devices page is displayed, false otherwise</returns>
        public bool IsDevicesPageDisplayed()
        {
            try
            {
                WaitForElement(DevicesPageTitle);
                Logger.LogInformation("Devices page is displayed");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Devices page is not displayed");
                return false;
            }
        }

        /// <summary>
        /// Click Back button
        /// </summary>
        public void ClickBackButton()
        {
            Logger.LogInformation("Clicking Back button");
            WaitForElement(BackButton);
            Driver.FindElement(BackButton).Click();
            Logger.LogInformation("Back button clicked");
        }

        /// <summary>
        /// Check if Shadow Meter is displayed in the devices list
        /// </summary>
        /// <returns>true if Shadow Meter is displayed, false otherwise</returns>
        public bool IsShadowMeterDisplayed()
        {
            try
            {
                WaitForElement(ShadowMeterDevice);
                Logger.LogInformation("Shadow Meter is displayed in the devices list");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Shadow Meter is not displayed in the devices list");
                return false;
            }
        }

        /// <summary>
        /// Check if Shadow Meter is connected
        /// </summary>
        /// <returns>true if Shadow Meter is connected, false otherwise</returns>
        public bool IsShadowMeterConnected()
        {
            try
            {
                WaitForElement(ShadowMeterConnectedStatus, 5);
                Logger.LogInformation("Shadow Meter status is Connected");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Shadow Meter status is not Connected");
                if (IsElementDisplayed(ShadowMeterUnableText))
                {
                    Driver.FindElement(AcknowledgeButton).Click();
                    return false;
                }
                return false;
            }
        }

        /// <summary>
        /// Click connect button for Shadow Meter
        /// </summary>
        public void ConnectShadowMeter()
        {
            // Click the Connect button
            ClickConnectByDeviceName("Shadow Meter");
            Logger.LogInformation("Clicked Connect button for shadow meter");
        }

        /// <summary>
        /// Ensure Shadow Meter is connected
        /// Checks if Shadow Meter is connected, and if not, connects it
        /// </summary>
        /// <param name="bluetoothAddress">The Bluetooth address to use for connection</param>
        /// <returns>true if Shadow Meter is connected (either already or after connecting), false otherwise</returns>
        public bool EnsureShadowMeterIsConnected(string bluetoothAddress)
        {
            Logger.LogInformation("Ensuring Shadow Meter is connected");

            try
            {
                // Check if Shadow Meter is already connected
                if (IsShadowMeterConnected())
                {
                    Logger.LogInformation("Shadow Meter is already connected");
                    return true;
                }

                // Shadow Meter is not connected, so connect it
                Logger.LogInformation("Shadow Meter is not connected, connecting now");

                // Select the terminal for Shadow Meter
                SelectTerminalForShadowMeter("Shadow Meter", bluetoothAddress);

                // Click connect button
                ConnectShadowMeter();

                // Retry logic for connecting Shadow Meter
                const int maxRetries = 2;
                int attempt = 0;
                bool connected = false;

                while (attempt < maxRetries)
                {
                    // Verify connection was successful
                    connected = IsShadowMeterConnected();
                    if (connected)
                    {
                        Logger.LogInformation($"Successfully connected Shadow Meter on attempt {attempt + 1}");
                        break;
                    }
                    else
                    {
                        Logger.LogWarning($"Failed to connect Shadow Meter on attempt {attempt + 1}");
                        if (attempt < maxRetries - 1)
                        {
                            // Optionally, add a short delay before retrying
                            System.Threading.Thread.Sleep(1000);
                            ConnectShadowMeter();
                        }
                    }
                    attempt++;
                }

                return connected;
            }
            catch (System.Exception e)
            {
                Logger.LogError(e, "Error ensuring Shadow Meter is connected");
                return false;
            }
        }

        /// <summary>
        /// Check if Shadow Meter status is Disconnected
        /// </summary>
        /// <returns>true if Shadow Meter status is Disconnected, false otherwise</returns>
        public bool IsShadowMeterDisconnected()
        {
            try
            {
                WaitForElement(ShadowMeterDisconnectedStatus);
                Logger.LogInformation("Shadow Meter status is Disconnected");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Shadow Meter status is not Disconnected");
                return false;
            }
        }

        /// <summary>
        /// Find and click a button associated with a specific device name
        /// Uses parent-child relationship in XPath
        /// </summary>
        /// <param name="deviceName">The name of the device to connect to</param>
        public void ClickConnectByDeviceName(string deviceName)
        {
            Logger.LogInformation("Attempting to connect to device: {DeviceName}", deviceName);

            try
            {
                // Combined XPath using parent-child relationship
                string xpath = $"//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='{deviceName}']" +
                              "/parent::*/parent::*" +  // Navigate up to common ancestor
                              "//android.widget.Button[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/ConnectButton']";

                var connectButton = Driver.FindElement(By.XPath(xpath));
                WaitForElementToBeClickable(connectButton);
                connectButton.Click();
                Logger.LogInformation("Successfully clicked connect button for device: {DeviceName}", deviceName);
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Failed to connect to device: {DeviceName}", deviceName);
            }
        }

        /// <summary>
        /// Find Shadow Meter row by device name, status, and Bluetooth address
        /// </summary>
        /// <param name="deviceName">Device name to find</param>
        /// <param name="status">Status to find</param>
        /// <param name="bluetoothAddress">Bluetooth address to find</param>
        /// <returns>true if row is found with all matching criteria, false otherwise</returns>
        public bool FindDeviceRowByDetails(string deviceName, string status, string bluetoothAddress)
        {
            try
            {
                string deviceRowXPath = $"//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='{deviceName}']" +
                                       "/parent::*/parent::*";
                var deviceRow = Driver.FindElement(By.XPath(deviceRowXPath));

                // Find status within the same row
                var statusLocator = By.XPath($".//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Connected_TextView' and @text='{status}']");
                var statusElement = deviceRow.FindElement(statusLocator);

                // Find Bluetooth address within the same row
                var addressLocator = By.XPath($".//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and contains(@text, '{bluetoothAddress}')]");
                var addressElement = deviceRow.FindElement(addressLocator);

                // Find Connect button within the same row
                var connectButtonLocator = By.XPath(".//android.widget.Button[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DisconnectButton']");
                var connectButtonElement = deviceRow.FindElement(connectButtonLocator);

                Logger.LogInformation("Found device row with name: {DeviceName}, status: {Status}, address: {Address}",
                    deviceName, status, bluetoothAddress);

                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Failed to find device row with specified details");
                return false;
            }
        }

        /// <summary>
        /// Click Bluetooth dropdown and select option for Shadow Meter
        /// </summary>
        /// <param name="deviceName">Device name</param>
        /// <param name="bluetoothAddress">Bluetooth address to select</param>
        public void SelectTerminalForShadowMeter(string deviceName, string bluetoothAddress)
        {
            Logger.LogInformation("Selecting terminal for Shadow Meter");

            const int maxRetries = 2;
            const int retryDelayMs = 1000;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    Logger.LogInformation($"Attempt {attempt} of {maxRetries} to select terminal for Shadow Meter");

                    // Find the Shadow Meter row using XPath ancestor
                    string deviceRowXPath = $"//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='{deviceName}']" +
                                           "/parent::*/parent::*";
                    var shadowMeterRow = WaitForElement(By.XPath(deviceRowXPath));

                    // Find the Bluetooth dropdown within the row
                    var dropdownElement = shadowMeterRow.FindElement(
                        By.XPath(".//android.widget.Spinner[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceAddress_Spinner']")
                    );

                    // Click the dropdown
                    dropdownElement.Click();
                    Logger.LogInformation("Clicked Bluetooth dropdown for Shadow Meter");

                    // Wait for dropdown options to appear and select terminal
                    // Using UIAutomator selector for better performance and reliability
                    var terminalOptionLocator = MobileBy.AndroidUIAutomator($"new UiSelector().text(\"{bluetoothAddress}\")");
                    
                    // Wait for the terminal option to be available with retry logic
                    var terminalElement = WaitForElement(terminalOptionLocator, 5);
                    
                    // Click the terminal option
                    terminalElement.Click();
                    Logger.LogInformation($"Successfully selected bluetooth option '{bluetoothAddress}' for Shadow Meter on attempt {attempt}");
                    
                    // If we reach here, the operation was successful
                    return;
                }
                catch (System.Exception e)
                {
                    Logger.LogWarning(e, $"Attempt {attempt} failed to select bluetooth option '{bluetoothAddress}' for Shadow Meter");
                    
                    if (attempt == maxRetries)
                    {
                        Logger.LogError($"Failed to select bluetooth option after {maxRetries} attempts");
                        throw new System.Exception($"Failed to select terminal '{bluetoothAddress}' for Shadow Meter after {maxRetries} attempts", e);
                    }
                    
                    // Wait before retrying
                    Logger.LogInformation($"Waiting {retryDelayMs}ms before retry attempt {attempt + 1}");
                    System.Threading.Thread.Sleep(retryDelayMs);
                }
            }
        }
    }
}
