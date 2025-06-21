package A2BTA.DriverApp.utils;

import java.io.File;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.testng.ITestContext;
import org.testng.ITestListener;
import org.testng.ITestResult;

import A2BTA.DriverApp.BaseTest;

/**
 * TestNG listener to capture screenshots on test failure
 */
public class TestListener implements ITestListener {
    private static final Logger LOGGER = Logger.getLogger(TestListener.class.getName());

    @Override
    public void onTestStart(ITestResult result) {
        LOGGER.log(Level.INFO, "Starting test: {0}", result.getName());
    }

    @Override
    public void onTestSuccess(ITestResult result) {
        LOGGER.log(Level.INFO, "Test passed: {0}", result.getName());
    }

    @Override
    public void onTestFailure(ITestResult result) {
        LOGGER.log(Level.WARNING, "Test failed: {0}", result.getName());
        
        // Take screenshot on failure
        takeScreenshot(result);
        
        // Check if failure was due to connection issues
        Throwable throwable = result.getThrowable();
        if (throwable != null && throwable.getMessage() != null && 
            (throwable.getMessage().contains("socket hang up") || 
             throwable.getMessage().contains("connection refused"))) {
            
            LOGGER.log(Level.SEVERE, "Connection issue detected, attempting recovery");
            try {
                // Restart Appium server and driver
                AppiumServerManager.stopServer();
                DriverManager.quitDriver();
                
                // Wait a moment before restarting
                Thread.sleep(5000);
                
                // Start server again
                BaseTest test = (BaseTest) result.getInstance();
                test.globalAppSetup();
            } catch (Exception e) {
                LOGGER.log(Level.SEVERE, "Recovery failed", e);
            }
        }
    }

    @Override
    public void onTestSkipped(ITestResult result) {
        LOGGER.log(Level.INFO, "Test skipped: {0}", result.getName());
    }

    @Override
    public void onTestFailedButWithinSuccessPercentage(ITestResult result) {
        LOGGER.log(Level.INFO, "Test failed but within success percentage: {0}", result.getName());
    }

    @Override
    public void onStart(ITestContext context) {
        LOGGER.log(Level.INFO, "Starting test suite: {0}", context.getName());
        
        // Create screenshots directory if it doesn't exist
        File screenshotsDir = new File("test-output/screenshots");
        if (!screenshotsDir.exists()) {
            boolean created = screenshotsDir.mkdirs();
            if (created) {
                LOGGER.log(Level.INFO, "Created screenshots directory: {0}", screenshotsDir.getAbsolutePath());
            } else {
                LOGGER.log(Level.WARNING, "Failed to create screenshots directory: {0}", screenshotsDir.getAbsolutePath());
            }
        }
    }

    @Override
    public void onFinish(ITestContext context) {
        LOGGER.log(Level.INFO, "Finished test suite: {0}", context.getName());
    }
    
    /**
     * Take screenshot on test failure
     * 
     * @param result The test result
     */
    private void takeScreenshot(ITestResult result) {
        try {
            // Get the test instance (should be a BaseTest)
            Object testInstance = result.getInstance();
            
            if (testInstance instanceof BaseTest) {
                BaseTest baseTest = (BaseTest) testInstance;
                
                // Get the AppiumUtils instance from the BaseTest
                AppiumUtils appiumUtils = new AppiumUtils(DriverManager.getDriver());
                
                // Take screenshot
                String testName = result.getMethod().getMethodName();
                String screenshotPath = appiumUtils.takeScreenshot(testName);
                
                LOGGER.log(Level.INFO, "Screenshot taken for failed test: {0}, saved at: {1}", 
                        new Object[]{testName, screenshotPath});
                
                // Add screenshot path to test result
                result.setAttribute("screenshotPath", screenshotPath);
            } else {
                LOGGER.log(Level.WARNING, "Test instance is not a BaseTest, cannot take screenshot");
            }
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to take screenshot on test failure", e);
        }
    }
}
