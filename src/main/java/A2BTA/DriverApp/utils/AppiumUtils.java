package A2BTA.DriverApp.utils;

import java.io.File;
import java.io.IOException;
import java.time.Duration;
import java.util.Map;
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

import io.appium.java_client.android.AndroidDriver;

/**
 * Utility class for common Appium operations
 */
public class AppiumUtils {
    private static final Logger LOGGER = Logger.getLogger(AppiumUtils.class.getName());
    protected AndroidDriver driver;
    protected Wait<AndroidDriver> wait;
    
    // Configuration manager
    private final ConfigManager config;
    
    public AppiumUtils(AndroidDriver driver) {
        this.driver = driver;
        this.config = ConfigManager.getInstance();
        initializeWait();
    }
    
    /**
     * Initialize the wait with timeout and polling interval from config
     */
    private void initializeWait() {
        // Read timeout and polling interval from config.properties
        int timeoutInSeconds = config.getIntProperty("test.explicit.wait", 30);
        int pollingIntervalMs = config.getIntProperty("test.polling.interval", 500);
        
        this.wait = new FluentWait<>(driver)
                .withTimeout(Duration.ofSeconds(timeoutInSeconds))
                .pollingEvery(Duration.ofMillis(pollingIntervalMs))
                .ignoring(NoSuchElementException.class)
                .ignoring(StaleElementReferenceException.class);
        LOGGER.log(Level.INFO, "Wait initialized with timeout: {0} seconds, polling interval: {1} ms", 
                new Object[]{timeoutInSeconds, pollingIntervalMs});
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
     *
     * @param locator Element locator
     */
    public void waitForElementToBeClickable(By locator) {
        LOGGER.log(Level.INFO, "Waiting for element to be clickable: {0}", locator);
        try {
            wait.until(ExpectedConditions.elementToBeClickable(locator));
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
        } catch (NoSuchElementException | StaleElementReferenceException e) {
            return false;
        }
    }

    /**
     * Check if element is displayed
     * @param element WebElement to check
     * @return true if element is displayed, false otherwise
     */
    protected boolean isElementDisplayed(WebElement element) {
        try {
            return element.isDisplayed();
        } catch (NoSuchElementException | StaleElementReferenceException e) {
            return false;
        }
    }


    /**
     * Wait for element to be visible
     * @param element WebElement to wait for
     * @return WebElement when visible
     */
    protected WebElement waitForElement(WebElement element) {
        try {
            if (element == null) {
                LOGGER.log(Level.SEVERE, "Element is null");
                throw new NoSuchElementException("Element is null");
            }
            return wait.until(ExpectedConditions.visibilityOf(element));
        } catch (NoSuchElementException | StaleElementReferenceException e) {
            LOGGER.log(Level.SEVERE, "Element not found", e);
            throw e;
        }
    }
    
    /**
     * Wait for element to have specific attribute value
     *
     * @param element   WebElement to wait for
     * @param attribute Attribute name
     * @param value     Expected attribute value
     */
    protected void waitForElementAttributeValue(WebElement element, String attribute, String value) {
        LOGGER.log(Level.INFO, "Waiting for element to have attribute {0} with value {1}", new Object[]{attribute, value});
        try {
            // First ensure element is visible
            waitForElement(element);
            // Then wait for the attribute to have the expected value
            wait.until(driver -> {
                String attributeValue = element.getAttribute(attribute);
                return attributeValue != null && attributeValue.contains(value);
            });
        } catch (TimeoutException e) {
            LOGGER.log(Level.SEVERE, "Element with attribute '{0}' and value '{1}' condition not met within timeout", new Object[]{attribute, value});
            throw e;
        }
    }

    /**
     * Wait for element to be clickable
     *
     * @param element WebElement to wait for
     */
    protected void waitForElementToBeClickable(WebElement element) {
        try {
            wait.until(ExpectedConditions.elementToBeClickable(element));
        } catch (NoSuchElementException | StaleElementReferenceException e) {
            LOGGER.log(Level.SEVERE, "Element not clickable", e);
            throw e;
        }
    }

    /**
     * Wait for element to be visible by locator
     * @param locator By locator
     * @return WebElement when visible
     */
    protected WebElement waitForElementByLocator(By locator) {
        try {
            return wait.until(ExpectedConditions.visibilityOfElementLocated(locator));
        } catch (NoSuchElementException | StaleElementReferenceException e) {
            LOGGER.log(Level.SEVERE, "Element not found by locator: {0}", locator);
            throw e;
        }
    }


    /**
     * Get element information for logging
     * @param element WebElement to get info for
     * @return String with element information
     */
    private String getElementInfo(WebElement element) {
        try {
            // Try to get useful attributes to identify the element
            String id = element.getAttribute("resource-id");
            String text = element.getText();
            String className = element.getAttribute("class");

            StringBuilder info = new StringBuilder();
            if (id != null && !id.isEmpty()) {
                info.append("id='").append(id).append("' ");
            }
            if (text != null && !text.isEmpty()) {
                info.append("text='").append(text).append("' ");
            }
            if (className != null && !className.isEmpty()) {
                info.append("class='").append(className).append("'");
            }

            return info.length() > 0 ? info.toString() : element.toString();
        } catch (Exception e) {
            // If we can't get attributes, return toString
            return element.toString();
        }
    }



    /**
     * Enter text in a field
     * @param element WebElement to enter text in
     * @param text Text to enter
     */
    protected void enterText(WebElement element, String text) {
        String elementInfo = getElementInfo(element);
        LOGGER.log(Level.INFO, "Entering text in {0}: {1}", new Object[]{elementInfo, text});

        try {
            WebElement visibleElement = waitForElement(element);

            // Log detailed operations at FINE level
            LOGGER.log(Level.FINE, "Clearing element: {0}", elementInfo);
            visibleElement.clear();

            LOGGER.log(Level.FINE, "Sending keys to element: {0}", elementInfo);
            visibleElement.sendKeys(text);

            LOGGER.log(Level.FINE, "Text entered successfully in: {0}", elementInfo);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to enter text in: {0}", elementInfo);
            LOGGER.log(Level.FINE, "Text entry failure details", e);
            throw e;
        }
    }


    /**
     * Verify that the app is not running in the background after launch
     * @param appPackage The package name of the app
     */
    public static void checkAppIsNotInBackground(String appPackage) {
        LOGGER.log(Level.INFO, "Verifying app is not running in background...");

        try {
            // Query the app state
            // 0=Not installed, 1=Not running, 2=Running in background/suspended,
            // 3=Running in background, 4=Running in foreground
            Object appState = DriverManager.getDriver().executeScript("mobile: queryAppState", Map.of("appId", appPackage));

            LOGGER.log(Level.INFO, "App state: {0}", appState);

            // Convert to integer for comparison
            int state = 0;
            if (appState instanceof Number) {
                state = ((Number) appState).intValue();
            } else if (appState instanceof String) {
                state = Integer.parseInt((String) appState);
            }

            // Check if the app is running in the foreground (state 4)
            if (state != 4) {
                LOGGER.log(Level.WARNING, "App is not running in foreground! Current state: {0}", state);

                // Try to activate the app again
                LOGGER.log(Level.INFO, "Attempting to activate app again...");
                DriverManager.getDriver().executeScript("mobile: activateApp", Map.of("appId", appPackage));

                // Check state again
                appState = DriverManager.getDriver().executeScript("mobile: queryAppState", Map.of("appId", appPackage));
                LOGGER.log(Level.INFO, "App state after reactivation: {0}", appState);
            } else {
                LOGGER.log(Level.INFO, "App is running in foreground as expected");
            }
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to verify app state", e);
        }
    }
}
