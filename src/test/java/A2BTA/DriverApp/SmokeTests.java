package A2BTA.DriverApp;

import java.net.MalformedURLException;
import java.net.URISyntaxException;
import java.util.logging.Level;
import java.util.logging.Logger;

import A2BTA.DriverApp.pages.TermsConditionPage;
import A2BTA.DriverApp.utils.AppiumUtils;
import A2BTA.DriverApp.utils.ConfigManager;
import org.testng.Assert;
import org.testng.annotations.Test;

import A2BTA.DriverApp.pages.HomePage;
import A2BTA.DriverApp.pages.MyTripsPage;

import static org.testng.Assert.assertFalse;
import static org.testng.Assert.assertTrue;

/**
 * Test class for trip-related functionality
 */
public class SmokeTests extends BaseTest {
    private static final Logger LOGGER = Logger.getLogger(SmokeTests.class.getName());
    private static final ConfigManager coonfig = ConfigManager.getInstance();

    @Test(description = "verify the app is running in the foreground, not in the background")
    public void verifyAppIsNotInBackground() {

        AppiumUtils.checkAppIsNotInBackground(config.getProperty("app.package"));

    }

    @Test(description = "Cancel on disclaimer screen navigate back to setup screen")
    public void clickCancelOnDisclaimer() {

        disclaimerPage.clickCancelButton();

        assertTrue(setupPage.isSetupPageDisplayed(), "Setup page should be displayed");
    }

    @Test(description = "Accept on disclaimer screen navigate to T&A screen")
    public void clickAcceptOnDisclaimer() {

        disclaimerPage.clickAcceptButton();
//TODO: Fix as per flow
//        assertTrue(termsConditionPage.isTermsAndConditionPageDisplayed(),"Terms and Condition page should be displayed");

        assertTrue(loginPage.isLoginPageDisplayed(), "Login page should be displayed");
    }

    @Test(description = "Verify login functionality with valid credentials")
    public void loginWithValidCredentials() {

        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        termsConditionPage.clickAcceptButton();

        // Login with default credentials from config.properties
        HomePage homePage = loginPage.loginWithDefaultCredentials();

        // Verify home page is displayed
        assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");
    }

    @Test(description = "Verify login functionality with Invalid credentials")
    public void loginWithInvalidCredentials() {

        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        termsConditionPage.clickAcceptButton();

        // Login with invalid credentials
        loginPage.login("123", "456");

        // Verify home page is not displayed
        assertTrue(loginPage.isLoginFailedDisplayed(), "Login Failed screen should be displayed");
    }

    @Test(description = "Verify cancel on login screen navigate back to disclaimer or T&C page")
    public void clickCancelOnLoginScreen() {

        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
//TODO: Fix as per flow
        // Accept T&A
//        termsConditionPage.clickAcceptButton();

        // Click cancel button on login page
        loginPage.clickCancelButton();
//TODO: Fix as per flow
        // Verify disclaimer page is displayed
//        assertTrue(termsConditionPage.isTermsAndConditionPageDisplayed(), "Terms and condition page should be displayed after clicking cancel on login");

        // Verify disclaimer page is displayed
        assertTrue(disclaimerPage.isDisclaimerPageDisplayed(), "Disclaimer page should be displayed after clicking cancel on login");
    }

    /**
     * Test a complete trip flow: login, start meter, pause trip, end trip, and logoff
     */
//    @Test(description = "Verify complete trip flow with valid login")
//    public void validTripFlow() throws InterruptedException, MalformedURLException, URISyntaxException {
//
//        // Step 1: Accept disclaimer and login
//        LOGGER.log(Level.INFO, "Step 1: Login to application");
//        disclaimerPage.clickAcceptButton();
//        HomePage homePage = loginPage.loginWithDefaultCredentials();
//        assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");
//
//        // Step 2: Start meter
//        LOGGER.log(Level.INFO, "Step 2: Starting meter");
//        homePage.clickStartMeterButton();
//        assertTrue(myTripsPage.isMyTripsPageDisplayed(), "My trips page should be displayed after starting meter");
//
//        // Step 3: Pause trip
//        LOGGER.log(Level.INFO, "Step 3: Pausing trip");
//        myTripsPage.clickPauseTripButton();
//
//        // Step 4: End trip
//        LOGGER.log(Level.INFO, "Step 4: Ending trip");
//         myTripsPage.clickEndTripButton();
//        assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after ending trip");
//
//        // Step 5: Logoff
//        LOGGER.log(Level.INFO, "Step 5: Logging off");
//        homePage.clickLogoffButton();
//        homePage.clickConfirmLogoffButton();
//        assertTrue(loginPage.isLoginPageDisplayed(), "Login page should be displayed after logoff");
//
//    }
}
