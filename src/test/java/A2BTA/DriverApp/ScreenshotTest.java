package A2BTA.DriverApp;

import java.util.logging.Level;
import java.util.logging.Logger;

import org.testng.annotations.Test;
import static org.testng.Assert.assertTrue;

/**
 * Test class to demonstrate screenshot functionality
 */
public class ScreenshotTest extends BaseTest {
    private static final Logger LOGGER = Logger.getLogger(ScreenshotTest.class.getName());

    /**
     * Test to demonstrate automatic screenshots on failure
     */
    @Test(description = "Demonstrate automatic screenshots on failure")
    public void demonstrateAutomaticScreenshotOnFailure() {
        LOGGER.log(Level.INFO, "Starting test to demonstrate automatic screenshots on failure");
        
        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
        
        // Login with default credentials
        loginPage.loginWithDefaultCredentials();
        
        // This assertion will fail, triggering an automatic screenshot
        assertTrue(false, "This assertion is intentionally failing to demonstrate automatic screenshots");
    }
    
    /**
     * Test to demonstrate manual screenshots
     */
    @Test(description = "Demonstrate manual screenshots")
    public void demonstrateManualScreenshot() {
        LOGGER.log(Level.INFO, "Starting test to demonstrate manual screenshots");
        
        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
        LOGGER.log(Level.INFO, "Disclaimer accepted");
        
        // Take a screenshot after accepting disclaimer
        String disclaimerScreenshotPath = takeScreenshot("after_disclaimer");
        LOGGER.log(Level.INFO, "Screenshot taken after accepting disclaimer: {0}", disclaimerScreenshotPath);
        
        // Login with default credentials
        loginPage.loginWithDefaultCredentials();
        LOGGER.log(Level.INFO, "Logged in with default credentials");
        
        // Take a screenshot after login
        String loginScreenshotPath = takeScreenshot("after_login");
        LOGGER.log(Level.INFO, "Screenshot taken after login: {0}", loginScreenshotPath);
        
        // Navigate to devices page
        homePage.navigateToDevices();
        LOGGER.log(Level.INFO, "Navigated to devices page");
        
        // Take a screenshot of devices page
        String devicesScreenshotPath = takeScreenshot("devices_page");
        LOGGER.log(Level.INFO, "Screenshot taken of devices page: {0}", devicesScreenshotPath);
        
        // Verify test completed successfully
        assertTrue(true, "Manual screenshot test completed successfully");
    }
}
