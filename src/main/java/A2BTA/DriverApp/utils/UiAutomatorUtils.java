package A2BTA.DriverApp.utils;

import io.appium.java_client.AppiumBy;
import io.appium.java_client.android.AndroidDriver;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import java.time.Duration;
import java.util.logging.Level;
import java.util.logging.Logger;

/**
 * Examples of using UiAutomator selectors with Appium to click elements based on text
 */
public class UiAutomatorUtils extends AppiumUtils{
    private static final Logger LOGGER = Logger.getLogger(UiAutomatorUtils.class.getName());
    protected final AndroidDriver driver;
    private final WebDriverWait wait;

    public UiAutomatorUtils(AndroidDriver driver) {
        super(driver);
        this.driver = driver;
        this.wait = new WebDriverWait(driver, Duration.ofSeconds(20));
    }

    /**
     * Click element by exact text match using UiSelector
     * @param text The exact text to match
     */
    public void clickByExactText(String text) {
        LOGGER.log(Level.INFO, "Clicking element with exact text: {0}", text);
        try {
            // UiSelector to find element by exact text
            String uiSelectorString = "new UiSelector().text(\"" + text + "\")";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked element with text: {0}", text);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click element with text: " + text, e);
            throw e;
        }
    }

    /**
     * Click element by partial text match using UiSelector
     * @param partialText The partial text to match
     */
    public void clickByPartialText(String partialText) {
        LOGGER.log(Level.INFO, "Clicking element with partial text: {0}", partialText);
        try {
            // UiSelector to find element by partial text
            String uiSelectorString = "new UiSelector().textContains(\"" + partialText + "\")";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked element containing text: {0}", partialText);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click element containing text: " + partialText, e);
            throw e;
        }
    }

    /**
     * Click element by text that starts with a specific string using UiSelector
     * @param startText The starting text to match
     */
    public void clickByTextStartsWith(String startText) {
        LOGGER.log(Level.INFO, "Clicking element with text starting with: {0}", startText);
        try {
            // UiSelector to find element by text that starts with
            String uiSelectorString = "new UiSelector().textStartsWith(\"" + startText + "\")";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked element with text starting with: {0}", startText);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click element with text starting with: " + startText, e);
            throw e;
        }
    }

    /**
     * Click element by text using UiSelector with multiple conditions
     * @param text The text to match
     * @param className The class name to match
     */
    public void clickByTextAndClassName(String text, String className) {
        LOGGER.log(Level.INFO, "Clicking element with text: {0} and class name: {1}", new Object[]{text, className});
        try {
            // UiSelector to find element by text and class name
            String uiSelectorString = "new UiSelector().text(\"" + text + "\").className(\"" + className + "\")";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked element with text: {0} and class name: {1}", new Object[]{text, className});
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click element with text: " + text + " and class name: " + className, e);
            throw e;
        }
    }

    /**
     * Click element by text that is clickable using UiSelector
     * @param text The text to match
     */
    public void clickByTextAndClickable(String text) {
        LOGGER.log(Level.INFO, "Clicking clickable element with text: {0}", text);
        try {
            // UiSelector to find element by text that is clickable
            String uiSelectorString = "new UiSelector().text(\"" + text + "\").clickable(true)";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked clickable element with text: {0}", text);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click clickable element with text: " + text, e);
            throw e;
        }
    }

    /**
     * Click element by text using UiSelector with index
     * @param text The text to match
     * @param index The index of the element if multiple elements match
     */
    public void clickByTextWithIndex(String text, int index) {
        LOGGER.log(Level.INFO, "Clicking element with text: {0} at index: {1}", new Object[]{text, index});
        try {
            // UiSelector to find element by text with index
            String uiSelectorString = "new UiSelector().text(\"" + text + "\").instance(" + index + ")";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked element with text: {0} at index: {1}", new Object[]{text, index});
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click element with text: " + text + " at index: " + index, e);
            throw e;
        }
    }

    /**
     * Click element by text using UiSelector with resource ID
     * @param text The text to match
     * @param resourceId The resource ID to match
     */
    public void clickByTextAndResourceId(String text, String resourceId) {
        LOGGER.log(Level.INFO, "Clicking element with text: {0} and resource ID: {1}", new Object[]{text, resourceId});
        try {
            // UiSelector to find element by text and resource ID
            String uiSelectorString = "new UiSelector().text(\"" + text + "\").resourceId(\"" + resourceId + "\")";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked element with text: {0} and resource ID: {1}", new Object[]{text, resourceId});
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click element with text: " + text + " and resource ID: " + resourceId, e);
            throw e;
        }
    }

    /**
     * Click element by text using UiSelector with description
     * @param text The text to match
     */
    public void clickByTextOrDescription(String text) {
        LOGGER.log(Level.INFO, "Clicking element with text or description: {0}", text);
        try {
            // UiSelector to find element by text or description
            String uiSelectorString = "new UiSelector().textOrDescription(\"" + text + "\")";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked element with text or description: {0}", text);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click element with text or description: " + text, e);
            throw e;
        }
    }

    /**
     * Click element by text using UiSelector with parent-child relationship
     * @param parentText The text of the parent element
     * @param childText The text of the child element to click
     */
    public void clickChildByParentText(String parentText, String childText) {
        LOGGER.log(Level.INFO, "Clicking child element with text: {0} under parent with text: {1}", new Object[]{childText, parentText});
        try {
            // UiSelector to find child element by parent text and child text
            String uiSelectorString = "new UiSelector().text(\"" + parentText + "\").childSelector(new UiSelector().text(\"" + childText + "\"))";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiSelectorString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully clicked child element with text: {0} under parent with text: {1}", new Object[]{childText, parentText});
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click child element with text: " + childText + " under parent with text: " + parentText, e);
            throw e;
        }
    }

    /**
     * Click element by text using UiSelector with scrolling
     * @param text The text to match
     */
    public void clickByTextWithScroll(String text) {
        LOGGER.log(Level.INFO, "Scrolling to and clicking element with text: {0}", text);
        try {
            // UiScrollable to scroll to the element with the given text
            String uiScrollableString = "new UiScrollable(new UiSelector().scrollable(true)).scrollIntoView(new UiSelector().text(\"" + text + "\"))";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiScrollableString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully scrolled to and clicked element with text: {0}", text);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to scroll to and click element with text: " + text, e);
            throw e;
        }
    }

    /**
     * Click element by text using UiSelector with scrolling to the beginning
     * @param text The text to match
     */
    public void clickByTextWithScrollToBeginning(String text) {
        LOGGER.log(Level.INFO, "Scrolling to beginning and clicking element with text: {0}", text);
        try {
            // UiScrollable to scroll to the beginning and find the element with the given text
            String uiScrollableString = "new UiScrollable(new UiSelector().scrollable(true)).scrollToBeginning(10).scrollIntoView(new UiSelector().text(\"" + text + "\"))";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiScrollableString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully scrolled to beginning and clicked element with text: {0}", text);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to scroll to beginning and click element with text: " + text, e);
            throw e;
        }
    }

    /**
     * Click element by text using UiSelector with scrolling to the end
     * @param text The text to match
     */
    public void clickByTextWithScrollToEnd(String text) {
        LOGGER.log(Level.INFO, "Scrolling to end and clicking element with text: {0}", text);
        try {
            // UiScrollable to scroll to the end and find the element with the given text
            String uiScrollableString = "new UiScrollable(new UiSelector().scrollable(true)).scrollToEnd(10).scrollIntoView(new UiSelector().text(\"" + text + "\"))";
            WebElement element = driver.findElement(AppiumBy.androidUIAutomator(uiScrollableString));
            wait.until(ExpectedConditions.elementToBeClickable(element));
            element.click();
            LOGGER.log(Level.INFO, "Successfully scrolled to end and clicked element with text: {0}", text);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to scroll to end and click element with text: " + text, e);
            throw e;
        }
    }
}
    /**
     * Example usage

        // Click on element with partial text "Fare"
        clickByPartialText("Fare");

        // Click on element with text starting with "Incl."
        clickByTextStartsWith("Incl.");

        // Click on element with text "HIRED" and class name "android.widget.TextView"
        clickByTextAndClassName("HIRED", "android.widget.TextView");

     */