package A2BTA.DriverApp.pages;

import java.time.Duration;

import javax.print.attribute.standard.DateTimeAtCompleted;

import org.openqa.selenium.By;

import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import A2BTA.DriverApp.utils.AndroidActions;
import io.appium.java_client.android.AndroidDriver;

import io.appium.java_client.pagefactory.AppiumFieldDecorator;

public class TransactionPage{
	
	AndroidDriver driver;
		
	public TransactionPage(AndroidDriver driver)
	{
		this.driver = driver;
		PageFactory.initElements(new AppiumFieldDecorator(driver), this);
		
	}
    
	public void ClickCashButton()
	{
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		By cashButton = By.xpath("//android.widget.Button[@resource-id=\"au.com.dmg.axispay:id/buttonCash\"]");
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(cashButton));
        ele.click();
	  
	    
	}
	
	public void ClickCashPaymentButton() {
		
			new AndroidActions(driver).createClickAction(200, 1000);
		
		
		
	}
	
	public void ClickNoButton() {
		
	
		new AndroidActions(driver).createClickAction(200, 1000);
		
		
		
	}
	
}
