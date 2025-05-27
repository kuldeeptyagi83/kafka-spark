package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;

import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;

import A2BTA.DriverApp.utils.AndroidActions;
import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

/**
 * Page object for the Disclaimer screen
 */
public class DisclaimerPage extends AndroidActions  {
    private static final Logger LOGGER = Logger.getLogger(DisclaimerPage.class.getName());
    
    // Element locators
    private static final By TITLE_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView");
    private static final By ACCEPT_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton");
    private static final By DECLINE_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton");
    private static final By ACKNOWLEDGE_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/CenterBottomMenu_View");
      
    // Button types
    public enum ButtonType {
        ACCEPT, DECLINE, ACKNOWLEDGE
    }
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton")
    private WebElement acceptButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton")
    private WebElement declineButton;
    
    public DisclaimerPage(AndroidDriver driver) {
        super(driver);
        PageFactory.initElements(new AppiumFieldDecorator(driver), this);
    }
    
    /**
     * Generic method to click a button on the disclaimer page
     * @param buttonType Type of button to click
     * @param useFallbackCoordinates Whether to use fallback coordinates if direct click fails
     */
    public void clickButton(ButtonType buttonType, boolean useFallbackCoordinates) {
        By buttonLocator;
        String buttonName;
        
        // Determine which button to click
        switch (buttonType) {
            case ACCEPT:
                buttonLocator = ACCEPT_BUTTON_LOCATOR;
                buttonName = "Accept";
                break;
            case DECLINE:
                buttonLocator = DECLINE_BUTTON_LOCATOR;
                buttonName = "Decline";
                break;
            case ACKNOWLEDGE:
                buttonLocator = ACKNOWLEDGE_BUTTON_LOCATOR;
                buttonName = "Acknowledge";
                break;
            default:
                LOGGER.log(Level.SEVERE, "Invalid button type: {0}", buttonType);
                return;
        }
        
        LOGGER.log(Level.INFO, "Clicking {0} button on Disclaimer page", buttonName);
        
        // Wait for the title to contain "Disclaimer"
        try {
            WebElement titleElement = waitForElementToBeVisible(TITLE_LOCATOR);
            wait.until(ExpectedConditions.attributeContains(titleElement, "text", "Disclaimer"));
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Could not verify disclaimer title", e);
        }
        
        // Try to find and click the button directly first
        if (isElementPresent(buttonLocator)) {
            try {
                WebElement button = waitForElementToBeClickable(buttonLocator);
                button.click();
                LOGGER.log(Level.INFO, "{0} button clicked directly", buttonName);
                return;
            } catch (Exception e) {
                LOGGER.log(Level.WARNING, "Could not click {0} button directly", buttonName);
            }
        }
    }
    
    /**
     * Click the Accept button on the disclaimer page
     */
    public void clickAcceptButton() {
        clickButton(ButtonType.ACCEPT, true);
    }
    
    /**
     * Click the Cancel/Decline button on the disclaimer page
     */
    public void clickCancelButton() {
        clickButton(ButtonType.DECLINE, false);
    }
    
    /**
     * Click the Acknowledge button on the disclaimer page
     */
    public void clickAcknowledgeButton() {
        clickButton(ButtonType.ACKNOWLEDGE, false);
    }
    
    /**
     * Verify the disclaimer page is displayed
     * @return true if the disclaimer page is displayed, false otherwise
     */
    public boolean isDisclaimerPageDisplayed() {
        try {
            WebElement titleElement = waitForElementToBeVisible(TITLE_LOCATOR);
            wait.until(ExpectedConditions.attributeContains(titleElement, "text", "Disclaimer"));
            LOGGER.log(Level.INFO, "Disclaimer page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Disclaimer page is not displayed", e);
            return false;
        }
    }
}
