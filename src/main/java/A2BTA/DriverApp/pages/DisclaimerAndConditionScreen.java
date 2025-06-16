package A2BTA.DriverApp.pages;

import io.appium.java_client.pagefactory.AndroidFindBy;
import org.openqa.selenium.WebElement;

import java.util.logging.Level;
import java.util.logging.Logger;


/**
 * Page object for the Disclaimer screen
 */
public class DisclaimerAndConditionScreen extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(DisclaimerAndConditionScreen.class.getName());


    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView")
    private WebElement titleTextView;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton")
    private WebElement acceptButton;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton")
    private WebElement cancelButton;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/CenterBottomMenu_View")
    private WebElement acknowledgeButton;

    public DisclaimerAndConditionScreen() {
        super();
        // Page elements are initialized in BasePage constructor
    }

    /**
     * Click the Accept button on the disclaimer page
     */
    public void clickDisclaimerAcceptButton() {
        waitForElementAttributeValue(titleTextView, "text", "Disclaimer");
        acceptButton.click();
    }

    /**
     * Click the Cancel/Decline button on the disclaimer page
     */
    public void clickDisclaimerCancelButton() {
        waitForElementAttributeValue(titleTextView, "text", "Disclaimer");
        cancelButton.click();
    }

    /**
     * Click the Accept button on the disclaimer page
     */
    public void clickTnCAcceptButton() {
        waitForElementAttributeValue(titleTextView, "text", "Terms And Conditions");
        acceptButton.click();
    }

    /**
     * Click the Cancel/Decline button on the disclaimer page
     */
    public void clickTnCCancelButton() {
        waitForElementAttributeValue(titleTextView, "text", "Terms And Conditions");
        cancelButton.click();
    }

    /**
     * Click the Acknowledge button on the disclaimer page
     */
    public void clickAcknowledgeButton() {
        acknowledgeButton.click();
    }

    /**
     * Verify the disclaimer page is displayed
     *
     * @return true if the disclaimer page is displayed, false otherwise
     */
    public boolean isDisclaimerScreenDisplayed() {
        try {
            // Use the new method that combines waiting for visibility and attribute value
            waitForElementAttributeValue(titleTextView, "text", "Disclaimer");
            LOGGER.log(Level.INFO, "Disclaimer page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Disclaimer page is not displayed", e);
            return false;
        }
    }

    /**
     * Verify the T&A page is displayed
     *
     * @return true if the T&A page is displayed, false otherwise
     */
    public boolean isTermsAndConditionScreenDisplayed() {
        try {
            // Use the new method that combines waiting for visibility and attribute value
            waitForElementAttributeValue(titleTextView, "text", "Terms And Conditions");
            LOGGER.log(Level.INFO, "T&A page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "T&A page is not displayed", e);
            return false;
        }
    }
}
