package A2BTA.DriverApp.pages;

import java.time.Duration;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import A2BTA.DriverApp.utils.AndroidActions;
import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

/**
 * Page object for the Disclaimer screen
 */
public class DisclaimerPage extends AndroidActions {
    private static final Logger LOGGER = Logger.getLogger(DisclaimerPage.class.getName());
    
    // Element locators
    private static final By TITLE_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView");
    private static final By ACCEPT_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton");
    private static final By DECLINE_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton");
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton")
    private WebElement acceptButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton")
    private WebElement declineButton;
    
    private final int DEFAULT_WAIT_SECONDS = 30;
    
    public DisclaimerPage(AndroidDriver driver) {
        super(driver);
        PageFactory.initElements(new AppiumFieldDecorator(driver), this);
    }
    
    /**
     * Click the Accept button on the disclaimer page
     * @param finger PointerInput for touch actions
     */
    public void clickAcceptButton(PointerInput finger) {
        LOGGER.log(Level.INFO, "Clicking Accept button on Disclaimer page");
        
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(5));
        wait.until(ExpectedConditions.attributeContains(
            driver.findElement(TITLE_LOCATOR), "text", "Disclaimer"));
        
        // Try to find and click the accept button directly first
        if (isElementPresent(ACCEPT_BUTTON_LOCATOR)) {
            try {
                driver.findElement(ACCEPT_BUTTON_LOCATOR).click();
                LOGGER.log(Level.INFO, "Accept button clicked directly");
                return;
            } catch (Exception e) {
                LOGGER.log(Level.WARNING, "Could not click Accept button directly, using coordinates", e);
            }
        }
        
        // Fall back to using coordinates if direct click fails
        createClickAction(1678, 1130);
        LOGGER.log(Level.INFO, "Accept button clicked using coordinates");
    }
    
    /**
     * Click the Cancel/Decline button on the disclaimer page
     */
    public void clickCancelButton() {
        LOGGER.log(Level.INFO, "Clicking Cancel button on Disclaimer page");
        
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(DEFAULT_WAIT_SECONDS));
        WebElement button = wait.until(ExpectedConditions.visibilityOfElementLocated(DECLINE_BUTTON_LOCATOR));
        
        button.click();
        LOGGER.log(Level.INFO, "Cancel button clicked");
    }
    
    /**
     * Verify the disclaimer page is displayed
     * @return true if the disclaimer page is displayed, false otherwise
     */
    public boolean isDisclaimerPageDisplayed() {
        try {
            WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(5));
            wait.until(ExpectedConditions.attributeContains(
                driver.findElement(TITLE_LOCATOR), "text", "Disclaimer"));
            LOGGER.log(Level.INFO, "Disclaimer page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Disclaimer page is not displayed", e);
            return false;
        }
    }
}
