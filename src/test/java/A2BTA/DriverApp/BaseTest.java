package A2BTA.DriverApp;

import A2BTA.DriverApp.pages.*;
import A2BTA.DriverApp.utils.*;
import org.testng.annotations.AfterSuite;
import org.testng.annotations.BeforeMethod;
import org.testng.annotations.BeforeSuite;
import org.testng.annotations.Listeners;

import java.net.MalformedURLException;
import java.net.URISyntaxException;
import java.util.Map;
import java.util.logging.Level;
import java.util.logging.Logger;

import static A2BTA.DriverApp.utils.DriverManager.developmentMode;
import static org.testng.Assert.assertTrue;

/**
 * Base test class that handles setup and teardown for all tests
 */
@Listeners(TestListener.class)
public class BaseTest {
    private static final Logger LOGGER = Logger.getLogger(BaseTest.class.getName());

    // Page objects
    protected DisclaimerPage disclaimerPage;
    protected SetupPage setupPage;
    protected TermsConditionPage termsConditionPage;
    protected LoginPage loginPage;
    protected DevicesPage devicePage;
    protected HomePage homePage;
    protected MyTripsPage myTripsPage;
    protected TransactionPage transactionPage;
    protected ModulesPage modulesPage;
    protected FareBreakdownPage fareBreakdownPage;
    protected TripPage tripPage;

    // Configuration
    protected ConfigManager config;

    /**
     * Setup method that runs before each test class
     */
    @BeforeSuite
    public void globalAppSetup() throws MalformedURLException, URISyntaxException, InterruptedException {
        LOGGER.log(Level.INFO, "Setting up test environment");

        // Initialize configuration
        config = ConfigManager.getInstance();

        // Start Appium server
        startAppiumServer();

        // Initialize driver
        initializeAndroidDriver();

        // Initialize pages
        initializePages();

        // Skip setupApp if in development mode
        if (!developmentMode) {
            // Setup app for testing
            setupApp();
        } else {
            System.out.println("Development mode: Skipping setupApp to preserve app state");
        }
    }

    /**
     * Launch app before each test method
     */
    @BeforeMethod
    public void cleanSetup() {
        LOGGER.log(Level.INFO, "Terminating and launching app ...");
        String appPackage = config.getProperty("app.package");

        // Terminate the app if it's running
        DriverManager.getDriver().executeScript("mobile: terminateApp", Map.of("appId", appPackage));

        // Launch the app
        DriverManager.getDriver().executeScript("mobile: activateApp", Map.of("appId", appPackage));

        LOGGER.log(Level.INFO, "Terminated and launched app successfully");
    }

    /**
     * Launch app before each test method
     */
//    TODO:
//    @BeforeMethod
//    public void cleanSetup() {
//        LOGGER.log(Level.INFO, "Terminating and launching app ...");
//        String appPackage = config.getProperty("app.package");
//
//        // Terminate the app if it's running
//        DriverManager.getDriver().executeScript("mobile: terminateApp", Map.of("appId", appPackage));
//
//        // Launch the app
//        DriverManager.getDriver().executeScript("mobile: activateApp", Map.of("appId", appPackage));
//
//        LOGGER.log(Level.INFO, "Terminated and launched app successfully");
//    }


    /**
     * Start Appium server
     */
    private void startAppiumServer() {
        String appiumJsPath = config.getProperty("appium.js.path");
        String serverIp = config.getProperty("appium.server.ip");
        int serverPort = config.getIntProperty("appium.server.port", 4723);
        // Use String.format to avoid comma in the port number
        LOGGER.log(Level.INFO, "Starting Appium server at " + serverIp + ":" + serverPort);
        AppiumServerManager.startServer(appiumJsPath, serverIp, serverPort);
        LOGGER.log(Level.INFO, "Appium server started successfully");
    }

    /**
     * Initialize Android driver
     */
    private void initializeAndroidDriver() throws MalformedURLException {
        LOGGER.log(Level.INFO, "Initializing Android driver");
        String platformName = config.getProperty("device.platform");
        String deviceName = config.getProperty("device.name");
        String platformVersion = config.getProperty("device.version");
        String appPackage = config.getProperty("app.package");
        String appActivity = config.getProperty("app.activity");
        DriverManager.initializeAndroidDriver(platformName, deviceName, platformVersion, appPackage, appActivity);
        LOGGER.log(Level.INFO, "Android driver initialized successfully");
    }

    private void initializePages() {
        // Initialize page objects
        setupPage = new SetupPage();
        disclaimerPage = new DisclaimerPage();
        termsConditionPage = new TermsConditionPage();
        loginPage = new LoginPage();
        fareBreakdownPage = new FareBreakdownPage();
        devicePage = new DevicesPage();
        homePage = new HomePage();
        myTripsPage = new MyTripsPage();
        transactionPage = new TransactionPage();
        modulesPage = new ModulesPage();
        tripPage = new TripPage();

        LOGGER.log(Level.INFO, "Page objects initialized successfully");
    }

    /**
     * Setup app for testing
     */
    private void setupApp() {
        setupPage.clickSettingOnDispatchSystem();
        assertTrue(setupPage.isSetupPageDisplayedForAdminPin(), "Setup screen for Admin pin should be displayed");

        setupPage.enterAdminPinOnSetup(null);
        assertTrue(setupPage.isSetupPageDisplayedForURI(), "Setup screen for URI,POrt and Asset Id should be displayed");

        setupPage.enterUriPortAndAsset();
        assertTrue(disclaimerPage.isDisclaimerPageDisplayed(), "Disclaimer page should be displayed");

        // Accept disclaimer
        disclaimerPage.clickAcceptButton();

        // Accept T&A
        termsConditionPage.clickAcceptButton();

        //TODO: Fix as per flow
        // Verify disclaimer page is displayed
//        assertTrue(termsConditionPage.isTermsAndConditionPageDisplayed(), "Terms and condition page should be displayed.");

        LOGGER.log(Level.INFO, "App setup completed successfully");
    }

    /**
     * Take a screenshot manually during test execution
     *
     * @param screenshotName Name of the screenshot
     * @return Path to the saved screenshot
     */
    protected String takeScreenshot(String screenshotName) {
        LOGGER.log(Level.INFO, "Taking manual screenshot: {0}", screenshotName);
        AppiumUtils appiumUtils = new AppiumUtils(DriverManager.getDriver());
        return appiumUtils.takeScreenshot(screenshotName);
    }

    /**
     * Teardown method that runs after each test class
     */
    @AfterSuite
    public void tearDown() {
        LOGGER.log(Level.INFO, "Tearing down test environment");
        // Quit the driver
        DriverManager.quitDriver();
        LOGGER.log(Level.INFO, "Driver quit successfully");
        // Stop the Appium server
        AppiumServerManager.stopServer();
        LOGGER.log(Level.INFO, "Appium server stopped successfully");
    }
}
