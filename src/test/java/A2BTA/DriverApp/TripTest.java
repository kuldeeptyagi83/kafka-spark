package A2BTA.DriverApp;

import java.net.MalformedURLException;
import java.net.URISyntaxException;
import org.testng.annotations.Test;

public class TripTest extends BaseTest {
	@Test
	public void ValidLogin() throws InterruptedException, MalformedURLException, URISyntaxException
	{
		loginPage.EnterDriverNumber("11");
		loginPage.EnterDriverPIN("11");
		loginPage.ClickLoginButton();
		homePage.ClickStartMeterButton();
		homePage.ClickConfirmStartMeterButton(finger);
		myTripsPage.ClickPauseTripButton(finger);
		myTripsPage.ClickEndTripButton(finger);
	    homePage.ClickLogoffButton();
	    homePage.ClickConfirmLogoffButton();
	}
}
