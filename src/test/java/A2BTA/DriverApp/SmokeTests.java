package A2BTA.DriverApp;

import java.net.MalformedURLException;
import java.net.URISyntaxException;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.testng.Assert;
import org.testng.annotations.Test;

import A2BTA.DriverApp.pages.HomePage;
import A2BTA.DriverApp.pages.MyTripsPage;

/**
 * Test class for trip-related functionality
 */
public class SmokeTests extends BaseTest {
    private static final Logger LOGGER = Logger.getLogger(SmokeTests.class.getName());

    @Test(description = "Verify login functionality with valid credentials")
    public void loginWithValidCredentials()  {

        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
        
        // Login with default credentials from config.properties
        // Using method chaining and fluent interface
        HomePage homePage = loginPage.loginWithDefaultCredentials();

        // Verify home page is displayed
        Assert.assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");
    }

    @Test(description = "Verify login functionality with Invalid credentials")
    public void loginWithInvalidCredentials()  {

        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
        
        // Login with invalid credentials
        // The login method returns HomePage, but in this case it should fail
        loginPage.login("123", "456");

        // Verify home page is not displayed
        Assert.assertFalse(homePage.isHomePageDisplayed(), "Home page should not be displayed after Invalid login");
    }

    @Test(description = "Verify cancel on login screen navigate back to disclaimer or T&C page")
    public void clickCancelOnLoginScreen() {

        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
        
        // Click cancel button on login page
        // Using method chaining and fluent interface
        disclaimerPage = loginPage.clickCancelButton();

        // Verify disclaimer page is displayed
        Assert.assertTrue(disclaimerPage.isDisclaimerPageDisplayed(), "Disclaimer page should be displayed after clicking cancel");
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
//        Assert.assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");
//
//        // Step 2: Start meter
//        LOGGER.log(Level.INFO, "Step 2: Starting meter");
//        homePage.clickStartMeterButton();
//        Assert.assertTrue(myTripsPage.isMyTripsPageDisplayed(), "My trips page should be displayed after starting meter");
//
//        // Step 3: Pause trip
//        LOGGER.log(Level.INFO, "Step 3: Pausing trip");
//        myTripsPage.clickPauseTripButton();
//
//        // Step 4: End trip
//        LOGGER.log(Level.INFO, "Step 4: Ending trip");
//         myTripsPage.clickEndTripButton();
//        Assert.assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after ending trip");
//
//        // Step 5: Logoff
//        LOGGER.log(Level.INFO, "Step 5: Logging off");
//        homePage.clickLogoffButton();
//        homePage.clickConfirmLogoffButton();
//        Assert.assertTrue(loginPage.isLoginPageDisplayed(), "Login page should be displayed after logoff");
//
//    }
}
