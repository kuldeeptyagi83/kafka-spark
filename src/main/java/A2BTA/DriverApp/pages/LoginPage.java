package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;

import A2BTA.DriverApp.utils.AndroidActions;
import A2BTA.DriverApp.utils.DriverManager;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;

import A2BTA.DriverApp.utils.ConfigManager;

/**
 * Page object for the Login screen
 */
public class LoginPage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(LoginPage.class.getName());

    // Element locators using @FindBy annotations
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/DriverNumberTextView")
    private WebElement driverNumberElement;

    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/DriverPINTextView")
    private WebElement driverPinElement;

    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/LoginButton")
    private WebElement loginButton;

    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/CancelButton")
    private WebElement cancelButton;

    // Configuration manager
    private ConfigManager config;

    /**
     * Constructor
     */
    public LoginPage() {
        super();

        // Initialize configuration manager
        config = ConfigManager.getInstance();

        LOGGER.log(Level.INFO, "LoginPage initialized");
    }

    /**
     * Enter driver number
     *
     * @param driverNumber Driver number to enter
     * @return LoginPage instance for method chaining
     */
    public LoginPage enterDriverNumber(String driverNumber) {
        driverNumberElement.click();
        // Enter the driver number
        enterText(driverNumber);
        LOGGER.log(Level.INFO, "Driver number entered successfully");
        return this;
    }

    /**
     * Enter driver PIN
     *
     * @param driverPin Driver PIN to enter
     * @return LoginPage instance for method chaining
     */
    public LoginPage enterDriverPIN(String driverPin) {
        driverPinElement.click();
        // Enter the driver number
        enterText(driverPin);
        LOGGER.log(Level.INFO, "Driver pin entered successfully");
        return this;
    }

    /**
     * Click login button
     *
     * @return HomePage instance (navigation)
     */
    public HomePage clickLoginButton() {
        loginButton.click();
        LOGGER.log(Level.INFO, "Login button clicked successfully");
        return new HomePage();
    }

    /**
     * Click cancel button
     *
     * @return DisclaimerPage instance (navigation)
     */
    public DisclaimerPage clickCancelButton() {
        cancelButton.click();
        LOGGER.log(Level.INFO, "Cancel button clicked successfully");
        return new DisclaimerPage();
    }

    /**
     * Login with driver credentials
     *
     * @param driverNumber Driver number (optional, reads from config if null)
     * @param driverPin    Driver PIN (optional, reads from config if null)
     * @return HomePage instance (navigation)
     */
    public HomePage login(String driverNumber, String driverPin) {
        // If parameters are null, read from config
        String number = driverNumber;
        String pin = driverPin;

        if (number == null) {
            number = config.getProperty("default.driver.number", "11");
        }

        if (pin == null) {
            pin = config.getProperty("default.driver.pin", "11");
        }

        // Keep high-level business operation logging
        LOGGER.log(Level.INFO, "Performing login with driver number: {0}", number);

        // Method chaining for fluent interface
        return enterDriverNumber(number)
                .enterDriverPIN(pin)
                .clickLoginButton();
    }

    /**
     * Login with default driver credentials from config.properties
     *
     * @return HomePage instance (navigation)
     */
    public HomePage loginWithDefaultCredentials() {
        String driverNumber = config.getProperty("default.driver.number", "11");
        String driverPin = config.getProperty("default.driver.pin", "11");

        // Keep high-level business operation logging
        LOGGER.log(Level.INFO, "Performing login with default driver number: {0}", driverNumber);

        // Method chaining for fluent interface
        return login(driverNumber, driverPin);
    }

    /**
     * Check if login page is displayed
     *
     * @return true if login page is displayed, false otherwise
     */
    public boolean isLoginPageDisplayed() {
        try {
            boolean isDisplayed = isElementDisplayed(loginButton);
            if (!isDisplayed) {
                LOGGER.log(Level.WARNING, "Login page is not displayed");
                return false;
            }
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Login page is not displayed", e);
            return false;
        }
    }
}
