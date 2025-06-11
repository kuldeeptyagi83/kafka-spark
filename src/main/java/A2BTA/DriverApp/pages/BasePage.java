package A2BTA.DriverApp.pages;

import java.time.Duration;
import java.util.logging.Level;
import java.util.logging.Logger;
import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.PageFactory;
import A2BTA.DriverApp.utils.AndroidActions;
import A2BTA.DriverApp.utils.DriverManager;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

/**
 * Base page class that all page objects extend
 * Extends AndroidActions to provide access to Android-specific actions
 */
public abstract class BasePage extends AndroidActions {
    protected static final Logger LOGGER = Logger.getLogger(BasePage.class.getName());
    protected static final By CLEAR_BUTTON_LOCATOR = By.xpath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/ButtonTextButton\" and @text='CLR']");
    
    // Default timeout for element initialization
    private static final Duration ELEMENT_TIMEOUT = Duration.ofSeconds(15);
    
    /**
     * Constructor
     */
    public BasePage() {
        // Call the AndroidActions constructor with the driver from DriverManager
        super(DriverManager.getDriver());
        
        // Initialize page elements using PageFactory with AppiumFiledDecorator
        //  handles both WebElement and MobileElement fields
        PageFactory.initElements(new AppiumFieldDecorator(DriverManager.getDriver(), ELEMENT_TIMEOUT), this);
        
        LOGGER.log(Level.INFO, "Initialized {0}", this.getClass().getSimpleName());
    }

    /**
     * Click clear button
     */
    public void clickClearButton() {
        LOGGER.log(Level.INFO, "Clicking clear button");
        WebElement clearButton = driver.findElement(CLEAR_BUTTON_LOCATOR);
        clearButton.click();
        LOGGER.log(Level.INFO, "Clear button clicked");
    }

    /**
     * Enter text by clicking on virtual keyboard buttons
     * @param text Text to enter
     */
    public void ClearAndEnterText(String text) {
        clickClearButton();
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
}
