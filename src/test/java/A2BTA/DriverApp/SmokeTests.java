package A2BTA.DriverApp;

import A2BTA.DriverApp.pages.DevicesPage;
import A2BTA.DriverApp.pages.HomePage;
import A2BTA.DriverApp.utils.AppiumUtils;
import A2BTA.DriverApp.utils.TestConstants;

import static A2BTA.DriverApp.utils.TestConstants.APP_PACKAGE;
import static A2BTA.DriverApp.utils.TestConstants.BLUETOOTH_TERMINAL_NAME;
import org.testng.annotations.Test;
import org.testng.asserts.SoftAssert;

import java.util.logging.Level;
import java.util.logging.Logger;

import static org.testng.Assert.assertTrue;

/**
 * Test class for trip-related functionality
 */
public class SmokeTests extends BaseTest {
    private static final Logger LOGGER = Logger.getLogger(SmokeTests.class.getName());


    @Test(description = "verify the app is running in the foreground, not in the background")
    public void verifyAppIsNotInBackground() {
        AppiumUtils.checkAppIsNotInBackground(APP_PACKAGE);
    }

    @Test(description = "Cancel on disclaimer screen navigate back to setup screen")
    public void clickCancelOnDisclaimer() {
        disclaimerAndConditionScreen.clickDisclaimerAcceptButton();
        assertTrue(setupPage.isSetupPageDisplayedForURI(), "Setup page should be displayed");
    }

    @Test(description = "Accept on disclaimer screen navigate to T&A screen")
    public void clickAcceptOnDisclaimer() {
        disclaimerAndConditionScreen.clickDisclaimerAcceptButton();
//TODO: Fix as per flow
//        assertTrue(disclaimerAndConditionScreen.isTermsAndConditionPageDisplayed(),"Terms and Condition page should be displayed");
        assertTrue(loginPage.isLoginPageDisplayed(), "Login page should be displayed");
    }

    @Test(description = "Verify login functionality with valid credentials")
    public void loginWithValidCredentials() {
        // Accept disclaimer
        disclaimerAndConditionScreen.clickDisclaimerAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        disclaimerAndConditionScreen.clickTnCAcceptButton();

        // Login with default credentials from config.properties
        HomePage homePage = loginPage.loginWithDefaultCredentials();

        // Verify home page is displayed
        assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");
    }

    @Test(description = "Verify login functionality with Invalid credentials")
    public void loginWithInvalidCredentials() {
        // Accept disclaimer
        disclaimerAndConditionScreen.clickDisclaimerAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        disclaimerAndConditionScreen.clickTnCAcceptButton();

        // Login with invalid credentials
        loginPage.login("123", "456");

        // Verify home page is not displayed
        assertTrue(loginPage.isLoginFailedDisplayed(), "Login Failed screen should be displayed");
    }

    @Test(description = "Verify cancel on login screen navigate back to disclaimer or T&C page")
    public void clickCancelOnLoginScreen() {
        // Accept disclaimer
        disclaimerAndConditionScreen.clickDisclaimerAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        disclaimerAndConditionScreen.clickTnCAcceptButton();

        // Click cancel button on login page
        loginPage.clickCancelButton();
//TODO: Fix as per flow
        // Verify Terms and condition page is displayed
//        assertTrue(disclaimerAndConditionScreen.isTermsAndConditionPageDisplayed(), "Terms and condition page should be displayed after clicking cancel on login");

        // Verify disclaimer page is displayed
        assertTrue(disclaimerAndConditionScreen.isDisclaimerScreenDisplayed(), "Disclaimer page should be displayed after clicking cancel on login");
    }

    @Test(description = "Verify Shadow Meter is displayed and connected")
    public void verifyShadowMeterDetails() {

        SoftAssert softAssert = new SoftAssert();
        LOGGER.log(Level.INFO, "Starting test to verify Shadow Meter details");

        // Accept disclaimer
        disclaimerAndConditionScreen.clickDisclaimerAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        disclaimerAndConditionScreen.clickTnCAcceptButton();
        // Login with default credentials from config.properties
        HomePage homePage = loginPage.loginWithDefaultCredentials();

        // Navigate to Devices page
        homePage.navigateToDevices();

        // Verify Devices page is displayed
        assertTrue(devicePage.isDevicesPageDisplayed(), "Devices page should be displayed");

        // Verify Shadow Meter details
        assertTrue(devicePage.isShadowMeterDisplayed(), "Shadow Meter should be displayed in the devices list");
        assertTrue(devicePage.isShadowMeterDisconnected(), "Shadow Meter status should be Disconnected");
        devicePage.selectTerminalForShadowMeter("Shadow Meter", BLUETOOTH_TERMINAL_NAME);
        devicePage.clickConnectForShadowMeter();

//TODO: Use hard assertion instead of soft
        softAssert.assertTrue(devicePage.isShadowMeterConnected(), "Shadow Meter connection Status should be Connected");
        // Alternative approach using the findDeviceRowByDetails method
        assertTrue(devicePage.findDeviceRowByDetails("Shadow Meter", "Connected", BLUETOOTH_TERMINAL_NAME),
                "Should find Shadow Meter row with Connected status and correct Bluetooth address");

        LOGGER.log(Level.INFO, "Shadow Meter details verified successfully");
    }

    @Test(description = "Verify all the modules are loaded")
    public void verifyAllTheModulesAreLoaded() {
        // Accept disclaimer
        disclaimerAndConditionScreen.clickDisclaimerAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        disclaimerAndConditionScreen.clickTnCAcceptButton();
        // Login with default credentials from config.properties
        HomePage homePage = loginPage.loginWithDefaultCredentials();

        // Navigate to Devices page
        homePage.clickSettingButton();

        modulesPage.clickModulesButton();

        // Verify Devices page is displayed
        assertTrue(modulesPage.isModulesPageDisplayed(), "Modules page should be displayed");

        modulesPage.areAllModulesProperlyLoaded();

        LOGGER.log(Level.INFO, "All modules are loaded successfully");
    }

    /**
     * Test to verify all details on the My Trips page
     */
    @Test(description = "Verify all details on the My Trips page")
    public void verifyMyTripsPageDetails() {
        LOGGER.log(Level.INFO, "Starting test to verify My Trips page details");
        // Use SoftAssert to continue testing even if some assertions fail
        SoftAssert softAssert = new SoftAssert();

        // Accept disclaimer
        disclaimerAndConditionScreen.clickDisclaimerAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        disclaimerAndConditionScreen.clickTnCAcceptButton();
        // Login with default credentials from config.properties
        HomePage homePage = loginPage.loginWithDefaultCredentials();

        // Ensure Shadow Meter is connected before starting meter
        LOGGER.log(Level.INFO, "Ensuring Shadow Meter is connected before starting meter");
        DevicesPage devicesPage = homePage.navigateToDevices();
        boolean shadowMeterConnected = devicesPage.ensureShadowMeterIsConnected(BLUETOOTH_TERMINAL_NAME);
        assertTrue(shadowMeterConnected, "Shadow Meter should be connected before starting meter");
        // Navigate back to home page
        devicesPage.clickBackButton();

        // Step 1: Start meter to navigate to My Trips page
        LOGGER.log(Level.INFO, "Step 1: Starting meter to navigate to My Trips page");
        homePage.clickStartMeterButton();
        assertTrue(myTripsPage.isMyTripsPageDisplayed(), "My trips page should be displayed after starting meter");

        // Step 2: Verify all elements are displayed on the My Trips page
        LOGGER.log(Level.INFO, "Step 2: Verifying my trips section elements on My Trips page");
        assertTrue(myTripsPage.verifyMyTripsSectionElements(), "My trips section elements should be displayed on My Trips page");

        // Step 2: Verify buttons on the My Trips page
        LOGGER.log(Level.INFO, "Step 3: Verifying MyTripsBottomPanel buttons on My Trips page");
        assertTrue(myTripsPage.verifyMyTripsBottomPanelButtons(), "MyTripsBottomPanel buttons should be displayed on My Trips page");

        // Step 3: Verify specific values on the My Trips page
        LOGGER.log(Level.INFO, "Step 4: Verifying specific values on My Trips page");

        // Get and verify trip number
        String tripNumber = myTripsPage.getTripNumber();
        softAssert.assertFalse(tripNumber.isEmpty(), "Trip number should not be empty");
        LOGGER.log(Level.INFO, "Trip number: " + tripNumber);
//
//        // Get and verify fare amount
//        String fareAmount = myTripsPage.getFareAmount();
//        softAssert.assertEquals(fareAmount, "5.12", "Fare amount should be 5.12");
//        LOGGER.log(Level.INFO, "Fare amount: " + fareAmount);
//
//        // Get and verify fees amount
//        String feesAmount = myTripsPage.getFeesAmount();
//        softAssert.assertEquals(feesAmount, "3.60", "Fees amount should be 3.60");
//        LOGGER.log(Level.INFO, "Fees amount: " + feesAmount);
//
//        // Get and verify extras amount
//        String extrasAmount = myTripsPage.getExtrasAmount();
//        softAssert.assertEquals(extrasAmount, "1.32", "Extras amount should be 1.32");
//        LOGGER.log(Level.INFO, "Extras amount: " + extrasAmount);

        // Click VIEW button for fees
//        myTripsPage.clickViewButton();
//        // Add verification for VIEW button functionality if needed
//
//        // Click EDIT button for extras
//        myTripsPage.clickEditButton();
//        // Add verification for EDIT button functionality if needed

        // Click Trip Issues button
        myTripsPage.clickTripIssuesButton();
        // Add verification for Trip Issues button functionality if needed

        // Click Payments button
        myTripsPage.clickPaymentsButton();
        // Add verification for Payments button functionality if needed

        // Click Home button
        myTripsPage.clickHomeButton();
        // Verify navigation to Home page
        assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after clicking Home button");

        homePage.clickMyTripsButton();

        // Click Pause trip button
        myTripsPage.clickPauseTripButton();
        // Add verification for Payments button functionality if needed


        // Click End Trip  button
        myTripsPage.clickEndTripButton();
        // Add verification for Payments button functionality if needed

        fareBreakdownPage.isFareBreakdownPageDisplayed();
        fareBreakdownPage.clickEndTripButton();

        tripPage.clickHomeButton();

        // Assert all soft assertions
        softAssert.assertAll();

        LOGGER.log(Level.INFO, "My Trips page details verified successfully");
    }
}
