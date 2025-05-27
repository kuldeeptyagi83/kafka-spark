package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;

import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;

import A2BTA.DriverApp.utils.AndroidActions;
import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

/**
 * Page object for the Home screen
 */
public class HomePage extends AndroidActions {
    private static final Logger LOGGER = Logger.getLogger(HomePage.class.getName());
    
    // Element locators
    private static final By LOGOFF_BUTTON_LOCATOR = By.xpath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/LogoffButton_LTR\"]");
    private static final By CONFIRM_LOGOFF_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton");
    private static final By START_METER_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/StartMeter_Button_LTR");
    private static final By CONFIRM_START_METER_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton");
    
    @FindBy(xpath = "//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/LogoffButton_LTR\"]")
    private WebElement logoffButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/StartMeter_Button_LTR")
    private WebElement startMeterButton;
    
    public HomePage(AndroidDriver driver) {
        super(driver);
        PageFactory.initElements(new AppiumFieldDecorator(driver), this);
    }
    
    /**
     * Click logoff button
     */
    public void clickLogoffButton() {
        LOGGER.log(Level.INFO, "Clicking logoff button");
        
        try {
            WebElement button = waitForElementToBeClickable(LOGOFF_BUTTON_LOCATOR);
            button.click();
            LOGGER.log(Level.INFO, "Logoff button clicked");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click logoff button", e);
            throw e;
        }
    }
    
    /**
     * Click confirm logoff button
     */
    public void clickConfirmLogoffButton() {
        LOGGER.log(Level.INFO, "Clicking confirm logoff button");
        
        try {
            // Wait for the confirm dialog to appear
            WebElement button = waitForElementToBeClickable(CONFIRM_LOGOFF_BUTTON_LOCATOR);
            button.click();
            LOGGER.log(Level.INFO, "Confirm logoff button clicked");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click confirm logoff button", e);
            throw e;
        }
    }
    
    /**
     * Click start meter button
     */
    public void clickStartMeterButton() {
        LOGGER.log(Level.INFO, "Clicking start meter button");
        
        try {
            WebElement button = waitForElementToBeClickable(START_METER_BUTTON_LOCATOR);
            button.click();
            LOGGER.log(Level.INFO, "Start meter button clicked");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click start meter button", e);
            throw e;
        }
    }
    
    /**
     * Click confirm start meter button
     * @param finger PointerInput for touch actions
     */
    public void clickConfirmStartMeterButton(PointerInput finger) {
        LOGGER.log(Level.INFO, "Clicking confirm start meter button");
        
        try {
            // Try to find and click the button directly first
            if (isElementPresent(CONFIRM_START_METER_BUTTON_LOCATOR)) {
                try {
                    WebElement button = driver.findElement(CONFIRM_START_METER_BUTTON_LOCATOR);
                    button.click();
                    LOGGER.log(Level.INFO, "Confirm start meter button clicked directly");
                    return;
                } catch (Exception e) {
                    LOGGER.log(Level.WARNING, "Could not click confirm start meter button directly, using coordinates", e);
                }
            }
            
            // Fall back to using coordinates if direct click fails
            createClickAction(1380, 1058);
            LOGGER.log(Level.INFO, "Confirm start meter button clicked using coordinates");
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click confirm start meter button", e);
            throw e;
        }
    }
    
    /**
     * Check if home page is displayed
     * @return true if home page is displayed, false otherwise
     */
    public boolean isHomePageDisplayed() {
        try {
            waitForElementToBeVisible(START_METER_BUTTON_LOCATOR);
            LOGGER.log(Level.INFO, "Home page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Home page is not displayed", e);
            return false;
        }
    }

      
    /**
     * Check if home page is displayed
     * @return true if home page is displayed, false otherwise
     */
    public boolean isLogInFailedDisplayed() {
        try {
            waitForElementToBeVisible(START_METER_BUTTON_LOCATOR);
            LOGGER.log(Level.INFO, "Home page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Home page is not displayed", e);
            return false;
        }
    }
}
