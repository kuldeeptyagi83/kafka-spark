package A2BTA.DriverApp.pages;

import java.time.Duration;

import org.openqa.selenium.By;

import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import io.appium.java_client.android.AndroidDriver;

import io.appium.java_client.pagefactory.AppiumFieldDecorator;

public class DevicesPage {
	
	AndroidDriver driver;
		
	public DevicesPage(AndroidDriver driver)
	{
		this.driver = driver;
		PageFactory.initElements(new AppiumFieldDecorator(driver), this);
		
	}
    
	public void ClickBackButton()
	{
		System.out.println("Devices Page");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		By backButton = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Close_Button_Left");
		
		// Wait until the element is visible
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(backButton));
        
        ele.click();
	  
	    System.out.println("Back Button: Clicked");
	    
	}
	
}
