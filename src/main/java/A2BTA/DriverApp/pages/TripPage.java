package A2BTA.DriverApp.pages;

import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;

import java.util.logging.Level;
import java.util.logging.Logger;

/**
 * Page object for the Fare Breakdown screen
 */
public class TripPage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(TripPage.class.getName());

    // Title
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button")
    private WebElement HomeButton;


    public TripPage() {
        super();
        // Page elements are initialized in BasePage constructor
    }
    
public void clickHomeButton () {
        HomeButton.click();
}



}
