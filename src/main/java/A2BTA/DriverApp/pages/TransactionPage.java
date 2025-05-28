package A2BTA.DriverApp.pages;

import java.time.Duration;
import java.util.Arrays;

import javax.print.attribute.standard.DateTimeAtCompleted;

import A2BTA.DriverApp.utils.DriverManager;
import org.openqa.selenium.By;

import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import A2BTA.DriverApp.utils.AndroidActions;
import io.appium.java_client.android.AndroidDriver;

import io.appium.java_client.pagefactory.AppiumFieldDecorator;

public class TransactionPage extends BasePage {
	
	@FindBy(xpath = "//android.widget.Button[@resource-id=\"au.com.dmg.axispay:id/buttonCash\"]")
	private WebElement cashButton;
		
	public TransactionPage()
	{
		// Call the BasePage constructor which will initialize driver, wait, and finger from AndroidActions
		super();
		// Page elements are initialized in BasePage constructor
	}
	
	public void ClickCashButton()
	{
		// Use BasePage methods for waiting and clicking
		cashButton.click();
	}
	
	public void ClickCashPaymentButton() {
		// Use AndroidActions method for creating click actions
		createClickAction(200, 1000);
	}
	
	public void ClickNoButton() {
		// Use AndroidActions method for creating click actions
		createClickAction(200, 1000);
	}
	
}
