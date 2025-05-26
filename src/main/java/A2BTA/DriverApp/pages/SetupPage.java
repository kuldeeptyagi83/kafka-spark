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

public class SetupPage extends AndroidActions {
	
	AndroidDriver driver;

	public SetupPage(AndroidDriver driver)
	{
		super(driver);
		this.driver = driver;
		PageFactory.initElements(new AppiumFieldDecorator(driver), this);
	
	}  
	
	public void EnterAdminPin(String adminPin)
	{
		System.out.println("Enter Admin Pin");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));

		By aeAdminPin = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AdminPINTextView");
		
		// Wait until the element is visible
        wait.until(ExpectedConditions.visibilityOfElementLocated(aeAdminPin));
  
        // Enter the value of pin
        Enter(adminPin);
		System.out.println("Admin Pin is Entered: "+adminPin);
	}
	
	public void EnterURI(String strUri)
	{
		System.out.println("Enter URI");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		
		//Define the locator for the element
		By aeUri = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/ServerAddress_Text");
		
		// Wait until the element is visible
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(aeUri));
        
        ele.click();
        ClickClear();
        
        // Enter the value of URI
        Enter(strUri);
		System.out.println("URI is Entered: "+strUri );
	}
	
	public void EnterPort(String port)
	{
		System.out.println("Enter Port");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		
		//Define the locator for the element
		By aePort = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Port_Text");
		
		// Wait until the element is visible
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(aePort));
        
        ele.click();
        ClickClear();
        
        // Enter the value of pin
        Enter(port);
		System.out.println("Port is Entered: "+port);
	}
	public void EnterAssetId(String assetId)
	{
		System.out.println("Enter Asset Id");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));
		
		//Define the locator for the element
		By aeAssetId = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AssetId_Text");
		
		// Wait until the element is visible
        WebElement ele = wait.until(ExpectedConditions.visibilityOfElementLocated(aeAssetId));
        
        ele.click();
        ClickClear();
        
        // Enter the value of pin
        Enter(assetId);
		System.out.println("Asset Id is Entered: " +assetId);
	}
	
	
	public void ClickClear()
	{
		System.out.println("SoftKeyboardPage: Click Clear");
		//Define the locator for the element
		WebElement aeClear =  driver.findElement(By.xpath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/ButtonTextButton\" and @text='CLR']"));
		aeClear.click();
	    System.out.println("Clear: Clicked");
	}
	public void ClickConnect()
	{
		System.out.println("SetupPage: Connect Button");
		//Define the locator for the element
		WebElement aeConnectButton =  driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/UpdateSettingsButton"));
		aeConnectButton.click();
	    System.out.println("Connect: Clicked");
	}
	
}
