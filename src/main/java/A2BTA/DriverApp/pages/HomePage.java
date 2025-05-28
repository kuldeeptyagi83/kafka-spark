package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;

import A2BTA.DriverApp.utils.DriverManager;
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
public class HomePage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(HomePage.class.getName());
    
    @FindBy(xpath = "//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/LogoffButton_LTR\"]")
    private WebElement logoffButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton")
    private WebElement confirmLogoffButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/StartMeter_Button_LTR")
    private WebElement startMeterButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton")
    private WebElement confirmStartMeterButton;
    
    public HomePage() {
        super();
        // Page elements are initialized in BasePage constructor
    }
    
    /**
     * Click logoff button
     */
    public void clickLogoffButton() {
        LOGGER.log(Level.INFO, "Clicking logoff button");
        
        try {
            waitForElementToBeClickable(logoffButton);
            logoffButton.click();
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
        

            confirmLogoffButton.click();
            LOGGER.log(Level.INFO, "Confirm logoff button clicked");

    }
    
    /**
     * Click start meter button
     */
    public void clickStartMeterButton() {
        LOGGER.log(Level.INFO, "Clicking start meter button");

            startMeterButton.click();
            LOGGER.log(Level.INFO, "Start meter button clicked");

    }
    
    /**
     * Click confirm start meter button
     * @param finger PointerInput for touch actions
     */
    public void clickConfirmStartMeterButton(PointerInput finger) {
        LOGGER.log(Level.INFO, "Clicking confirm start meter button");
        
                    confirmStartMeterButton.click();
                    LOGGER.log(Level.INFO, "Confirm start meter button clicked directly");

    }
    
    /**
     * Check if home page is displayed
     * @return true if home page is displayed, false otherwise
     */
    public boolean isHomePageDisplayed() {
        try {
            waitForElement(startMeterButton);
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
            waitForElement(startMeterButton);
            LOGGER.log(Level.INFO, "Home page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Home page is not displayed", e);
            return false;
        }
    }
}
