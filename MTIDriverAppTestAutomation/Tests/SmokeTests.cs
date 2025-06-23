using NUnit.Framework;
using MTIDriverAppTestAutomation.Pages;
using MTIDriverAppTestAutomation.Utils;
using Microsoft.Extensions.Logging;

namespace MTIDriverAppTestAutomation.Tests
{
    /// <summary>
    /// Test class for trip-related functionality
    /// </summary>
    [TestFixture]
    [ScreenshotOnFailure]
    public class SmokeTests : BaseTest
    {
        private static readonly ILogger<SmokeTests> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<SmokeTests>();

        [Test]
        [Description("verify the app is running in the foreground, not in the background")]
        public void VerifyAppIsNotInBackground()
        {
            AppiumUtils.CheckAppIsNotInBackground(TestConstants.AppPackage);
        }

        [Test]
        [Description("Cancel on disclaimer screen navigate back to setup screen")]
        public void ClickCancelOnDisclaimer()
        {
            DisclaimerAndConditionScreen.ClickDisclaimerCancelButton();
            Assert.IsTrue(SetupPage.IsSetupPageDisplayedForURI(), "Setup page should be displayed");
        }

        [Test]
        [Description("Accept on disclaimer screen navigate to T&A screen")]
        public void ClickAcceptOnDisclaimer()
        {
            DisclaimerAndConditionScreen.ClickDisclaimerAcceptButton();
            //TODO: Fix as per flow
            //Assert.IsTrue(DisclaimerAndConditionScreen.IsTermsAndConditionScreenDisplayed(), "Terms and Condition page should be displayed");
            Assert.IsTrue(LoginPage.IsLoginPageDisplayed(), "Login page should be displayed");
        }

        [Test]
        [Description("Verify login functionality with valid credentials")]
        public void LoginWithValidCredentials()
        {
            // Accept disclaimer
            DisclaimerAndConditionScreen.ClickDisclaimerAcceptButton();
            //TODO: Fix as per flow
            // Accept T&A
            //DisclaimerAndConditionScreen.ClickTnCAcceptButton();

            // Login with default credentials from config
            var homePage = LoginPage.LoginWithDefaultCredentials();

            // Verify home page is displayed
            Assert.IsTrue(homePage.IsHomePageDisplayed(), "Home page should be displayed after login");
        }

        [Test]
        [Description("Verify login functionality with Invalid credentials")]
        public void LoginWithInvalidCredentials()
        {
            // Accept disclaimer
            DisclaimerAndConditionScreen.ClickDisclaimerAcceptButton();
            //TODO: Fix as per flow
            // Accept T&A
            //DisclaimerAndConditionScreen.ClickTnCAcceptButton();

            // Login with invalid credentials
            LoginPage.Login("123", "456");

            // Verify home page is not displayed
            Assert.IsTrue(LoginPage.IsLoginFailedDisplayed(), "Login Failed screen should be displayed");
        }

        [Test]
        [Description("Verify cancel on login screen navigate back to disclaimer or T&C page")]
        public void ClickCancelOnLoginScreen()
        {
            // Accept disclaimer
            DisclaimerAndConditionScreen.ClickDisclaimerAcceptButton();
            //TODO: Fix as per flow
            // Accept T&A
            //DisclaimerAndConditionScreen.ClickTnCAcceptButton();

            // Click cancel button on login page
            LoginPage.ClickCancelButton();
            //TODO: Fix as per flow
            // Verify Terms and condition page is displayed
            //Assert.IsTrue(DisclaimerAndConditionScreen.IsTermsAndConditionScreenDisplayed(), "Terms and condition page should be displayed after clicking cancel on login");

            // Verify disclaimer page is displayed
            Assert.IsTrue(DisclaimerAndConditionScreen.IsDisclaimerScreenDisplayed(), "Disclaimer page should be displayed after clicking cancel on login");
        }

        [Test]
        [Description("Verify Shadow Meter is displayed and connected")]
        public void VerifyShadowMeterDetails()
        {
            Logger.LogInformation("Starting test to verify Shadow Meter details");

            // Accept disclaimer
            DisclaimerAndConditionScreen.ClickDisclaimerAcceptButton();
            //TODO: Fix as per flow
            // Accept T&A
            //DisclaimerAndConditionScreen.ClickTnCAcceptButton();
            // Login with default credentials from config
            var homePage = LoginPage.LoginWithDefaultCredentials();

            // Navigate to Devices page
            homePage.NavigateToDevices();

            // Verify Devices page is displayed
            Assert.IsTrue(DevicePage.IsDevicesPageDisplayed(), "Devices page should be displayed");

            // Verify Shadow Meter details
            Assert.IsTrue(DevicePage.IsShadowMeterDisplayed(), "Shadow Meter should be displayed in the devices list");
            Assert.IsTrue(DevicePage.IsShadowMeterDisconnected(), "Shadow Meter status should be Disconnected");
            DevicePage.SelectTerminalForShadowMeter("Shadow Meter", TestConstants.BluetoothTerminalName);
            DevicePage.ClickConnectForShadowMeter();

            //TODO: Use hard assertion instead of soft
            Assert.IsTrue(DevicePage.IsShadowMeterConnected(), "Shadow Meter connection Status should be Connected");
            // Alternative approach using the findDeviceRowByDetails method
            Assert.IsTrue(DevicePage.FindDeviceRowByDetails("Shadow Meter", "Connected", TestConstants.BluetoothTerminalName),
                    "Should find Shadow Meter row with Connected status and correct Bluetooth address");

            Logger.LogInformation("Shadow Meter details verified successfully");
        }

        [Test]
        [Description("Verify all details on the My Trips page")]
        public void VerifyMyTripsPageDetails()
        {
            Logger.LogInformation("Starting test to verify My Trips page details");

            // Accept disclaimer
            DisclaimerAndConditionScreen.ClickDisclaimerAcceptButton();
            //TODO: Fix as per flow
            // Accept T&A
            //DisclaimerAndConditionScreen.ClickTnCAcceptButton();
            // Login with default credentials from config
            var homePage = LoginPage.LoginWithDefaultCredentials();

            // Ensure Shadow Meter is connected before starting meter
            Logger.LogInformation("Ensuring Shadow Meter is connected before starting meter");
            var devicesPage = homePage.NavigateToDevices();
            bool shadowMeterConnected = devicesPage.EnsureShadowMeterIsConnected(TestConstants.BluetoothTerminalName);
            Assert.IsTrue(shadowMeterConnected, "Shadow Meter should be connected before starting meter");
            // Navigate back to home page
            devicesPage.ClickBackButton();

            // Step 1: Start meter to navigate to My Trips page
            Logger.LogInformation("Step 1: Starting meter to navigate to My Trips page");
            homePage.ClickStartMeterButton();
            Assert.IsTrue(MyTripsPage.IsMyTripsPageDisplayed(), "My trips page should be displayed after starting meter");

            // Step 2: Verify all elements are displayed on the My Trips page
            Logger.LogInformation("Step 2: Verifying my trips section elements on My Trips page");
            Assert.IsTrue(MyTripsPage.VerifyMyTripsSectionElements(), "My trips section elements should be displayed on My Trips page");

            // Step 3: Verify buttons on the My Trips page
            Logger.LogInformation("Step 3: Verifying MyTripsBottomPanel buttons on My Trips page");
            Assert.IsTrue(MyTripsPage.VerifyMyTripsBottomPanelButtons(), "MyTripsBottomPanel buttons should be displayed on My Trips page");

            // Step 4: Verify specific values on the My Trips page
            Logger.LogInformation("Step 4: Verifying specific values on My Trips page");

            // Get and verify trip number
            string tripNumber = MyTripsPage.GetTripNumber();
            Assert.IsFalse(string.IsNullOrEmpty(tripNumber), "Trip number should not be empty");
            Logger.LogInformation("Trip number: {TripNumber}", tripNumber);

            // Click Trip Issues button
            MyTripsPage.ClickTripIssuesButton();
            // Add verification for Trip Issues button functionality if needed

            // Click Payments button
            MyTripsPage.ClickPaymentsButton();
            // Add verification for Payments button functionality if needed

            // Click Home button
            MyTripsPage.ClickHomeButton();
            // Verify navigation to Home page
            Assert.IsTrue(homePage.IsHomePageDisplayed(), "Home page should be displayed after clicking Home button");

            homePage.ClickMyTripsButton();

            // Click Pause trip button
            MyTripsPage.ClickPauseTripButton();
            // Add verification for Pause trip button functionality if needed

            // Click End Trip button
            MyTripsPage.ClickEndTripButton();
            // Add verification for End trip button functionality if needed

            // Note: FareBreakdownPage and TripPage need to be created
            // fareBreakdownPage.IsFareBreakdownPageDisplayed();
            // fareBreakdownPage.ClickEndTripButton();
            // tripPage.ClickHomeButton();

            Logger.LogInformation("My Trips page details verified successfully");
        }
    }
}
