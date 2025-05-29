package A2BTA.DriverApp.pages;

import java.time.Duration;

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
    
	public void clickTCAcceptButton() throws InterruptedException
	{
	acceptButton.click();
	}
	
	public void clickTCCancelButton()
	{
		cancelButton.click();
	}
}
