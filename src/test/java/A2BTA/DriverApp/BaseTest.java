package A2BTA.DriverApp;


import java.io.File;
import java.net.MalformedURLException;
import java.net.URISyntaxException;
import java.time.Duration;

import A2BTA.DriverApp.pages.*;
import io.appium.java_client.service.local.AppiumServiceBuilder;
import org.openqa.selenium.*;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.support.ui.WebDriverWait;
import org.testng.annotations.AfterClass;
import org.testng.annotations.BeforeClass;

import A2BTA.DriverApp.pages.TermsConditionPage;
import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.android.options.UiAutomator2Options;
import io.appium.java_client.service.local.AppiumDriverLocalService;

public class BaseTest {
    public AndroidDriver driver;
    public AndroidDriver driver2;
    public AppiumDriverLocalService service;
    public WebDriverWait wait;
    public DisclaimerPage disclaimerPage;
    public SetupPage setupPage;
    public TermsConditionPage termsConditionPage;
    public LoginPage loginPage;
    public DevicesPage devicePage;
    public HomePage homePage;
    public MyTripsPage myTripsPage;
    public TransactionPage transactionPage;
    public PointerInput finger;


    @BeforeClass
    public void ConfigTest() throws MalformedURLException, URISyntaxException, InterruptedException {

        service = new AppiumServiceBuilder().withAppiumJS(new File("C:\\Users\\kuldeep.tyagi\\AppData\\Roaming\\npm\\node_modules\\appium\\build\\lib\\main.js"))
                .withIPAddress("127.0.0.1").usingPort(4723)
                .withArgument(() -> "--session-override").build();
        service.start();

        UiAutomator2Options options = new UiAutomator2Options();
        options.setPlatformName("Android");
        options.setPlatformVersion("13");
//		options.setDeviceName("samsung SM-T575");
//		options.setAppPackage("mtdata_taxi_tablet.mtdata_taxi_tablet");
//		options.setAppActivity("crc64ac03c840c2735c0d.SplashScreen");
        options.setDeviceName("Samsung Tab Active3");
        options.setAppPackage("mtdata_taxi_tablet.mtdata_taxi_tablet");
        options.setAppActivity("crc643ff5b1a2c1d37782.MainActivity");
        options.setAutomationName("UiAutomator2");
        options.setCapability("noReset", false); // Clear app data
        options.setCapability("fullReset", false); // Avoid reinstalling the app
        options.setCapability("autoGrantPermissions", true); // Automatically grant app permissions

        driver = new AndroidDriver(service.getUrl(), options);
        disclaimerPage = new DisclaimerPage(driver);
        setupPage = new SetupPage(driver);
        termsConditionPage = new TermsConditionPage(driver);
        loginPage = new LoginPage(driver);
        devicePage = new DevicesPage(driver);
        homePage = new HomePage(driver);
        myTripsPage = new MyTripsPage(driver);

//        driver.terminateApp("mtdata_taxi_tablet.mtdata_taxi_tablet");
//        driver.activateApp("mtdata_taxi_tablet.mtdata_taxi_tablet");

        driver.manage().timeouts().implicitlyWait(Duration.ofSeconds(10));
        clickElementIfPresent(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/SetupButton"));

        setupPage.EnterAdminPin("445566");
        setupPage.EnterURI("auv-tcs-001.13cabs.com.au");
        setupPage.EnterPort("13162");
        setupPage.EnterAssetId("28041911");
        setupPage.ClickConnect();
        disclaimerPage.clickAcceptButton(finger);
//        mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton
//        mtdata_taxi_tablet.mtdata_taxi_tablet:id/AcceptButton
//        mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView - > Disclaimer
//        mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView - > Terms And Conditions
        clickElementIfPresent(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView"));
    }

    @AfterClass
    public void TearDown() {
        driver.quit();
    }


    public void clickElementIfPresent(By locator) {
        if (isElementPresent(locator)) {
            WebElement element = driver.findElement(locator);
            element.click();
        } else {
            System.out.println("Element with locator: " + locator + " not found.");
        }
    }

    private boolean isElementPresent(By locator) {
        try {
            driver.findElement(locator);
            return true;
        } catch (WebDriverException e) {
            return false;
        }
    }

    public void enterTExt(String text)
    {
        String strButtonIdentifier = ".//android.widget.Button[@text='@BUTTON@']";
        char[] textEntered = text.toCharArray();
        for (char c : textEntered)
        {
            driver.findElement(By.xpath(strButtonIdentifier.replace("@BUTTON@", Character.toString(c)))).click();
        }
    }

}
