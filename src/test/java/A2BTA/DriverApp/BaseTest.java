package A2BTA.DriverApp;
import java.io.File;
import java.net.MalformedURLException;
import java.net.URISyntaxException;
import java.time.Duration;
import java.util.HashMap;
import java.util.logging.Level;
import java.util.logging.Logger;
import org.openqa.selenium.By;
import org.openqa.selenium.interactions.PointerInput;
import org.testng.annotations.AfterClass;
import org.testng.annotations.BeforeClass;
import org.testng.annotations.BeforeMethod;
import org.testng.annotations.Listeners;
import A2BTA.DriverApp.listeners.TestListener;
import A2BTA.DriverApp.pages.DevicesPage;
import A2BTA.DriverApp.pages.DisclaimerPage;
import A2BTA.DriverApp.pages.HomePage;
import A2BTA.DriverApp.pages.LoginPage;
import A2BTA.DriverApp.pages.MyTripsPage;
import A2BTA.DriverApp.pages.SetupPage;
import A2BTA.DriverApp.pages.TermsConditionPage;
import A2BTA.DriverApp.pages.TransactionPage;
import A2BTA.DriverApp.utils.AppiumUtils;
import A2BTA.DriverApp.utils.ConfigManager;
import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.android.options.UiAutomator2Options;
import io.appium.java_client.service.local.AppiumDriverLocalService;
import io.appium.java_client.service.local.AppiumServiceBuilder;

/**
 * Base test class that handles setup and teardown for all tests
 */
@Listeners(TestListener.class)
public class BaseTest {
    private static final Logger LOGGER = Logger.getLogger(BaseTest.class.getName());
    
    protected AndroidDriver driver;
    protected AppiumDriverLocalService service;
    protected PointerInput finger;
    protected AppiumUtils appiumUtils;
    
    // Page objects
    protected DisclaimerPage disclaimerPage;
    protected SetupPage setupPage;
    protected TermsConditionPage termsConditionPage;
    protected LoginPage loginPage;
    protected DevicesPage devicePage;
    protected HomePage homePage;
    protected MyTripsPage myTripsPage;
    protected TransactionPage transactionPage;
    
    // Configuration
    protected ConfigManager config;

    /**
     * Setup method that runs before each test class
     */
    @BeforeClass
    public void configureTest() throws MalformedURLException, URISyntaxException, InterruptedException {
        LOGGER.log(Level.INFO, "Setting up test environment");
        
        // Initialize configuration
        config = ConfigManager.getInstance();
        
        // Start Appium server
        startAppiumServer();
        
        // Initialize driver
        initializeDriver();
        
        // Initialize page objects
        initializePageObjects();
        
        // Setup app for testing
        setupApp();
    }

    /**
     * Launch app before each test method
     */
    @BeforeMethod
    public void launchApp() {
        LOGGER.log(Level.INFO, "Launching app with activity: {0}", config.getProperty("app.activity"));
        String appPackage = config.getProperty("app.package");
        String appActivity = config.getProperty("app.activity");

        // Extract activity name if it includes the package
        if (appActivity.contains("/")) {
            String[] parts = appActivity.split("/");
            appPackage = parts[0];
            appActivity = parts[1];
        }
        
        try {
            // First, try to close the app if it's running
            try {
                driver.terminateApp(appPackage);
                LOGGER.log(Level.INFO, "Terminated existing app instance");
            } catch (Exception e) {
                LOGGER.log(Level.INFO, "App was not running or could not be terminated: {0}", e.getMessage());
            }
            
            // Launch the app with the specified activity
            driver.activateApp(appPackage);
            
            // Create a HashMap with the activity details
            HashMap<String, String> args = new HashMap<>();
            args.put("appPackage", appPackage);
            args.put("appActivity", appActivity);
            
            // Execute the mobile: startActivity command to ensure we're on the right activity
            driver.executeScript("mobile: startActivity", args);
            
            LOGGER.log(Level.INFO, "App launched successfully with activity: {0}", appActivity);
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Failed to launch app", e);
        }
    }


    
    /**
     * Start Appium server
     */
    private void startAppiumServer() {
        String appiumJsPath = config.getProperty("appium.js.path");
        String serverIp = config.getProperty("appium.server.ip");
        int serverPort = config.getIntProperty("appium.server.port", 4723);
        
        LOGGER.log(Level.INFO, "Starting Appium server at {0}:{1}", new Object[]{serverIp, serverPort});
        
        service = new AppiumServiceBuilder()
                .withAppiumJS(new File(appiumJsPath))
                .withIPAddress(serverIp)
                .usingPort(serverPort)
                .withArgument(() -> "--session-override")
                .build();
        service.start();
        
        LOGGER.log(Level.INFO, "Appium server started successfully");
    }
    
    /**
     * Initialize Android driver
     */
    private void initializeDriver() throws MalformedURLException {
        LOGGER.log(Level.INFO, "Initializing Android driver");
        
        UiAutomator2Options options = new UiAutomator2Options();
        options.setPlatformName(config.getProperty("device.platform"));
        options.setPlatformVersion(config.getProperty("device.version"));
        options.setDeviceName(config.getProperty("device.name"));
        options.setAppPackage(config.getProperty("app.package"));
        options.setAppActivity(config.getProperty("app.activity"));
        options.setAutomationName("UiAutomator2");
        options.setCapability("noReset", false);
        options.setCapability("fullReset", false);
        options.setCapability("autoGrantPermissions", true);
        
        driver = new AndroidDriver(service.getUrl(), options);
        
        // Set implicit wait timeout from configuration
        int implicitWait = config.getIntProperty("test.implicit.wait", 10);
        driver.manage().timeouts().implicitlyWait(Duration.ofSeconds(implicitWait));
        
        // Initialize finger for touch actions
        finger = new PointerInput(PointerInput.Kind.TOUCH, "finger");
        
        // Initialize AppiumUtils with the driver
        appiumUtils = new AppiumUtils(driver);
        
        LOGGER.log(Level.INFO, "Android driver initialized successfully with implicit wait: {0} seconds", implicitWait);
    }
    
    /**
     * Initialize page objects
     */
    private void initializePageObjects() {
        LOGGER.log(Level.INFO, "Initializing page objects");
        
        disclaimerPage = new DisclaimerPage(driver);
        setupPage = new SetupPage(driver);
        termsConditionPage = new TermsConditionPage(driver);
        loginPage = new LoginPage(driver);
        devicePage = new DevicesPage(driver);
        homePage = new HomePage(driver);
        myTripsPage = new MyTripsPage(driver);
        transactionPage = new TransactionPage(driver);
        
        LOGGER.log(Level.INFO, "Page objects initialized successfully");
    }
    
    /**
     * Setup app for testing
     */
    private void setupApp() {
        LOGGER.log(Level.INFO, "Setting up app for testing");
        
        // Click setup button if present
        appiumUtils.clickElementIfPresent(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/SetupButton"));
        
        // Setup with default values from config.properties
        setupPage.setupWithDefaultValues();
        
        // Accept disclaimer
        disclaimerPage.clickAcceptButton();
        
        // Click title text view if present
        appiumUtils.clickElementIfPresent(By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView"));
        
        LOGGER.log(Level.INFO, "App setup completed successfully");
    }

    /**
     * Teardown method that runs after each test class
     */
    @AfterClass
    public void tearDown() {
        LOGGER.log(Level.INFO, "Tearing down test environment");

        if (driver != null) {
            driver.quit();
            LOGGER.log(Level.INFO, "Driver quit successfully");
        }

        if (service != null && service.isRunning()) {
            service.stop();
            LOGGER.log(Level.INFO, "Appium server stopped successfully");
        }
    }
    
    /**
     * Get the Android driver instance
     * @return AndroidDriver instance
     */
    public AndroidDriver getDriver() {
        return driver;
    }
}
