package A2BTA.DriverApp.utils;

import java.io.File;
import java.io.IOException;
import java.time.Duration;
import java.util.HashMap;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.apache.commons.io.FileUtils;
import org.openqa.selenium.By;
import org.openqa.selenium.NoSuchElementException;
import org.openqa.selenium.OutputType;
import org.openqa.selenium.StaleElementReferenceException;
import org.openqa.selenium.TakesScreenshot;
import org.openqa.selenium.TimeoutException;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.FluentWait;
import org.openqa.selenium.support.ui.Wait;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;

import io.appium.java_client.android.AndroidDriver;

/**
 * Utility class for common Appium operations
 */
public class AppiumUtils {
    private static final Logger LOGGER = Logger.getLogger(AppiumUtils.class.getName());
    protected AndroidDriver driver;
    protected Wait<AndroidDriver> wait;
    
    // Default timeout values
    private static final int DEFAULT_TIMEOUT_SECONDS = 30;
    private static final int DEFAULT_POLLING_INTERVAL_MS = 500;
    
    public AppiumUtils(AndroidDriver driver) {
        this.driver = driver;
        initializeWait(DEFAULT_TIMEOUT_SECONDS);
    }


    
    /**
     * Initialize the wait with default timeout
     * @param timeoutInSeconds Timeout in seconds
     */
    private void initializeWait(int timeoutInSeconds) {
        this.wait = new FluentWait<>(driver)
                .withTimeout(Duration.ofSeconds(timeoutInSeconds))
                .pollingEvery(Duration.ofMillis(DEFAULT_POLLING_INTERVAL_MS))
                .ignoring(NoSuchElementException.class)
                .ignoring(StaleElementReferenceException.class);
        LOGGER.log(Level.INFO, "Wait initialized with timeout: {0} seconds", timeoutInSeconds);
    }
    
    /**
     * Wait for element to be visible
     * @param locator Element locator
     * @return WebElement when found
     */
    public WebElement waitForElementToBeVisible(By locator) {
        LOGGER.log(Level.INFO, "Waiting for element to be visible: {0}", locator);
        try {
            return wait.until(ExpectedConditions.visibilityOfElementLocated(locator));
        } catch (TimeoutException e) {
            LOGGER.log(Level.SEVERE, "Element not visible within timeout: {0}", locator);
            throw e;
        }
    }
    
    /**
     * Wait for element to be clickable
     * @param locator Element locator
     * @return WebElement when clickable
     */
    public WebElement waitForElementToBeClickable(By locator) {
        LOGGER.log(Level.INFO, "Waiting for element to be clickable: {0}", locator);
        try {
            return wait.until(ExpectedConditions.elementToBeClickable(locator));
        } catch (TimeoutException e) {
            LOGGER.log(Level.SEVERE, "Element not clickable within timeout: {0}", locator);
            throw e;
        }
    }
    
    /**
     * Wait for element to have specific text
     * @param locator Element locator
     * @param text Text to wait for
     * @return WebElement when condition is met
     */
    public WebElement waitForElementToHaveText(By locator, String text) {
        LOGGER.log(Level.INFO, "Waiting for element to have text '{0}': {1}", new Object[]{text, locator});
        try {
            wait.until(ExpectedConditions.textToBePresentInElementLocated(locator, text));
            return driver.findElement(locator);
        } catch (TimeoutException e) {
            LOGGER.log(Level.SEVERE, "Element text condition not met within timeout: {0}", locator);
            throw e;
        }
    }
    
    /**
     * Wait for element to be present in DOM
     * @param locator Element locator
     * @return WebElement when found
     */
    public WebElement waitForElementPresence(By locator) {
        LOGGER.log(Level.INFO, "Waiting for element presence: {0}", locator);
        try {
            return wait.until(ExpectedConditions.presenceOfElementLocated(locator));
        } catch (TimeoutException e) {
            LOGGER.log(Level.SEVERE, "Element not present within timeout: {0}", locator);
            throw e;
        }
    }
    
    /**
     * Check if element exists
     * @param locator Element locator
     * @return true if element exists, false otherwise
     */
    public boolean isElementPresent(By locator) {
        try {
            driver.findElement(locator);
            return true;
        } catch (Exception e) {
            return false;
        }
    }
    
    /**
     * Take screenshot and save to specified path
     * @param screenshotName Name of the screenshot file
     * @return Path to the saved screenshot
     */
    public String takeScreenshot(String screenshotName) {
        try {
            File srcFile = ((TakesScreenshot) driver).getScreenshotAs(OutputType.FILE);
            String destinationPath = "test-output/screenshots/" + screenshotName + "_" + System.currentTimeMillis() + ".png";
            File destFile = new File(destinationPath);
            FileUtils.copyFile(srcFile, destFile);
            LOGGER.log(Level.INFO, "Screenshot saved: {0}", destinationPath);
            return destinationPath;
        } catch (IOException e) {
            LOGGER.log(Level.SEVERE, "Failed to take screenshot", e);
            return null;
        }
    }
    
    /**
     * Load JSON test data from file
     * @param filePath Path to JSON file
     * @return HashMap containing the parsed JSON data
     */
    public HashMap<String, String> getJsonData(String filePath) {
        try {
            String jsonContent = FileUtils.readFileToString(new File(filePath), "UTF-8");
            ObjectMapper mapper = new ObjectMapper();
            return mapper.readValue(jsonContent, new TypeReference<HashMap<String, String>>() {});
        } catch (IOException e) {
            LOGGER.log(Level.SEVERE, "Failed to parse JSON data from file: " + filePath, e);
            return new HashMap<>();
        }
    }
    
    /**
     * Click on element if it exists
     * @param locator Element locator
     * @return true if element was clicked, false otherwise
     */
    public boolean clickElementIfPresent(By locator) {
        if (isElementPresent(locator)) {
            try {
                WebElement element = driver.findElement(locator);
                element.click();
                LOGGER.log(Level.INFO, "Clicked element: {0}", locator);
                return true;
            } catch (Exception e) {
                LOGGER.log(Level.WARNING, "Failed to click element: " + locator, e);
                return false;
            }
        } else {
            LOGGER.log(Level.INFO, "Element not found: {0}", locator);
            return false;
        }
    }
    
    /**
     * Get text from element
     * @param locator Element locator
     * @return Text from element or empty string if element not found
     */
    public String getElementText(By locator) {
        try {
            WebElement element = waitForElementToBeVisible(locator);
            String text = element.getText();
            LOGGER.log(Level.INFO, "Got text from element {0}: {1}", new Object[]{locator, text});
            return text;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to get text from element: " + locator, e);
            return "";
        }
    }
    
    /**
     * Check if element is displayed
     * @param locator Element locator
     * @return true if element is displayed, false otherwise
     */
    public boolean isElementDisplayed(By locator) {
        try {
            return driver.findElement(locator).isDisplayed();
        } catch (Exception e) {
            return false;
        }
    }
}
