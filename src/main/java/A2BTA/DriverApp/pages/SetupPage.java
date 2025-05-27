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
 * Page object for the Setup screen
 */
public class SetupPage extends AndroidActions {
    private static final Logger LOGGER = Logger.getLogger(SetupPage.class.getName());
    
    // Element locators
    private static final By ADMIN_PIN_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AdminPINTextView");
    private static final By URI_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/ServerAddress_Text");
    private static final By PORT_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Port_Text");
    private static final By ASSET_ID_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AssetId_Text");
    private static final By CONNECT_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/UpdateSettingsButton");
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/UpdateSettingsButton")
    private WebElement connectButton;
    
    // Configuration manager
    private ConfigManager config;
    
    public SetupPage(AndroidDriver driver) {
        super(driver);
        PageFactory.initElements(new AppiumFieldDecorator(driver), this);
        
        // Initialize configuration manager
        config = ConfigManager.getInstance();
    }
    
    /**
     * Enter admin PIN
     * @param adminPin PIN to enter (optional, reads from config if null)
     */
    public void enterAdminPin(String adminPin) {
        String pin = adminPin;
        
        if (pin == null) {
            pin = config.getProperty("default.admin.pin", "445566");
        }
        
        LOGGER.log(Level.INFO, "Entering admin PIN: {0}", pin);
        
        // Wait until the element is visible
        waitForElementToBeVisible(ADMIN_PIN_LOCATOR);
        
        // Enter the value of pin
        enterText(pin);
        LOGGER.log(Level.INFO, "Admin PIN entered successfully");
    }
    
    /**
     * Enter URI
     * @param uri URI to enter (optional, reads from config if null)
     */
    public void enterURI(String uri) {
        String serverUri = uri;
        
        if (serverUri == null) {
            serverUri = config.getProperty("setup.uri", "auv-tcs-001.13cabs.com.au");
        }
        
        // Wait until the element is visible
        WebElement element = waitForElementToBeVisible(URI_LOCATOR);
        
        element.click();
        clickClear();
        
        // Enter the URI
        enterText(serverUri);
        LOGGER.log(Level.INFO, "URI entered successfully");
    }
    
    /**
     * Enter port
     * @param port Port to enter (optional, reads from config if null)
     */
    public void enterPort(String port) {
        String serverPort = port;
        
        if (serverPort == null) {
            serverPort = config.getProperty("setup.port", "13162");
        }
        
        LOGGER.log(Level.INFO, "Entering port: {0}", serverPort);
        
        // Wait until the element is visible
        WebElement element = waitForElementToBeVisible(PORT_LOCATOR);
        
        element.click();
        clickClear();
        
        // Enter the port
        enterText(serverPort);
        LOGGER.log(Level.INFO, "Port entered successfully");
    }
    
    /**
     * Enter asset ID
     * @param assetId Asset ID to enter (optional, reads from config if null)
     */
    public void enterAssetId(String assetId) {
        String id = assetId;
        
        if (id == null) {
            id = config.getProperty("setup.asset.id", "28041911");
        }
        
        LOGGER.log(Level.INFO, "Entering asset ID: {0}", id);
        
        // Wait until the element is visible
        WebElement element = waitForElementToBeVisible(ASSET_ID_LOCATOR);
        
        element.click();
        clickClear();
        
        // Enter the asset ID
        enterText(id);
        LOGGER.log(Level.INFO, "Asset ID entered successfully");
    }
    
    /**
     * Click clear button
     */
    public void clickClear() {
        LOGGER.log(Level.INFO, "Clicking clear button");
        WebElement clearButton = driver.findElement(CLEAR_BUTTON_LOCATOR);
        clearButton.click();
        LOGGER.log(Level.INFO, "Clear button clicked");
    }
    
    /**
     * Click connect button
     */
    public void clickConnect() {
        LOGGER.log(Level.INFO, "Clicking connect button");
        WebElement connectButton = waitForElementToBeClickable(CONNECT_BUTTON_LOCATOR);
        connectButton.click();
        LOGGER.log(Level.INFO, "Connect button clicked");
    }
    
    /**
     * Setup with default values from config.properties
     */
    public void setupWithDefaultValues() {
        LOGGER.log(Level.INFO, "Setting up with default values from config.properties");
        
        // Enter admin PIN
        enterAdminPin(null);
        
        // Enter URI
        enterURI(null);
        
        // Enter port
        enterPort(null);
        
        // Enter asset ID
        enterAssetId(null);
        
        // Click connect
        clickConnect();
        
        LOGGER.log(Level.INFO, "Setup completed with default values");
    }
    
    /**
     * Check if setup page is displayed
     * @return true if setup page is displayed, false otherwise
     */
    public boolean isSetupPageDisplayed() {
        try {
            waitForElementToBeVisible(ADMIN_PIN_LOCATOR);
            LOGGER.log(Level.INFO, "Setup page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Setup page is not displayed", e);
            return false;
        }
    }
}
