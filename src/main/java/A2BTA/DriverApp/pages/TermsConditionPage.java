package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;

public class TermsConditionPage extends BasePage {
	
	@FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView")
	private WebElement titleTextView;
	
	@FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton")
	private WebElement acceptButton;
	
	@FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton")
	private WebElement cancelButton;
	
	public TermsConditionPage()
	{
		super();
		// Page elements are initialized in BasePage constructor
	}
    
	public void clickAcceptButton()
	{
//		TODO: Fix T & A screen flow as per configuration
		if (isElementDisplayed(acceptButton)) {
			acceptButton.click();
		} else {
			LOGGER.log(Level.WARNING, "No Terms and Condition screen displayed in flow");
		}
	}

	public void clickCancelButton()
	{
		cancelButton.click();
	}

	/**
	 * Verify the T&A page is displayed
	 * @return true if the T&A page is displayed, false otherwise
	 */
	public boolean isTermsAndConditionPageDisplayed() {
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
