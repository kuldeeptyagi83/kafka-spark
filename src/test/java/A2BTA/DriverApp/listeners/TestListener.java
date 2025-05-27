package A2BTA.DriverApp.listeners;

import java.io.File;
import java.io.IOException;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.apache.commons.io.FileUtils;
import org.openqa.selenium.OutputType;
import org.openqa.selenium.TakesScreenshot;
import org.testng.ITestContext;
import org.testng.ITestListener;
import org.testng.ITestResult;

import A2BTA.DriverApp.BaseTest;

/**
 * TestNG listener to enhance test reporting and capture screenshots on failures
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
        LOGGER.log(Level.SEVERE, "Test failed: {0}", result.getName());
        captureScreenshot(result);
    }
    
    @Override
    public void onTestSkipped(ITestResult result) {
        LOGGER.log(Level.WARNING, "Test skipped: {0}", result.getName());
    }
    
    @Override
    public void onTestFailedButWithinSuccessPercentage(ITestResult result) {
        LOGGER.log(Level.WARNING, "Test failed but within success percentage: {0}", result.getName());
    }
    
    @Override
    public void onTestFailedWithTimeout(ITestResult result) {
        LOGGER.log(Level.SEVERE, "Test failed with timeout: {0}", result.getName());
        onTestFailure(result);
    }
    
    @Override
    public void onStart(ITestContext context) {
        LOGGER.log(Level.INFO, "Test suite started: {0}", context.getName());
    }
    
    @Override
    public void onFinish(ITestContext context) {
        LOGGER.log(Level.INFO, "Test suite finished: {0}", context.getName());
        LOGGER.log(Level.INFO, "Passed tests: {0}", context.getPassedTests().size());
        LOGGER.log(Level.INFO, "Failed tests: {0}", context.getFailedTests().size());
        LOGGER.log(Level.INFO, "Skipped tests: {0}", context.getSkippedTests().size());
    }
    
    /**
     * Capture screenshot when a test fails
     * @param result TestNG test result
     */
    private void captureScreenshot(ITestResult result) {
        Object testClass = result.getInstance();
        if (testClass instanceof BaseTest) {
            try {
                TakesScreenshot driver = ((BaseTest) testClass).getDriver();
                if (driver != null) {
                    File screenshot = driver.getScreenshotAs(OutputType.FILE);
                    String screenshotDir = "test-output/screenshots/";
                    new File(screenshotDir).mkdirs();
                    String screenshotPath = screenshotDir + result.getName() + "_" + System.currentTimeMillis() + ".png";
                    FileUtils.copyFile(screenshot, new File(screenshotPath));
                    LOGGER.log(Level.INFO, "Screenshot saved: {0}", screenshotPath);
                }
            } catch (IOException e) {
                LOGGER.log(Level.SEVERE, "Failed to capture screenshot", e);
            } catch (Exception e) {
                LOGGER.log(Level.SEVERE, "Error during screenshot capture", e);
            }
        }
    }
}
