package A2BTA.DriverApp.pages;

import java.time.Duration;
import java.util.logging.Level;

import A2BTA.DriverApp.utils.DriverManager;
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

	public void clickTCCancelButton()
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
