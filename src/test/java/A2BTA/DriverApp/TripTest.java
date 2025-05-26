package A2BTA.DriverApp;

import java.net.MalformedURLException;
import java.net.URISyntaxException;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.testng.Assert;
import org.testng.annotations.Test;

/**
 * Test class for trip-related functionality
 */
public class TripTest extends BaseTest {
    private static final Logger LOGGER = Logger.getLogger(TripTest.class.getName());
    
    /**
     * Test a complete trip flow: login, start meter, pause trip, end trip, and logoff
     */
    @Test(description = "Verify complete trip flow with valid login")
    public void validTripFlow() throws InterruptedException, MalformedURLException, URISyntaxException {
        LOGGER.log(Level.INFO, "Starting valid trip flow test");
        
        // Get test data from configuration
        String driverNumber = config.getProperty("default.driver.number", "11");
        String driverPin = config.getProperty("default.driver.pin", "11");
        
        // Login
        LOGGER.log(Level.INFO, "Logging in with driver number: {0}", driverNumber);
        loginPage.login(driverNumber, driverPin);
        
        // Verify home page is displayed
        Assert.assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");
        
        // Start meter
        homePage.clickStartMeterButton();
        homePage.clickConfirmStartMeterButton(finger);
        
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
    
    /**
     * Test login functionality only
     */
    @Test(description = "Verify login functionality with valid credentials")
    public void validLogin() {
        LOGGER.log(Level.INFO, "Starting valid login test");
        
        // Get test data from configuration
        String driverNumber = config.getProperty("default.driver.number", "11");
        String driverPin = config.getProperty("default.driver.pin", "11");
        
        // Login
        loginPage.enterDriverNumber(driverNumber);
        loginPage.enterDriverPIN(driverPin);
        loginPage.clickLoginButton();
        
        // Verify home page is displayed
        Assert.assertTrue(homePage.isHomePageDisplayed(), "Home page should be displayed after login");
        
        LOGGER.log(Level.INFO, "Valid login test completed successfully");
    }
}
