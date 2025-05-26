package A2BTA.DriverApp.pages;

import java.time.Duration;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import A2BTA.DriverApp.utils.AndroidActions;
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
    
    private final int DEFAULT_WAIT_SECONDS = 30;
    
    public LoginPage(AndroidDriver driver) {
        super(driver);
        PageFactory.initElements(new AppiumFieldDecorator(driver), this);
    }
    
    /**
     * Enter driver number
     * @param driverNumber Driver number to enter
     */
    public void enterDriverNumber(String driverNumber) {
        LOGGER.log(Level.INFO, "Entering driver number: {0}", driverNumber);
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(DEFAULT_WAIT_SECONDS));
        
        // Wait until the element is visible
        WebElement element = wait.until(ExpectedConditions.visibilityOfElementLocated(DRIVER_NUMBER_LOCATOR));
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
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(DEFAULT_WAIT_SECONDS));
        
        // Wait until the element is visible
        WebElement element = wait.until(ExpectedConditions.visibilityOfElementLocated(DRIVER_PIN_LOCATOR));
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
            WebElement button = driver.findElement(LOGIN_BUTTON_LOCATOR);
            button.click();
        }
        
        LOGGER.log(Level.INFO, "Login button clicked");
    }
    
    /**
     * Login with driver credentials
     * @param driverNumber Driver number
     * @param driverPin Driver PIN
     */
    public void login(String driverNumber, String driverPin) {
        LOGGER.log(Level.INFO, "Performing login with driver number: {0}", driverNumber);
        enterDriverNumber(driverNumber);
        enterDriverPIN(driverPin);
        clickLoginButton();
        LOGGER.log(Level.INFO, "Login completed");
    }
    
    /**
     * Check if login page is displayed
     * @return true if login page is displayed, false otherwise
     */
    public boolean isLoginPageDisplayed() {
        try {
            WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(5));
            wait.until(ExpectedConditions.visibilityOfElementLocated(LOGIN_BUTTON_LOCATOR));
            LOGGER.log(Level.INFO, "Login page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Login page is not displayed", e);
            return false;
        }
    }
}
