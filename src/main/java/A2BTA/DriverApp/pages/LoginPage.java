package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;

import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;

import A2BTA.DriverApp.utils.AndroidActions;
import A2BTA.DriverApp.utils.ConfigManager;
import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

/**
 * Page object for the Login screen
 */
public class LoginPage extends AndroidActions {
    private static final Logger LOGGER = Logger.getLogger(LoginPage.class.getName());
    
    // Element locators
    private static final By DRIVER_NUMBER_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DriverNumberTextView");
    private static final By DRIVER_PIN_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DriverPINTextView");
    private static final By LOGIN_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/LoginButton");
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/LoginButton")
    private WebElement loginButton;
    
    // Configuration manager
    private ConfigManager config;
    
    public LoginPage(AndroidDriver driver) {
        super(driver);
        PageFactory.initElements(new AppiumFieldDecorator(driver), this);
        
        // Initialize configuration manager
        config = ConfigManager.getInstance();
    }
    
    /**
     * Enter driver number
     * @param driverNumber Driver number to enter
     */
    public void enterDriverNumber(String driverNumber) {
        LOGGER.log(Level.INFO, "Entering driver number: {0}", driverNumber);
        
        // Wait until the element is visible and click it
        WebElement element = waitForElementToBeClickable(DRIVER_NUMBER_LOCATOR);
        element.click();
        
        // Enter the driver number
        enterText(driverNumber);
        LOGGER.log(Level.INFO, "Driver number entered successfully");
    }
    
    /**
     * Enter driver PIN
     * @param driverPin Driver PIN to enter
     */
    public void enterDriverPIN(String driverPin) {
        LOGGER.log(Level.INFO, "Entering driver PIN: {0}", driverPin);
        
        // Wait until the element is visible and click it
        WebElement element = waitForElementToBeClickable(DRIVER_PIN_LOCATOR);
        element.click();
        
        // Enter the driver PIN
        enterText(driverPin);
        LOGGER.log(Level.INFO, "Driver PIN entered successfully");
    }
    
    /**
     * Click login button
     */
    public void clickLoginButton() {
        LOGGER.log(Level.INFO, "Clicking login button");
        
        // Try to use the @FindBy element first
        try {
            loginButton.click();
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click login button using @FindBy, trying direct find", e);
            WebElement button = waitForElementToBeClickable(LOGIN_BUTTON_LOCATOR);
            button.click();
        }
        
        LOGGER.log(Level.INFO, "Login button clicked");
    }
    
    /**
     * Login with driver credentials
     * @param driverNumber Driver number (optional, reads from config if null)
     * @param driverPin Driver PIN (optional, reads from config if null)
     */
    public void login(String driverNumber, String driverPin) {
        // If parameters are null, read from config
        String number = driverNumber;
        String pin = driverPin;
        
        if (number == null) {
            number = config.getProperty("default.driver.number", "11");
        }
        
        if (pin == null) {
            pin = config.getProperty("default.driver.pin", "11");
        }
        
        LOGGER.log(Level.INFO, "Performing login with driver number: {0}", number);
        enterDriverNumber(number);
        enterDriverPIN(pin);
        clickLoginButton();
        LOGGER.log(Level.INFO, "Login completed");
    }
    
    /**
     * Login with default driver credentials from config.properties
     */
    public void loginWithDefaultCredentials() {
        String driverNumber = config.getProperty("default.driver.number", "11");
        String driverPin = config.getProperty("default.driver.pin", "11");
        
        LOGGER.log(Level.INFO, "Performing login with default driver number: {0}", driverNumber);
        enterDriverNumber(driverNumber);
        enterDriverPIN(driverPin);
        clickLoginButton();
        LOGGER.log(Level.INFO, "Login completed with default credentials");
    }

        /**
     * Check if login page is displayed
     * @return true if login page is displayed, false otherwise
     */
    public boolean isLoginPageDisplayed() {
        try {
            waitForElementToBeVisible(LOGIN_BUTTON_LOCATOR);
            LOGGER.log(Level.INFO, "Login page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Login page is not displayed", e);
            return false;
        }
    }
}