package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;

import io.appium.java_client.pagefactory.AndroidFindBy;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;

/**
 * Page object for the Fare Breakdown screen
 */
public class FareBreakdownPage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(FareBreakdownPage.class.getName());
    
    // Title
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Fare Breakdown')]")
    private WebElement fareBreakdownTitle;
    
    // Coordinates for buttons that may need to be clicked using coordinates
    private static final int RETRY_BUTTON_X = 455;
    private static final int RETRY_BUTTON_Y = 1100;
    
    private static final int END_TRIP_BUTTON_X = 1403;
    private static final int END_TRIP_BUTTON_Y = 1100;
    
    public FareBreakdownPage() {
        super();
        // Page elements are initialized in BasePage constructor
    }
    
    /**
     * Check if Fare Breakdown page is displayed
     */
    public void isFareBreakdownPageDisplayed() {
        try {
            waitForElement(fareBreakdownTitle);
            LOGGER.log(Level.INFO, "Fare Breakdown page is displayed");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Fare Breakdown page is not displayed", e);
        }
    }


    public void clickRetryButton( ) {
        createClickAction(RETRY_BUTTON_X, RETRY_BUTTON_Y);
        LOGGER.log(Level.INFO, "Pause trip button clicked");

    }

    public void clickEndTripButton( ) {
        createClickAction(END_TRIP_BUTTON_X, END_TRIP_BUTTON_Y);
        LOGGER.log(Level.INFO, "Pause trip button clicked");

    }

}
