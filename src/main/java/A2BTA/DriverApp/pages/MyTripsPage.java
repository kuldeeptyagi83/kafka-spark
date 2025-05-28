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
 * Page object for the My Trips screen
 */
public class MyTripsPage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(MyTripsPage.class.getName());
    
    // Coordinates for buttons that need to be clicked using coordinates
    private static final int PAUSE_TRIP_BUTTON_X = 1063;
    private static final int PAUSE_TRIP_BUTTON_Y = 808;
    private static final int END_TRIP_BUTTON_X = 1713;
    private static final int END_TRIP_BUTTON_Y = 820;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/SoftMeterPlaceholder_View")
    private WebElement softMeterPlaceholder;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/OnDuty_Button")
    private WebElement goOnDutyButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button_LTR")
    private WebElement homeButton;
    
    public MyTripsPage() {
        super();
        // Page elements are initialized in BasePage constructor
    }
    
    /**
     * Click pause trip button
     * @param finger PointerInput for touch actions
     */
    public void clickPauseTripButton(PointerInput finger) {

            LOGGER.log(Level.INFO, "Pause trip button clicked");

    }
    
    /**
     * Click end trip button
     * @param finger PointerInput for touch actions
     */
    public void clickEndTripButton(PointerInput finger) {

            // Click using coordinates
            createClickAction(END_TRIP_BUTTON_X, END_TRIP_BUTTON_Y);
            LOGGER.log(Level.INFO, "End trip button clicked");

    }
    
    /**
     * Click go on duty button
     */
    public void clickGoOnDutyButton() {

            goOnDutyButton.click();
            LOGGER.log(Level.INFO, "Go on duty button clicked");

    }
    
    /**
     * Click home button
     */
    public void clickHomeButton() {

            homeButton.click();
            LOGGER.log(Level.INFO, "Home button clicked");

    }
    
    /**
     * Check if my trips page is displayed
     * @return true if my trips page is displayed, false otherwise
     */
    public boolean isMyTripsPageDisplayed() {
        try {
            waitForElement(softMeterPlaceholder);
            LOGGER.log(Level.INFO, "My trips page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "My trips page is not displayed", e);
            return false;
        }
    }
}
