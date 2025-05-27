package A2BTA.DriverApp;

import java.net.MalformedURLException;
import java.net.URISyntaxException;
import java.util.logging.Level;
import java.util.logging.Logger;

import A2BTA.DriverApp.pages.DisclaimerPage;
import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Test class for trip-related functionality
 */
public class SmokeTests extends BaseTest {
    private static final Logger LOGGER = Logger.getLogger(SmokeTests.class.getName());

    @Test(description = "Verify login functionality with valid credentials")
    public void loginWithValidCredentials() {
        LOGGER.log(Level.INFO, "Starting valid login test");
        disclaimerPage.clickAcceptButton();
        // Login with default credentials from config.properties
        loginPage.loginWithDefaultCredentials();

        // Verify home page is displayed
        Assert.assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");
        LOGGER.log(Level.INFO, "Valid login test completed successfully");
    }

    @Test(description = "Verify login functionality with Invalid credentials")
    public void loginWithInvalidCredentials() {
        LOGGER.log(Level.INFO, "Starting Invalid login test");
        disclaimerPage.clickAcceptButton();
        // Login with invalid credentials
        loginPage.login("123", "456");

        // Verify home page is not displayed
        Assert.assertFalse(homePage.isHomePageDisplayed(), "Home page should not be displayed after Invalid login");

//        TODO : Find Login failed msg on screen to validate that , ATM unable to locate that text
//        Assert.assertTrue(disclaimerPage.isDisclaimerPageDisplayed());
//        disclaimerPage.clickAcknowledgeButton();
        LOGGER.log(Level.INFO, "Invalid login test completed successfully");
    }

    /**
     * Test a complete trip flow: login, start meter, pause trip, end trip, and logoff
     */
    @Test(description = "Verify complete trip flow with valid login")
    public void validTripFlow() throws InterruptedException, MalformedURLException, URISyntaxException {
        LOGGER.log(Level.INFO, "Starting valid trip flow test");
        disclaimerPage.clickAcceptButton();

        // Login with default credentials from config.properties
        LOGGER.log(Level.INFO, "Logging in with default credentials from config.properties");
        loginPage.loginWithDefaultCredentials();

        // Verify home page is displayed
        Assert.assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");

        // Start meter
        homePage.clickStartMeterButton();
//        homePage.clickConfirmStartMeterButton(finger);

        // Verify my trips page is displayed
        Assert.assertTrue(myTripsPage.isMyTripsPageDisplayed(), "My trips page should be displayed after starting meter");

        // Pause trip
        myTripsPage.clickPauseTripButton(finger);

        // End trip
        myTripsPage.clickEndTripButton(finger);

        // Verify home page is displayed again
        Assert.assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after ending trip");

        // Logoff
        homePage.clickLogoffButton();
        homePage.clickConfirmLogoffButton();

        // Verify login page is displayed
        Assert.assertTrue(loginPage.isLoginPageDisplayed(), "Login page should be displayed after logoff");

        LOGGER.log(Level.INFO, "Valid trip flow test completed successfully");
    }

}
