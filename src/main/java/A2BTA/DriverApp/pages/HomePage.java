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

public class HomePage {
	
	AndroidDriver driver;
		
	public HomePage(AndroidDriver driver)
	{
		this.driver = driver;
		PageFactory.initElements(new AppiumFieldDecorator(driver), this);
		
	}
    
	public void ClickLogoffButton()
	{
		System.out.println("Home Page");
		WebElement logoffButton = driver.findElement(By.xpath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/LogoffButton_LTR\"]"));
		logoffButton.click();
	    System.out.println("Logoff Button: Clicked");
	}
	public void ClickConfirmLogoffButton()
	{
		System.out.println("Confim Logoff Page");
		try {
			Thread.sleep(5000);
		} catch (InterruptedException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
		WebElement confirmLogoffButton = driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton"));
		confirmLogoffButton.click();
	    System.out.println("Logoff Button: Clicked");
	}
	public void ClickStartMeterButton()
	{
		System.out.println("Home Page: ClickStartMeterButton");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		By startMeterButton = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/StartMeter_Button_LTR");
		
		// Wait until the element is visible
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(startMeterButton));
        
        ele.click();
	  
	    System.out.println("Start Meter Button: Clicked");
	}
	public void ClickConfirmStartMeterButton(PointerInput finger)
	{
		System.out.println("ClickConfirmStartMeterButton");
		new WebDriverWait(driver, Duration.ofSeconds(10));
			
		new AndroidActions(driver).CreateClickAction(1380, 1058);
		System.out.println("ConfirmStartMeterButton: Clicked");
	
		
	}
}
