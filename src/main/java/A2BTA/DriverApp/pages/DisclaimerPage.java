package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;


/**
 * Page object for the Disclaimer screen
 */
public class DisclaimerPage extends BasePage  {
    private static final Logger LOGGER = Logger.getLogger(DisclaimerPage.class.getName());

    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView")
    private WebElement titleTextView;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton")
    private WebElement acceptButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton")
    private WebElement cancelButton;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/CenterBottomMenu_View")
    private WebElement acknowledgeButton;
    
    public DisclaimerPage() {
        super();
        // Page elements are initialized in BasePage constructor
    }

    /**
     * Click the Accept button on the disclaimer page
     */
    public void clickAcceptButton() {
        acceptButton.click();
    }
    
    /**
     * Click the Cancel/Decline button on the disclaimer page
     */
    public void clickCancelButton() {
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
     * @return true if the disclaimer page is displayed, false otherwise
     */
    public boolean isDisclaimerPageDisplayed() {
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
}
