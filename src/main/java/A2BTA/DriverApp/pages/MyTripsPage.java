package A2BTA.DriverApp.pages;

import io.appium.java_client.pagefactory.AndroidFindBy;
import org.openqa.selenium.WebElement;

import java.util.logging.Level;
import java.util.logging.Logger;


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

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Plot_Button_LTR")
    private WebElement goOnDutyButton;  // Go On Duty
    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button_LTR")
    private WebElement homeButton; // Home
    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/NewQuery_Button_LTR")
    private WebElement tripIssuesButton;  // Trip Issues
    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/ShowPaymentViewButton_LTR")
    private WebElement paymentsButton; // Payments

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView_Compact")
    private WebElement myTripsTitle; // My Trips
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'On Trip #')]")
    private WebElement tripNumberText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Requested Pickup:')]")
    private WebElement requestedPickupText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'IVTSyd')]")
    private WebElement ivtSydText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Meter On')]")
    private WebElement meterOnText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Duration:')]")
    private WebElement durationText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Pick Up')]")
    private WebElement pickUpText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Street Hail')]")
    private WebElement streetHailText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Locate')]")
    private WebElement locateText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, '1')]")
    private WebElement locateNumberText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Nav')]")
    private WebElement navText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Destination')]")
    private WebElement destinationText;
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'As Directed')]")
    private WebElement asDirectedText;


    public MyTripsPage() {
        super();
        // Page elements are initialized in BasePage constructor
    }

    /**
     * Click pause trip button
     */
    public void clickPauseTripButton() {
        // Click using coordinates
        createClickAction(PAUSE_TRIP_BUTTON_X, PAUSE_TRIP_BUTTON_Y);
        LOGGER.log(Level.INFO, "Pause trip button clicked");

    }

    /**
     * Click end trip button
     */
    public void clickEndTripButton() {
        // Click using coordinates
        createClickAction(END_TRIP_BUTTON_X, END_TRIP_BUTTON_Y);
        LOGGER.log(Level.INFO, "End trip button clicked");

    }

    /**
     * click close for Payments and  trip
     */
    public void clickCloseTripPaymentsButton() {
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
     *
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
     *
     * @return true if all elements are displayed, false otherwise
     */
    public boolean verifyMyTripsSectionElements() {
        try {
            waitForElement(myTripsTitle);
            waitForElement(tripNumberText);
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
            LOGGER.log(Level.INFO, "All elements on My Trips page are displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Not all elements on My Trips page are displayed", e);
            return false;
        }
    }

    /**
     * Get trip number
     *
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
     * Get button text
     *
     * @param ele WebElement to get text from
     * @return button text
     */
    public String getButtonText(WebElement ele) {
        try {
            String text = ele.getText();
            LOGGER.log(Level.INFO, "Button text : " + text);
            return text;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to get button text", e);
            throw e;
        }
    }

    /**
     * Get button color
     *
     * @param element WebElement to get color from
     * @return button color as a string
     */
    public String getButtonColor(WebElement element) {
        try {
            // Try different attributes that might contain color information
            String backgroundColor = element.getAttribute("backgroundColor");
            if (backgroundColor != null && !backgroundColor.isEmpty()) {
                LOGGER.log(Level.INFO, "Button background color: " + backgroundColor);
                return backgroundColor;
            }

            String color = element.getAttribute("color");
            if (color != null && !color.isEmpty()) {
                LOGGER.log(Level.INFO, "Button color: " + color);
                return color;
            }

            // Try getting the background color using CSS value (may work in some contexts)
            String cssBackgroundColor = element.getCssValue("background-color");
            if (cssBackgroundColor != null && !cssBackgroundColor.isEmpty()) {
                LOGGER.log(Level.INFO, "Button CSS background color: " + cssBackgroundColor);
                return cssBackgroundColor;
            }

            LOGGER.log(Level.WARNING, "Could not determine button color");
            return "";
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to get button color", e);
            return "";
        }
    }

    /**
     * Verify all buttons on the My Trips page
     *
     * @return true if all button texts match expected values, false otherwise
     */
    public boolean verifyMyTripsBottomPanelButtons() {
        try {
            waitForElement(goOnDutyButton);
            waitForElement(homeButton);
            waitForElement(tripIssuesButton);
            waitForElement(paymentsButton);

            // Get button texts
            String goOnDutyText = getButtonText(goOnDutyButton);
            String homeText = getButtonText(homeButton);
            String tripIssuesText = getButtonText(tripIssuesButton);
            String paymentsText = getButtonText(paymentsButton);

            // Get button colors
//            String goOnDutyColor = getButtonColor(goOnDutyButton);
//            String homeColor = getButtonColor(homeButton);
//            String tripIssuesColor = getButtonColor(tripIssuesButton);
//            String paymentsColor = getButtonColor(paymentsButton);

            // Verify button texts
            boolean goOnDutyTextMatch = "Go On Duty".equals(goOnDutyText);
            boolean homeTextMatch = "Home".equals(homeText);
            boolean tripIssuesTextMatch = "Trip Issues".equals(tripIssuesText);
            boolean paymentsTextMatch = "Payments".equals(paymentsText);

            // Log text verification results
            LOGGER.log(Level.INFO, "Go On Duty button text verification: " + goOnDutyTextMatch);
            LOGGER.log(Level.INFO, "Home button text verification: " + homeTextMatch);
            LOGGER.log(Level.INFO, "Trip Issues button text verification: " + tripIssuesTextMatch);
            LOGGER.log(Level.INFO, "Payments button text verification: " + paymentsTextMatch);

            // Log button colors
//            LOGGER.log(Level.INFO, "Go On Duty button color: " + goOnDutyColor);
//            LOGGER.log(Level.INFO, "Home button color: " + homeColor);
//            LOGGER.log(Level.INFO, "Trip Issues button color: " + tripIssuesColor);
//            LOGGER.log(Level.INFO, "Payments button color: " + paymentsColor);

            // Return true if all button texts match expected values
            return goOnDutyTextMatch && homeTextMatch && tripIssuesTextMatch && paymentsTextMatch;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to verify all My Trips buttons", e);
            return false;
        }
    }
}
