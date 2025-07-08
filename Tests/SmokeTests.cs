using NUnit.Framework;
using MTIDriverAppTestAutomation.Pages;
using MTIDriverAppTestAutomation.Utils;
using Microsoft.Extensions.Logging;
using OpenQA.Selenium.DevTools;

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
            Assert.That(SetupPage.IsSetupPageDisplayedForURI(), Is.True, "Setup page should be displayed");
        }

        [Test]
        [Description("Accept on disclaimer screen navigate to T&A screen")]
        public void ClickAcceptOnDisclaimer()
        {
            DisclaimerAndConditionScreen.ClickDisclaimerAcceptButton();
            //TODO: Fix as per flow
            //Assert.IsTrue(DisclaimerAndConditionScreen.IsTermsAndConditionScreenDisplayed(), "Terms and Condition page should be displayed");
            Assert.That(LoginPage.IsLoginPageDisplayed(), Is.True, "Login page should be displayed");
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
            Assert.That(homePage.IsHomePageDisplayed(), Is.True, "Home page should be displayed after login");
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
            Assert.That(LoginPage.IsLoginFailedDisplayed(), Is.True, "Login Failed screen should be displayed");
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
            Assert.That(DisclaimerAndConditionScreen.IsDisclaimerScreenDisplayed(), Is.True, "Disclaimer page should be displayed after clicking cancel on login");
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
            Assert.That(DevicePage.IsDevicesPageDisplayed(), Is.True, "Devices page should be displayed");

            // Verify Shadow Meter details
            Assert.That(DevicePage.IsShadowMeterDisplayed(), Is.True, "Shadow Meter should be displayed in the devices list");
            Assert.That(DevicePage.IsShadowMeterDisconnected(), Is.True, "Shadow Meter status should be Disconnected");
            DevicePage.SelectTerminalForShadowMeter("Shadow Meter", TestConstants.BluetoothTerminalName);
            DevicePage.ConnectShadowMeter();

            //TODO: Use hard assertion instead of soft
            Assert.That(DevicePage.IsShadowMeterConnected(), Is.True, "Shadow Meter connection Status should be Connected");
            // Alternative approach using the findDeviceRowByDetails method
            Assert.That(DevicePage.FindDeviceRowByDetails("Shadow Meter", "Connected", TestConstants.BluetoothTerminalName), Is.True,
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
            // TODO: Ideally Shadow meter should be connected by default, but it is not so making sure it is connected before running test
            bool shadowMeterConnected = devicesPage.EnsureShadowMeterIsConnected(TestConstants.BluetoothTerminalName);
            Assert.That(shadowMeterConnected, Is.True, "Shadow Meter should be connected before starting meter");
            // Navigate back to home page
            devicesPage.ClickBackButton();

            // Step 1: Start meter to navigate to My Trips page
            Logger.LogInformation("Step 1: Starting meter to navigate to My Trips page");
            homePage.ClickStartMeterButton();
            Assert.That(MyTripsPage.IsMyTripsPageDisplayed(), Is.True, "My trips page should be displayed after starting meter");

            // Step 3: Verify buttons on the My Trips page
            Logger.LogInformation("Step 3: Verifying MyTripsBottomPanel buttons on My Trips page");
            Assert.That(MyTripsPage.VerifyMyTripsBottomPanelButtons(), Is.True, "MyTripsBottomPanel buttons should be displayed on My Trips page");

            // Step 4: Verify specific values on the My Trips page
            Logger.LogInformation("Step 4: Verifying specific values on My Trips page");

            // Get and verify trip number
            string tripNumber = MyTripsPage.GetTripNumber();
            Assert.That(string.IsNullOrEmpty(tripNumber), Is.False, "Trip number should not be empty");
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
            Assert.That(homePage.IsHomePageDisplayed(), Is.True, "Home page should be displayed after clicking Home button");

            homePage.ClickMyTripsButton();

            // wait for 5 seconds for the trip t be continued
            Logger.LogInformation("Waiting for 5 seconds to allow trip to continue");
            System.Threading.Thread.Sleep(5000);

            // TODO: Cannot check End trip button is disabled

            // Click Pause trip button
            MyTripsPage.ClickPauseTripButton();
            // TODO: Cannot check  when trip is paused TIME OFF text is displayed and Pause trip button becomes Continue trip button , End Trip button is enabled

            // Click End Trip button
            MyTripsPage.ClickEndTripButton();
            // Add verification for End trip button functionality if needed

            Logger.LogInformation("My Trips page details verified successfully");
        }
    }
}
