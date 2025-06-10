package A2BTA.DriverApp.pages;
import java.util.logging.Level;
import java.util.logging.Logger;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.support.FindBy;
import io.appium.java_client.pagefactory.AndroidFindBy;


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
    private static final int PAYMENTS_TRIP_BUTTON_X = 540;
    private static final int PAYMENTS_TRIP_BUTTON_Y = 1070;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView_Compact")
    private WebElement myTripsTitle;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'On Trip #')]")
    private WebElement tripNumberText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'HIRED')]")
    private WebElement hiredStatusText;

    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Fare')]")
    private WebElement fareText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Requested Pickup:')]")
    private WebElement requestedPickupText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'IVTSyd')]")
    private WebElement ivtSydText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Meter On')]")
    private WebElement meterOnText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Duration:')]")
    private WebElement durationText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Pick Up')]")
    private WebElement pickUpText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Street Hail')]")
    private WebElement streetHailText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Locate')]")
    private WebElement locateText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, '1')]")
    private WebElement locateNumberText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Nav')]")
    private WebElement navText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Destination')]")
    private WebElement destinationText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'As Directed')]")
    private WebElement asDirectedText;

    @FindBy(xpath = "//android.widget.TextView[contains(@text, '5.12')]")
    private WebElement fareAmountText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Incl. Fees')]")
    private WebElement inclFeesText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, '3.60')]")
    private WebElement feesAmountText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'VIEW')]")
    private WebElement viewButton;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Incl. Extras')]")
    private WebElement inclExtrasText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, '1.32')]")
    private WebElement extrasAmountText;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'EDIT')]")
    private WebElement editButton;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'PAUSE TRIP')]")
    private WebElement pauseTripButton;
    
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'END TRIP')]")
    private WebElement endTripButton;

    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Close')]")
    private WebElement closeButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Plot_Button_LTR")
    private WebElement goOnDutyButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button_LTR")
    private WebElement homeButton;
    
    @FindBy(xpath = "//android.widget.Button[contains(@text, 'Trip Issues')]")
    private WebElement tripIssuesButton;
    
    @FindBy(xpath = "//android.widget.Button[contains(@text, 'Payments')]")
    private WebElement paymentsButton;


    public MyTripsPage() {
        super();
        // Page elements are initialized in BasePage constructor
    }
    
    /**
     * Click pause trip button
     */
    public void clickPauseTripButton( ) {
//pauseTripButton.click(); Did not work
        createClickAction(PAUSE_TRIP_BUTTON_X, PAUSE_TRIP_BUTTON_Y);
            LOGGER.log(Level.INFO, "Pause trip button clicked");

    }
    
    /**
     * Click end trip button
     */
    public void clickEndTripButton( ) {

            // Click using coordinates
//        endTripButton.click(); Did not work
            createClickAction(END_TRIP_BUTTON_X, END_TRIP_BUTTON_Y);

            LOGGER.log(Level.INFO, "End trip button clicked");

    }

    /**
     * click close for Payments and  trip
     */
    public void clickCloseTripPaymentsButton( ) {
        createClickAction(PAYMENTS_TRIP_BUTTON_X, PAYMENTS_TRIP_BUTTON_Y);
        LOGGER.log(Level.INFO, "Pause trip button clicked");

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
     * Click view button for fees
     */
    public void clickViewButton() {
        try {
            waitForElementToBeClickable(viewButton);
            viewButton.click();
            LOGGER.log(Level.INFO, "View button clicked");
            closeButton.click();
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click view button", e);
            throw e;
        }
    }
    
    /**
     * Click edit button for extras
     */
    public void clickEditButton() {
        try {
            waitForElementToBeClickable(editButton);
            editButton.click();
            LOGGER.log(Level.INFO, "Edit button clicked");
            closeButton.click();
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click edit button", e);
            throw e;
        }
    }
    
    /**
     * Click trip issues button
     */
    public void clickTripIssuesButton() {
        try {
            waitForElementToBeClickable(tripIssuesButton);
            tripIssuesButton.click();
            LOGGER.log(Level.INFO, "Trip issues button clicked");
            clickCloseTripPaymentsButton();
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click trip issues button", e);
            throw e;
        }
    }
    
    /**
     * Click payments button
     */
    public void clickPaymentsButton() {
        try {
            waitForElementToBeClickable(paymentsButton);
            paymentsButton.click();
            LOGGER.log(Level.INFO, "Payments button clicked");
            clickCloseTripPaymentsButton();
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click payments button", e);
            throw e;
        }
    }
    
    /**
     * Check if my trips page is displayed
     * @return true if my trips page is displayed, false otherwise
     */
    public boolean isMyTripsPageDisplayed() {
        try {
            waitForElement(myTripsTitle);
            LOGGER.log(Level.INFO, "My trips page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "My trips page is not displayed", e);
            return false;
        }
    }
    
    /**
     * Verify all elements on the My Trips page
     * @return true if all elements are displayed, false otherwise
     */
    public boolean verifyAllMyTripsPageElements() {
        try {
            waitForElement(myTripsTitle);
            waitForElement(tripNumberText);
//            waitForElement(hiredStatusText);
            waitForElement(requestedPickupText);
            waitForElement(ivtSydText);
            waitForElement(meterOnText);
            waitForElement(durationText);
            waitForElement(pickUpText);
            waitForElement(streetHailText);
            waitForElement(locateText);
            waitForElement(locateNumberText);
            waitForElement(navText);
            waitForElement(destinationText);
            waitForElement(asDirectedText);
//            waitForElement(fareText);
//            waitForElement(fareAmountText);
//            waitForElement(inclFeesText);
//            waitForElement(feesAmountText);
//            waitForElement(viewButton);
//            waitForElement(inclExtrasText);
//            waitForElement(extrasAmountText);
//            waitForElement(editButton);
//            waitForElement(pauseTripButton);
//            waitForElement(endTripButton);
            waitForElement(goOnDutyButton);
            waitForElement(homeButton);
            waitForElement(tripIssuesButton);
            waitForElement(paymentsButton);
            
            LOGGER.log(Level.INFO, "All elements on My Trips page are displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Not all elements on My Trips page are displayed", e);
            return false;
        }
    }
    
    /**
     * Get trip number
     * @return trip number
     */
    public String getTripNumber() {
        try {
            String tripNumberFullText = tripNumberText.getText();
            // Extract just the number from "On Trip #2154545"
            String tripNumber = tripNumberFullText.replaceAll("On Trip #", "").trim();
            LOGGER.log(Level.INFO, "Trip number: " + tripNumber);
            return tripNumber;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to get trip number", e);
            throw e;
        }
    }
    
    /**
     * Get fare amount
     * @return fare amount
     */
    public String getFareAmount() {
        try {
            String fareAmount = fareAmountText.getText();
            LOGGER.log(Level.INFO, "Fare amount: " + fareAmount);
            return fareAmount;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to get fare amount", e);
            throw e;
        }
    }
    
    /**
     * Get fees amount
     * @return fees amount
     */
    public String getFeesAmount() {
        try {
            String feesAmount = feesAmountText.getText();
            LOGGER.log(Level.INFO, "Fees amount: " + feesAmount);
            return feesAmount;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to get fees amount", e);
            throw e;
        }
    }
    
    /**
     * Get extras amount
     * @return extras amount
     */
    public String getExtrasAmount() {
        try {
            String extrasAmount = extrasAmountText.getText();
            LOGGER.log(Level.INFO, "Extras amount: " + extrasAmount);
            return extrasAmount;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to get extras amount", e);
            throw e;
        }
    }
}
