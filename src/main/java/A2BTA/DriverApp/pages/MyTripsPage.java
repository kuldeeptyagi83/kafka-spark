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
 * Page object for the My Trips screen
 */
public class MyTripsPage extends AndroidActions {
    private static final Logger LOGGER = Logger.getLogger(MyTripsPage.class.getName());
    
    // Element locators
    private static final By SOFT_METER_PLACEHOLDER_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/SoftMeterPlaceholder_View");
    private static final By GO_ON_DUTY_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/OnDuty_Button");
    private static final By HOME_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button_LTR");
    
    // Coordinates for buttons that need to be clicked using coordinates
    private static final int PAUSE_TRIP_BUTTON_X = 1063;
    private static final int PAUSE_TRIP_BUTTON_Y = 808;
    private static final int END_TRIP_BUTTON_X = 1713;
    private static final int END_TRIP_BUTTON_Y = 820;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/SoftMeterPlaceholder_View")
    private WebElement softMeterPlaceholder;
    
    private final int DEFAULT_WAIT_SECONDS = 30;
    
    public MyTripsPage(AndroidDriver driver) {
        super(driver);
        PageFactory.initElements(new AppiumFieldDecorator(driver), this);
    }
    
    /**
     * Click pause trip button
     * @param finger PointerInput for touch actions
     */
    public void clickPauseTripButton(PointerInput finger) {
        LOGGER.log(Level.INFO, "Clicking pause trip button");
        
        try {
            // Wait for the soft meter placeholder to be visible
            WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(15));
            wait.until(ExpectedConditions.visibilityOfElementLocated(SOFT_METER_PLACEHOLDER_LOCATOR));
            
            // Click using coordinates
            createClickAction(PAUSE_TRIP_BUTTON_X, PAUSE_TRIP_BUTTON_Y);
            LOGGER.log(Level.INFO, "Pause trip button clicked");
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click pause trip button", e);
            throw e;
        }
    }
    
    /**
     * Click end trip button
     * @param finger PointerInput for touch actions
     */
    public void clickEndTripButton(PointerInput finger) {
        LOGGER.log(Level.INFO, "Clicking end trip button");
        
        try {
            // Wait for the soft meter placeholder to be visible
            WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(5));
            wait.until(ExpectedConditions.visibilityOfElementLocated(SOFT_METER_PLACEHOLDER_LOCATOR));
            
            // Click using coordinates
            createClickAction(END_TRIP_BUTTON_X, END_TRIP_BUTTON_Y);
            LOGGER.log(Level.INFO, "End trip button clicked");
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click end trip button", e);
            throw e;
        }
    }
    
    /**
     * Click go on duty button
     */
    public void clickGoOnDutyButton() {
        LOGGER.log(Level.INFO, "Clicking go on duty button");
        
        try {
            WebElement button = waitForElementToBeClickable(GO_ON_DUTY_BUTTON_LOCATOR, DEFAULT_WAIT_SECONDS);
            button.click();
            LOGGER.log(Level.INFO, "Go on duty button clicked");
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click go on duty button", e);
            throw e;
        }
    }
    
    /**
     * Click home button
     */
    public void clickHomeButton() {
        LOGGER.log(Level.INFO, "Clicking home button");
        
        try {
            WebElement button = waitForElementToBeClickable(HOME_BUTTON_LOCATOR, DEFAULT_WAIT_SECONDS);
            button.click();
            LOGGER.log(Level.INFO, "Home button clicked");
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to click home button", e);
            throw e;
        }
    }
    
    /**
     * Check if my trips page is displayed
     * @return true if my trips page is displayed, false otherwise
     */
    public boolean isMyTripsPageDisplayed() {
        try {
            WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(10));
            wait.until(ExpectedConditions.visibilityOfElementLocated(SOFT_METER_PLACEHOLDER_LOCATOR));
            LOGGER.log(Level.INFO, "My trips page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "My trips page is not displayed", e);
            return false;
        }
    }
}
