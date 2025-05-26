package A2BTA.DriverApp.pages;

import java.time.Duration;

import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import A2BTA.DriverApp.utils.AndroidActions;
import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

public class LoginPage extends AndroidActions{

	AndroidDriver driver;
	public LoginPage(AndroidDriver driver)
	{
		super(driver);
		this.driver = driver;
		PageFactory.initElements(new AppiumFieldDecorator(driver), this);
		
	}
	
	public void EnterDriverNumber(String strDriverNumber)
	{
		System.out.println("Enter Driver Number");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		
		//Define the locator for the element
		By aeDriverNumber = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DriverNumberTextView");
		
		// Wait until the element is visible
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(aeDriverNumber));
        
        ele.click();
      
        // Enter the value of pin
        Enter(strDriverNumber);
		System.out.println("Driver Number is Entered: "+strDriverNumber);
		
	}
	public void EnterDriverPIN(String strDriverPin)
	{
		System.out.println("Enter Driver Pin");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		
		//Define the locator for the element
		By aeDriverPin = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DriverPINTextView");
		
		// Wait until the element is visible
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(aeDriverPin));
        
        ele.click();
      
        // Enter the value of pin
        Enter(strDriverPin);
		System.out.println("Driver Pin is Entered: "+strDriverPin);
		
	}
	public void ClickLoginButton()
	{
		System.out.println("Login Page: Log In");
		//Define the locator for the element
		WebElement aeLoginButton =  driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/LoginButton"));
		aeLoginButton.click();
	    System.out.println("Log In: Clicked");
		
	}
	
}
