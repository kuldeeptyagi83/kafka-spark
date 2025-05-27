package A2BTA.DriverApp.utils;

import java.time.Duration;
import java.util.Arrays;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.openqa.selenium.By;
import org.openqa.selenium.Dimension;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.interactions.Pause;
import org.openqa.selenium.interactions.Sequence;
import org.openqa.selenium.interactions.PointerInput.Origin;
import org.openqa.selenium.interactions.PointerInput.Kind;
import org.openqa.selenium.interactions.PointerInput.MouseButton;

import io.appium.java_client.android.AndroidDriver;

/**
 * Utility class for Android-specific actions
 */
public class AndroidActions extends AppiumUtils {
    private static final Logger LOGGER = Logger.getLogger(AndroidActions.class.getName());
    protected PointerInput finger;
    protected static final By CLEAR_BUTTON_LOCATOR = By.xpath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/ButtonTextButton\" and @text='CLR']");
    
    public AndroidActions(AndroidDriver driver) {
        super(driver);
        this.finger = new PointerInput(Kind.TOUCH, "finger");
    }
    
    /**
     * Enter text by clicking on virtual keyboard buttons
     * @param text Text to enter
     */
    public void enterText(String text) {
        clickClear();
        LOGGER.log(Level.INFO, "Entering text: {0}", text);
        String buttonIdentifier = ".//android.widget.Button[@text='@BUTTON@']";
        char[] textEntered = text.toCharArray();
        for (char c : textEntered) {
            try {
                driver.findElement(By.xpath(buttonIdentifier.replace("@BUTTON@", Character.toString(c)))).click();
            } catch (Exception e) {
                LOGGER.log(Level.WARNING, "Failed to click button for character: " + c, e);
            }
        }
    }
    
    /**
     * Create and perform a click action at specific coordinates
     * @param offsetX X coordinate
     * @param offsetY Y coordinate
     * @return Sequence object representing the action
     */
    public Sequence createClickAction(int offsetX, int offsetY) {
        LOGGER.log(Level.INFO, "Creating click action at coordinates: {0},{1}", new Object[]{offsetX, offsetY});
        Sequence clickSequence = new Sequence(this.finger, 0);
        clickSequence.addAction(this.finger.createPointerMove(Duration.ofMillis(100), Origin.viewport(), offsetX, offsetY));
        clickSequence.addAction(this.finger.createPointerDown(MouseButton.LEFT.asArg()));
        clickSequence.addAction(new Pause(this.finger, Duration.ofMillis(250)));
        clickSequence.addAction(this.finger.createPointerUp(MouseButton.LEFT.asArg()));
        
        this.driver.perform(Arrays.asList(clickSequence));
        return clickSequence;
    }
    
    /**
     * Click on element using coordinates instead of Selenium click
     * @param element WebElement to click
     */
    public void tapElement(WebElement element) {
        LOGGER.log(Level.INFO, "Tapping element");
        org.openqa.selenium.Rectangle rect = element.getRect();
        int centerX = rect.getX() + rect.getWidth() / 2;
        int centerY = rect.getY() + rect.getHeight() / 2;
        createClickAction(centerX, centerY);
    }
    
    /**
     * Swipe from one point to another
     * @param startX Starting X coordinate
     * @param startY Starting Y coordinate
     * @param endX Ending X coordinate
     * @param endY Ending Y coordinate
     * @param durationMs Duration of swipe in milliseconds
     */
    public void swipe(int startX, int startY, int endX, int endY, int durationMs) {
        LOGGER.log(Level.INFO, "Swiping from ({0},{1}) to ({2},{3})", new Object[]{startX, startY, endX, endY});
        Sequence swipe = new Sequence(finger, 0);
        swipe.addAction(finger.createPointerMove(Duration.ofMillis(0), Origin.viewport(), startX, startY));
        swipe.addAction(finger.createPointerDown(MouseButton.LEFT.asArg()));
        swipe.addAction(finger.createPointerMove(Duration.ofMillis(durationMs), Origin.viewport(), endX, endY));
        swipe.addAction(finger.createPointerUp(MouseButton.LEFT.asArg()));
        driver.perform(Arrays.asList(swipe));
    }
    
    /**
     * Scroll down on the screen
     */
    public void scrollDown() {
        LOGGER.log(Level.INFO, "Scrolling down");
        Dimension size = driver.manage().window().getSize();
        int startX = size.getWidth() / 2;
        int startY = (int) (size.getHeight() * 0.7);
        int endY = (int) (size.getHeight() * 0.3);
        swipe(startX, startY, startX, endY, 500);
    }
    
    /**
     * Scroll up on the screen
     */
    public void scrollUp() {
        LOGGER.log(Level.INFO, "Scrolling up");
        Dimension size = driver.manage().window().getSize();
        int startX = size.getWidth() / 2;
        int startY = (int) (size.getHeight() * 0.3);
        int endY = (int) (size.getHeight() * 0.7);
        swipe(startX, startY, startX, endY, 500);
    }
    
    /**
     * Long press on an element
     * @param element WebElement to long press
     * @param durationMs Duration of long press in milliseconds
     */
    public void longPress(WebElement element, int durationMs) {
        LOGGER.log(Level.INFO, "Long pressing element for {0}ms", durationMs);
        org.openqa.selenium.Rectangle rect = element.getRect();
        int centerX = rect.getX() + rect.getWidth() / 2;
        int centerY = rect.getY() + rect.getHeight() / 2;
        
        Sequence longPress = new Sequence(finger, 0);
        longPress.addAction(finger.createPointerMove(Duration.ofMillis(0), Origin.viewport(), centerX, centerY));
        longPress.addAction(finger.createPointerDown(MouseButton.LEFT.asArg()));
        longPress.addAction(new Pause(finger, Duration.ofMillis(durationMs)));
        longPress.addAction(finger.createPointerUp(MouseButton.LEFT.asArg()));
        driver.perform(Arrays.asList(longPress));
    }

            /**
     * Click clear button
     */
    public void clickClear() {
        LOGGER.log(Level.INFO, "Clicking clear button");
        WebElement clearButton = driver.findElement(CLEAR_BUTTON_LOCATOR);
        clearButton.click();
        LOGGER.log(Level.INFO, "Clear button clicked");
    }
}
