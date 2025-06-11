package A2BTA.DriverApp.utils;

import java.time.Duration;
import java.util.Arrays;
import java.util.List;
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
public class AndroidActions extends UiAutomatorUtils {
    private static final Logger LOGGER = Logger.getLogger(AndroidActions.class.getName());
    protected PointerInput finger;

    public AndroidActions(AndroidDriver driver) {
        super(driver);
        this.finger = new PointerInput(Kind.TOUCH, "finger");
    }
    

    /**
     * Create and perform a click action at specific coordinates
     *
     * @param offsetX X coordinate
     * @param offsetY Y coordinate
     */
    public void createClickAction(int offsetX, int offsetY) {
        LOGGER.log(Level.INFO, "Creating click action at coordinates: {0},{1}", new Object[]{offsetX, offsetY});
        Sequence clickSequence = new Sequence(this.finger, 0);
        clickSequence.addAction(this.finger.createPointerMove(Duration.ofMillis(100), Origin.viewport(), offsetX, offsetY));
        clickSequence.addAction(this.finger.createPointerDown(MouseButton.LEFT.asArg()));
        clickSequence.addAction(new Pause(this.finger, Duration.ofMillis(250)));
        clickSequence.addAction(this.finger.createPointerUp(MouseButton.LEFT.asArg()));
        
        this.driver.perform(List.of(clickSequence));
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
        driver.perform(List.of(longPress));
    }

    //Pinch (Zoom Out)
    public void pinch(int centerX, int centerY, int distance) {
        // First finger
        PointerInput finger1 = new PointerInput(PointerInput.Kind.TOUCH, "finger1");
        Sequence sequence1 = new Sequence(finger1, 0);

        // Second finger
        PointerInput finger2 = new PointerInput(PointerInput.Kind.TOUCH, "finger2");
        Sequence sequence2 = new Sequence(finger2, 0);

        // Move fingers to starting positions (apart)
        sequence1.addAction(finger1.createPointerMove(Duration.ofMillis(0),
                PointerInput.Origin.viewport(), centerX + distance, centerY));
        sequence2.addAction(finger2.createPointerMove(Duration.ofMillis(0),
                PointerInput.Origin.viewport(), centerX - distance, centerY));

        // Press down with both fingers
        sequence1.addAction(finger1.createPointerDown(PointerInput.MouseButton.LEFT.asArg()));
        sequence2.addAction(finger2.createPointerDown(PointerInput.MouseButton.LEFT.asArg()));

        // Move both fingers to center (pinch)
        sequence1.addAction(finger1.createPointerMove(Duration.ofMillis(500),
                PointerInput.Origin.viewport(), centerX, centerY));
        sequence2.addAction(finger2.createPointerMove(Duration.ofMillis(500),
                PointerInput.Origin.viewport(), centerX, centerY));

        // Release both fingers
        sequence1.addAction(finger1.createPointerUp(PointerInput.MouseButton.LEFT.asArg()));
        sequence2.addAction(finger2.createPointerUp(PointerInput.MouseButton.LEFT.asArg()));

        // Perform both sequences
        driver.perform(Arrays.asList(sequence1, sequence2));
    }

//    Spread (Zoom In)
    public void spread(int centerX, int centerY, int distance) {
        // First finger
        PointerInput finger1 = new PointerInput(PointerInput.Kind.TOUCH, "finger1");
        Sequence sequence1 = new Sequence(finger1, 0);

        // Second finger
        PointerInput finger2 = new PointerInput(PointerInput.Kind.TOUCH, "finger2");
        Sequence sequence2 = new Sequence(finger2, 0);

        // Move fingers to starting positions (center)
        sequence1.addAction(finger1.createPointerMove(Duration.ofMillis(0),
                PointerInput.Origin.viewport(), centerX, centerY));
        sequence2.addAction(finger2.createPointerMove(Duration.ofMillis(0),
                PointerInput.Origin.viewport(), centerX, centerY));

        // Press down with both fingers
        sequence1.addAction(finger1.createPointerDown(PointerInput.MouseButton.LEFT.asArg()));
        sequence2.addAction(finger2.createPointerDown(PointerInput.MouseButton.LEFT.asArg()));

        // Move fingers apart
        sequence1.addAction(finger1.createPointerMove(Duration.ofMillis(500),
                PointerInput.Origin.viewport(), centerX + distance, centerY));
        sequence2.addAction(finger2.createPointerMove(Duration.ofMillis(500),
                PointerInput.Origin.viewport(), centerX - distance, centerY));

        // Release both fingers
        sequence1.addAction(finger1.createPointerUp(PointerInput.MouseButton.LEFT.asArg()));
        sequence2.addAction(finger2.createPointerUp(PointerInput.MouseButton.LEFT.asArg()));

        // Perform both sequences
        driver.perform(Arrays.asList(sequence1, sequence2));
    }

}
