package A2BTA.DriverApp.pages;

import java.time.Duration;

import A2BTA.DriverApp.utils.AndroidActions;
import A2BTA.DriverApp.utils.DriverManager;
import org.openqa.selenium.By;

import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import io.appium.java_client.android.AndroidDriver;

import io.appium.java_client.pagefactory.AppiumFieldDecorator;

public class DevicesPage extends BasePage {
	
	@FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Close_Button_Left")
	private WebElement backButton;
		
	public DevicesPage()
	{
		// Call the BasePage constructor which will initialize driver, wait, and finger from AndroidActions
		super();
		// Page elements are initialized in BasePage constructor
	}
    
	public void ClickBackButton()
	{
		// Use BasePage methods for waiting and clicking
		waitForElement(backButton);
		backButton.click();
	}
	
}
