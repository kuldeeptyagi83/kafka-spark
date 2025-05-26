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

public class MyTripsPage {
	
	AndroidDriver driver;
		
	public MyTripsPage(AndroidDriver driver)
	{
		this.driver = driver;
		PageFactory.initElements(new AppiumFieldDecorator(driver), this);
		
	}
    
	public void ClickPauseTripButton(PointerInput finger) 
	{
		System.out.println("My Trips Page");
		//new WebDriverWait(driver, Duration.ofSeconds(10));
		//mtdata_taxi_tablet.mtdata_taxi_tablet:id/SoftMeterPlaceholder_View
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(15));
		wait.until(ExpectedConditions.visibilityOf(driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/SoftMeterPlaceholder_View"))));
		new AndroidActions(driver).CreateClickAction(1063, 808);
		System.out.println("Pause Trip Button:  clicked");
	}
	public void ClickEndTripButton(PointerInput finger) 
	{
		System.out.println("My Trips Page");
		//new WebDriverWait(driver, Duration.ofSeconds(10));
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(5));
		wait.until(ExpectedConditions.visibilityOf(driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/SoftMeterPlaceholder_View"))));
		new AndroidActions(driver).CreateClickAction(1713, 820);
		System.out.println("End Trip Button: Clicked");
	}
	
	
	public void ClickGoOnDutyButton() 
	{
		System.out.println("My Trips Page");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
	    By goOnDutyButton = By.id("//mtdata_taxi_tablet.mtdata_taxi_tablet:id/OnDuty_Button");
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(goOnDutyButton));
        ele.click();
        System.out.println("Go On Duty Button: Clicked");
	}
	//mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button_LTR
	
	public void ClickHomeButton() 
	{
		System.out.println("My Trips Page");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
	    By homeButton = By.id("//mtdata_taxi_tablet.mtdata_taxi_tablet:id/Home_Button_LTR");
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(homeButton));
        ele.click();
        System.out.println("Home Button: Clicked");
	}
}
