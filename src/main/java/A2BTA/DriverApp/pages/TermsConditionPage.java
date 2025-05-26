package A2BTA.DriverApp.pages;

import java.time.Duration;

import org.openqa.selenium.By;

import org.openqa.selenium.WebElement;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import A2BTA.DriverApp.utils.AndroidActions;
import io.appium.java_client.android.AndroidDriver;

import io.appium.java_client.pagefactory.AppiumFieldDecorator;

public class TermsConditionPage {
	
	AndroidDriver driver;
	
	WebElement cancelButton;

	
	public TermsConditionPage(AndroidDriver driver)
	{
		this.driver = driver;
		PageFactory.initElements(new AppiumFieldDecorator(driver), this);
		
	}
    
	public void clickTCAcceptButton(PointerInput finger) throws InterruptedException
	{
		/*System.out.println("Terms and Condition Page");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		By acceptButton = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton");
	    WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(acceptButton));
	    ele.click();*/
		System.out.println("Terms and Condition Page");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(5));
		wait.until(ExpectedConditions.attributeContains(driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView")), "text", "Terms And Conditions"));
	   	new AndroidActions(driver).CreateClickAction(1678, 1130);
		System.out.println("Accept Button is clicked");
			
	}
	
	public void clickTCCancelButton()
	{
		System.out.println("Terms and Condition Page");
		WebElement cancelButton = driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton"));
		cancelButton.click();
		System.out.println("Cancel Button:Clicked");
	}
}
