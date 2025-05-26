package A2BTA.DriverApp.utils;

import java.io.File;
import java.io.IOException;
import java.time.Duration;
import java.util.HashMap;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.apache.commons.io.FileUtils;
import org.openqa.selenium.By;
import org.openqa.selenium.OutputType;
import org.openqa.selenium.TakesScreenshot;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;

import io.appium.java_client.android.AndroidDriver;

/**
 * Utility class for common Appium operations
 */
public class AppiumUtils {
    private static final Logger LOGGER = Logger.getLogger(AppiumUtils.class.getName());
    protected AndroidDriver driver;
    
    public AppiumUtils(AndroidDriver driver) {
        this.driver = driver;
    }
    
    /**
     * Wait for element to be visible
     * @param locator Element locator
     * @param timeoutInSeconds Wait timeout in seconds
     * @return WebElement when found
     */
    public WebElement waitForElementToBeVisible(By locator, long timeoutInSeconds) {
        LOGGER.log(Level.INFO, "Waiting for element to be visible: {0}", locator);
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(timeoutInSeconds));
        return wait.until(ExpectedConditions.visibilityOfElementLocated(locator));
    }
    
    /**
     * Wait for element to be clickable
     * @param locator Element locator
     * @param timeoutInSeconds Wait timeout in seconds
     * @return WebElement when clickable
     */
    public WebElement waitForElementToBeClickable(By locator, long timeoutInSeconds) {
        LOGGER.log(Level.INFO, "Waiting for element to be clickable: {0}", locator);
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(timeoutInSeconds));
        return wait.until(ExpectedConditions.elementToBeClickable(locator));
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
}
