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

public class DisclaimerPage {
	
	AndroidDriver driver;
	WebElement acceptButton;
	By cancelButton;

	
	public DisclaimerPage(AndroidDriver driver)
	{
		this.driver = driver;
		PageFactory.initElements(new AppiumFieldDecorator(driver), this);
		
	}
    
	public void clickAcceptButton(PointerInput finger) 
	{
		//String disclaimerTitle  =  driver.findElement(By.xpath("//android.widget.TextView[@text='Disclaimer']")).getText();
		//Assert.a(disclaimerTitle, "Disclaimer");
		//acceptButton = driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton"));
	   // acceptButton.click();
		System.out.println("Disclaimer Page");
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(5));
		wait.until(ExpectedConditions.attributeContains(driver.findElement(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView")), "text", "Disclaimer"));
		new AndroidActions(driver).CreateClickAction(1678, 1130);
		System.out.println("Accept Button is clicked");
	}
	
	
	public void clickCancelButton()
	{
		WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(30));

		cancelButton = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeclineButton");
		
		// Wait until the button is visible
        WebElement button = wait.until(ExpectedConditions.visibilityOfElementLocated(cancelButton));

        // Perform actions with the button
        button.click();
		System.out.println("Cancel Button is clicked");
	}
}
