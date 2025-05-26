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
 * Page object for the Setup screen
 */
public class SetupPage extends AndroidActions {
    private static final Logger LOGGER = Logger.getLogger(SetupPage.class.getName());
    
    // Element locators
    private static final By ADMIN_PIN_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AdminPINTextView");
    private static final By URI_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/ServerAddress_Text");
    private static final By PORT_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/Port_Text");
    private static final By ASSET_ID_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/AssetId_Text");
    private static final By CLEAR_BUTTON_LOCATOR = By.xpath("//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/ButtonTextButton\" and @text='CLR']");
    private static final By CONNECT_BUTTON_LOCATOR = By.id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/UpdateSettingsButton");
    
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/UpdateSettingsButton")
    private WebElement connectButton;
    
    private final int DEFAULT_WAIT_SECONDS = 30;

    public SetupPage(AndroidDriver driver) {
        super(driver);
        PageFactory.initElements(new AppiumFieldDecorator(driver), this);
    }
    
    /**
     * Enter admin PIN
     * @param adminPin PIN to enter
     */
    public void enterAdminPin(String adminPin) {
        LOGGER.log(Level.INFO, "Entering admin PIN: {0}", adminPin);
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(DEFAULT_WAIT_SECONDS));
        
        // Wait until the element is visible
        wait.until(ExpectedConditions.visibilityOfElementLocated(ADMIN_PIN_LOCATOR));
        
        // Enter the value of pin
        enterText(adminPin);
        LOGGER.log(Level.INFO, "Admin PIN entered successfully");
    }
    
    /**
     * Enter URI
     * @param uri URI to enter
     */
    public void enterURI(String uri) {
        LOGGER.log(Level.INFO, "Entering URI: {0}", uri);
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(DEFAULT_WAIT_SECONDS));
        
        // Wait until the element is visible
        WebElement element = wait.until(ExpectedConditions.visibilityOfElementLocated(URI_LOCATOR));
        
        element.click();
        clickClear();
        
        // Enter the URI
        enterText(uri);
        LOGGER.log(Level.INFO, "URI entered successfully");
    }
    
    /**
     * Enter port
     * @param port Port to enter
     */
    public void enterPort(String port) {
        LOGGER.log(Level.INFO, "Entering port: {0}", port);
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(DEFAULT_WAIT_SECONDS));
        
        // Wait until the element is visible
        WebElement element = wait.until(ExpectedConditions.visibilityOfElementLocated(PORT_LOCATOR));
        
        element.click();
        clickClear();
        
        // Enter the port
        enterText(port);
        LOGGER.log(Level.INFO, "Port entered successfully");
    }
    
    /**
     * Enter asset ID
     * @param assetId Asset ID to enter
     */
    public void enterAssetId(String assetId) {
        LOGGER.log(Level.INFO, "Entering asset ID: {0}", assetId);
        WebDriverWait wait = new WebDriverWait(driver, Duration.ofSeconds(DEFAULT_WAIT_SECONDS));
        
        // Wait until the element is visible
        WebElement element = wait.until(ExpectedConditions.visibilityOfElementLocated(ASSET_ID_LOCATOR));
        
        element.click();
        clickClear();
        
        // Enter the asset ID
        enterText(assetId);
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
        WebElement connectButton = driver.findElement(CONNECT_BUTTON_LOCATOR);
        connectButton.click();
        LOGGER.log(Level.INFO, "Connect button clicked");
    }
}
