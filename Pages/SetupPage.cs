using OpenQA.Selenium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Setup screen
    /// </summary>
    public class SetupPage : BasePage
    {
        private static readonly new ILogger<SetupPage> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<SetupPage>();

        // Element locators
        private readonly By AdminPinTextView = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AdminPINTextView");
        private readonly By UriText = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/ServerAddress_Text");
        private readonly By PortText = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Port_Text");
        private readonly By AssetIdText = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AssetId_Text");
        private readonly By ConnectButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/UpdateSettingsButton");
        private readonly By ClearButton = By.XPath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/ButtonTextButton\" and @text='CLR']");
        private readonly By SettingButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/SetupButton");
        private readonly By Title = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView");

        // Enter PIN to modify connection settings element
        private readonly By ConnectionSettingPinTitle = By.XPath("//android.widget.TextView[contains(@text, 'Enter PIN to modify connection settings')]");

        /// <summary>
        /// Constructor
        /// </summary>
        public SetupPage() : base()
        {
            // Page elements are initialized in BasePage constructor
        }

        /// <summary>
        /// Setup app for testing
        /// </summary>
        public void EnterUriPortAndAsset()
        {
            Logger.LogInformation("Entering app connection details");

            // Enter URI
            EnterURI(null);

            // Enter port
            EnterPort(null);

            // Enter asset ID
            EnterAssetId(null);

            // Click connect
            ClickConnect();

            Logger.LogInformation("App connection details completed successfully");
        }

        /// <summary>
        /// Enter admin PIN
        /// </summary>
        /// <param name="adminPin">PIN to enter (optional, reads from config if null)</param>
        public void EnterAdminPinOnSetup(string adminPin)
        {
            string pin = adminPin ?? TestConstants.DefaultAdminPin;

            Logger.LogInformation("Entering admin PIN: {Pin}", pin);

            // Enter the value of pin
            ClearAndEnterText(pin);
            Logger.LogInformation("Admin PIN entered successfully");
        }

        /// <summary>
        /// Enter URI
        /// </summary>
        /// <param name="uri">URI to enter (optional, reads from config if null)</param>
        public void EnterURI(string? uri)
        {
            string serverUri = uri ?? TestConstants.SetupUri;

            Driver.FindElement(UriText).Click();

            // Enter the URI
            ClearAndEnterText(serverUri);
            Logger.LogInformation("URI entered successfully");
        }

        /// <summary>
        /// Enter port
        /// </summary>
        /// <param name="port">Port to enter (optional, reads from config if null)</param>
        public void EnterPort(string? port)
        {
            string serverPort = port ?? TestConstants.SetupPort;

            Logger.LogInformation("Entering port: {Port}", serverPort);

            Driver.FindElement(PortText).Click();

            // Enter the port
            ClearAndEnterText(serverPort);
            Logger.LogInformation("Port entered successfully");
        }

        /// <summary>
        /// Enter asset ID
        /// </summary>
        /// <param name="assetId">Asset ID to enter (optional, reads from config if null)</param>
        public void EnterAssetId(string? assetId)
        {
            string id = assetId ?? TestConstants.SetupAssetId;

            Logger.LogInformation("Entering asset ID: {AssetId}", id);

            Driver.FindElement(AssetIdText).Click();

            // Enter the asset ID
            ClearAndEnterText(id);
            Logger.LogInformation("Asset ID entered successfully");
        }

        /// <summary>
        /// Click clear button
        /// </summary>
        public new void ClickClearButton()
        {
            Logger.LogInformation("Clicking clear button");
            Driver.FindElement(ClearButton).Click();
            Logger.LogInformation("Clear button clicked");
        }

        /// <summary>
        /// Click connect button
        /// </summary>
        public void ClickConnect()
        {
            Logger.LogInformation("Clicking connect button");
            Driver.FindElement(ConnectButton).Click();
            Logger.LogInformation("Connect button clicked");
        }

        /// <summary>
        /// Click setting button
        /// </summary>
        public void ClickSettingOnDispatchSystem()
        {
            Logger.LogInformation("Clicking setting button");
            Driver.FindElement(SettingButton).Click();
            Logger.LogInformation("Setting button clicked");
        }

        /// <summary>
        /// Check if SetupPageForURI is displayed
        /// </summary>
        /// <returns>true if SetupPageForURI is displayed, false otherwise</returns>
        public bool IsSetupPageDisplayedForURI()
        {
            try
            {
                WaitForElement(Driver.FindElement(Title));
                Logger.LogInformation("SetupPageForURI is displayed");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "SetupPageForURI is not displayed");
                return false;
            }
        }

        /// <summary>
        /// Check if SetupForAdminPin is displayed
        /// </summary>
        /// <returns>true if SetupForAdminPin is displayed, false otherwise</returns>
        public bool IsSetupPageDisplayedForAdminPin()
        {
            try
            {
                WaitForElement(Driver.FindElement(ConnectionSettingPinTitle));
                Logger.LogInformation("SetupForAdminPin is displayed");
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "SetupForAdminPin is not displayed");
                return false;
            }
        }
    }
}
