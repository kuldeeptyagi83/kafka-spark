package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;

import A2BTA.DriverApp.utils.DriverManager;
import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;

import A2BTA.DriverApp.utils.AndroidActions;
import A2BTA.DriverApp.utils.ConfigManager;
import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

import static org.testng.Assert.assertTrue;

/**
 * Page object for the Setup screen
 */
public class SetupPage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(SetupPage.class.getName());
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/AdminPINTextView")
    private WebElement adminPinTextView;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/ServerAddress_Text")
    private WebElement uriText;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Port_Text")
    private WebElement portText;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/AssetId_Text")
    private WebElement assetIdText;
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/UpdateSettingsButton")
    private WebElement connectButton;
    
    @FindBy(xpath = "//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/ButtonTextButton\" and @text='CLR']")
    private WebElement clearButton;

    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/SetupButton")
    private WebElement settingButton;

    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView")
    private WebElement title;

    // Enter PIN to modify connection settings element
    @FindBy(xpath = "//android.widget.TextView[contains(@text, 'Enter PIN to modify connection settings')]")
    private WebElement connectionSettingPinTitle;



    
    // Configuration manager
    private final ConfigManager config;
    
    public SetupPage() {
        super();
        // Page elements are initialized in BasePage constructor
        
        // Initialize configuration manager
        config = ConfigManager.getInstance();
    }

    /**
     * Setup app for testing
     */
    public void enterUriPortAndAssett() {
        LOGGER.log(Level.INFO, "Setting up app with connection details");

        // Setup with default values from config.properties
        setupWithDefaultValues();
    }

    /**
     * Enter admin PIN
     * @param adminPin PIN to enter (optional, reads from config if null)
     */
    public void enterAdminPinOnSetup(String adminPin) {
        String pin = adminPin;
        
        if (pin == null) {
            pin = config.getProperty("default.admin.pin", "445566");
        }
        
        LOGGER.log(Level.INFO, "Entering admin PIN: {0}", pin);
        
        // Wait until the element is visible
//        waitForElement(adminPinTextView);
        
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
//        waitForElement(uriText);
        
        uriText.click();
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
//        waitForElement(portText);
        
        portText.click();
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
//        waitForElement(assetIdText);
        
        assetIdText.click();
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
        clearButton.click();
        LOGGER.log(Level.INFO, "Clear button clicked");
    }
    
    /**
     * Click connect button
     */
    public void clickConnect() {
        LOGGER.log(Level.INFO, "Clicking connect button");
        connectButton.click();
        LOGGER.log(Level.INFO, "Connect button clicked");
    }

    /**
     * Click setting button
     */
    public void clickSettingOnDispatchSystem() {
        LOGGER.log(Level.INFO, "Clicking setting button");
        settingButton.click();
        LOGGER.log(Level.INFO, "setting button clicked");
    }
    
    /**
     * Setup with default values from config.properties
     */
    public void setupWithDefaultValues() {
        LOGGER.log(Level.INFO, "Setting up with default values from config.properties");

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
    public boolean isSetupPageDisplayedForURI() {
        try {
            waitForElement(title);
            LOGGER.log(Level.INFO, "Setup page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Setup page is not displayed", e);
            return false;
        }
    }

    /**
     * Check if setup page is displayed
     * @return true if setup page is displayed, false otherwise
     */
    public boolean isSetupPageDisplayedForAdminPin() {
        try {
            waitForElement(connectionSettingPinTitle);
            LOGGER.log(Level.INFO, "Setup page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Setup page is not displayed", e);
            return false;
        }
    }
}
