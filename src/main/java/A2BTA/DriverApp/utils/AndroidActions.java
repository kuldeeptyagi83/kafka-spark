package A2BTA.DriverApp.utils;

import java.time.Duration;
import java.util.Arrays;

import org.openqa.selenium.By;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.interactions.Pause;
import org.openqa.selenium.interactions.Sequence;
import org.openqa.selenium.interactions.PointerInput.Origin;
import org.openqa.selenium.interactions.PointerInput.Kind;
import org.openqa.selenium.interactions.PointerInput.MouseButton;

import io.appium.java_client.android.AndroidDriver;

public class AndroidActions {
	
   AndroidDriver driver;
   PointerInput finger; 
	
	public AndroidActions(AndroidDriver driver)
	{
		this.driver = driver;
		this.finger = new PointerInput(Kind.TOUCH, "finger");

		
	}
	public void Enter(String text)
	{
		String strButtonIdentifier = ".//android.widget.Button[@text='@BUTTON@']";
		char[] textEntered = text.toCharArray();
		for (char c : textEntered)
		{
		  driver.findElement(By.xpath(strButtonIdentifier.replace("@BUTTON@", Character.toString(c)))).click();
		}
	}
	
	public Sequence CreateClickAction(int offsetX, int offsetY) {
        // Create a sequence of actions
		//PointerInput.Origin 
		Sequence clickSequence = new Sequence(this.finger, 0);
        // Add actions to the sequence
        clickSequence.addAction(this.finger.createPointerMove(Duration.ofSeconds(1), Origin.viewport(), offsetX, offsetY));
        clickSequence.addAction(this.finger.createPointerDown(MouseButton.LEFT.asArg()));
        clickSequence.addAction(new Pause(this.finger, Duration.ofMillis(250)));
        clickSequence.addAction(this.finger.createPointerUp(MouseButton.LEFT.asArg()));
        
        this.driver.perform(Arrays.asList(clickSequence));
        

        return clickSequence;
    }

}
