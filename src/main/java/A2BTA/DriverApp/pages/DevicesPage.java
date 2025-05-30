package A2BTA.DriverApp.pages;

import java.time.Duration;
import java.util.logging.Level;
import java.util.logging.Logger;

import A2BTA.DriverApp.utils.AndroidActions;
import A2BTA.DriverApp.utils.DriverManager;
import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.support.PageFactory;
import org.openqa.selenium.support.ui.ExpectedConditions;
import org.openqa.selenium.support.ui.WebDriverWait;

import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

public class DevicesPage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(DevicesPage.class.getName());
	
    // Page title
    @FindBy(xpath = "//android.widget.TextView[@text='Devices']")
    private WebElement devicesPageTitle;
    
    // Back button
    @FindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Close_Button_Left")
    private WebElement backButton;
    
    // Shadow Meter row elements
    @FindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']")
    private WebElement shadowMeterDevice;
    
    @FindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Disconnected_TextView']")
    private WebElement shadowMeterDisconnectedStatus;
    
    @FindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='A920Pro-1850480451']")
    private WebElement shadowMeterBluetoothAddress;
    
    @FindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/ConnectButton']")
    private WebElement shadowMeterConnectButton;

    // Bluetooth/USB dropdown for Shadow Meter
    @FindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceAddress_Spinner']")
    private WebElement shadowMeterBluetoothDropdown;

    // A920Pro-1850480451 option in dropdown
    @FindBy(xpath = "//android.widget.TextView[@text='A920Pro-1850480451']")
    private WebElement terminalOption;
        
    public DevicesPage() {
        // Call the BasePage constructor which will initialize driver, wait, and finger from AndroidActions
        super();
        // Page elements are initialized in BasePage constructor
    }
    
    /**
     * Check if Devices page is displayed
     * @return true if Devices page is displayed, false otherwise
     */
    public boolean isDevicesPageDisplayed() {
        try {
            waitForElement(devicesPageTitle);
            LOGGER.log(Level.INFO, "Devices page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Devices page is not displayed", e);
            return false;
        }
    }
    
    /**
     * Click Back button
     */
    public void clickBackButton() {
        LOGGER.log(Level.INFO, "Clicking Back button");
        waitForElement(backButton);
        backButton.click();
        LOGGER.log(Level.INFO, "Back button clicked");
    }
    
    /**
     * Check if Shadow Meter is displayed in the devices list
     * @return true if Shadow Meter is displayed, false otherwise
     */
    public boolean isShadowMeterDisplayed() {
        try {
            waitForElement(shadowMeterDevice);
            LOGGER.log(Level.INFO, "Shadow Meter is displayed in the devices list");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Shadow Meter is not displayed in the devices list", e);
            return false;
        }
    }
    
    /**
     * Check if Shadow Meter status is Disconnected
     * @return true if Shadow Meter status is Disconnected, false otherwise
     */
    public boolean isShadowMeterDisconnected() {
        try {
            waitForElement(shadowMeterDisconnectedStatus);
            LOGGER.log(Level.INFO, "Shadow Meter status is Disconnected");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Shadow Meter status is not Disconnected", e);
            return false;
        }
    }
    
    /**
     * Check if Shadow Meter Bluetooth address matches expected value
     * @param expectedAddress Expected Bluetooth address
     * @return true if Bluetooth address matches, false otherwise
     */
    public boolean isShadowMeterBluetoothAddressMatching(String expectedAddress) {
        try {
            By addressLocator = By.xpath("//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and contains(@text, '" + expectedAddress + "')]");
            WebElement addressElement = driver.findElement(addressLocator);
            String actualAddress = addressElement.getText();
            LOGGER.log(Level.INFO, "Shadow Meter Bluetooth address: {0}", actualAddress);
            return actualAddress.contains(expectedAddress);
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to verify Shadow Meter Bluetooth address", e);
            return false;
        }
    }
    
    /**
     * Get Shadow Meter Bluetooth address
     * @return Bluetooth address of Shadow Meter
     */
    public String getShadowMeterBluetoothAddress() {
        try {
            By addressLocator = By.xpath("//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView']");
            WebElement addressElement = driver.findElement(addressLocator);
            String address = addressElement.getText();
            LOGGER.log(Level.INFO, "Shadow Meter Bluetooth address: {0}", address);
            return address;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to get Shadow Meter Bluetooth address", e);
            return "";
        }
    }
    
    /**
     * Check if Shadow Meter Connect button is displayed
     * @return true if Connect button is displayed, false otherwise
     */
    public boolean isShadowMeterConnectButtonDisplayed() {
        try {
            waitForElement(shadowMeterConnectButton);
            LOGGER.log(Level.INFO, "Shadow Meter Connect button is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Shadow Meter Connect button is not displayed", e);
            return false;
        }
    }
    
    /**
     * Click on Shadow Meter Connect button
     */
    public void clickShadowMeterConnectButton() {
        LOGGER.log(Level.INFO, "Clicking Shadow Meter Connect button");
        waitForElement(shadowMeterConnectButton);
        shadowMeterConnectButton.click();
        LOGGER.log(Level.INFO, "Shadow Meter Connect button clicked");
    }
    
    /**
     * Click on Shadow Meter Bluetooth dropdown
     */
    public void clickShadowMeterBluetoothDropdown() {
        LOGGER.log(Level.INFO, "Clicking Shadow Meter Bluetooth dropdown");
        try {
            waitForElement(shadowMeterBluetoothDropdown);
            shadowMeterBluetoothDropdown.click();
            LOGGER.log(Level.INFO, "Shadow Meter Bluetooth dropdown clicked");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click Shadow Meter Bluetooth dropdown", e);
            throw e;
        }
    }
    
    /**
     * Select USB option from dropdown
     */
    public void selectTerminalOption() {
        LOGGER.log(Level.INFO, "Selecting USB option from dropdown");
        try {
            waitForElement(terminalOption);
            terminalOption.click();
            LOGGER.log(Level.INFO, "USB option selected");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to select USB option", e);
            throw e;
        }
    }
    
    /**
     * Click Bluetooth dropdown and select USB for Shadow Meter
     */
    public void selectTerminalForShadowMeter() {
        LOGGER.log(Level.INFO, "Selecting USB for Shadow Meter");
        
        // Find the Shadow Meter row
        By shadowMeterLocator = By.xpath("//android.widget.TextView[@text='Shadow Meter']");
        WebElement shadowMeterElement = driver.findElement(shadowMeterLocator);
        
        // Get the parent row
        WebElement parentRow = (WebElement) driver.executeScript("return arguments[0].parentElement.parentElement.parentElement", shadowMeterElement);
        
        // Find the Bluetooth dropdown within the row
        By dropdownLocator = By.xpath(".//android.widget.Spinner[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceAddress_Spinner']");
        WebElement dropdownElement = parentRow.findElement(dropdownLocator);
        
        // Click the dropdown
        dropdownElement.click();
        LOGGER.log(Level.INFO, "Clicked Bluetooth dropdown for Shadow Meter");
        
        // Wait for dropdown options to appear and select terminal
        try {
            By usbOptionLocator = By.xpath("//android.widget.TextView[@text='A920Pro-1850480451']");
            WebElement usbElement = waitForElementByLocator(usbOptionLocator);
            usbElement.click();
            LOGGER.log(Level.INFO, "Selected USB option for Shadow Meter");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to select USB option", e);
            throw e;
        }
    }
    
    /**
     * Verify Shadow Meter row details
     * @param expectedBluetoothAddress Expected Bluetooth address
     * @return true if all details match expectations, false otherwise
     */
    public boolean verifyShadowMeterRowDetails(String expectedBluetoothAddress) {
        boolean isDisplayed = isShadowMeterDisplayed();
        boolean isDisconnected = isShadowMeterDisconnected();
        boolean isBluetoothAddressMatching = isShadowMeterBluetoothAddressMatching(expectedBluetoothAddress);
        boolean isConnectButtonDisplayed = isShadowMeterConnectButtonDisplayed();
        
        LOGGER.log(Level.INFO, "Shadow Meter verification results: " +
                "Displayed: {0}, Disconnected: {1}, Bluetooth Address matches: {2}, Connect button displayed: {3}",
                new Object[]{isDisplayed, isDisconnected, isBluetoothAddressMatching, isConnectButtonDisplayed});
        
        return isDisplayed && isDisconnected && isBluetoothAddressMatching && isConnectButtonDisplayed;
    }
    
    /**
     * Find Shadow Meter row by device name, status, and Bluetooth address
     * @param deviceName Device name to find
     * @param status Status to find
     * @param bluetoothAddress Bluetooth address to find
     * @return true if row is found with all matching criteria, false otherwise
     */
    public boolean findDeviceRowByDetails(String deviceName, String status, String bluetoothAddress) {
        try {
            // Find the device name
            By deviceNameLocator = By.xpath("//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='" + deviceName + "']");
            WebElement deviceNameElement = driver.findElement(deviceNameLocator);
            
            // Get the parent RelativeLayout
            WebElement parentRow = (WebElement) driver.executeScript("return arguments[0].parentElement.parentElement.parentElement", deviceNameElement);
            
            // Find status within the same row
            By statusLocator = By.xpath(".//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Disconnected_TextView' and @text='" + status + "']");
            WebElement statusElement = parentRow.findElement(statusLocator);
            
            // Find Bluetooth address within the same row
            By addressLocator = By.xpath(".//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and contains(@text, '" + bluetoothAddress + "')]");
            WebElement addressElement = parentRow.findElement(addressLocator);
            
            // Find Connect button within the same row
            By connectButtonLocator = By.xpath(".//android.widget.Button[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/ConnectButton']");
            WebElement connectButtonElement = parentRow.findElement(connectButtonLocator);
            
            LOGGER.log(Level.INFO, "Found device row with name: {0}, status: {1}, address: {2}", 
                    new Object[]{deviceName, status, bluetoothAddress});
            
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to find device row with specified details", e);
            return false;
        }
    }
    
    /**
     * Click Connect button for a specific device
     * @param deviceName Device name to connect
     * @return true if Connect button was clicked successfully, false otherwise
     */
    public boolean clickConnectForDevice(String deviceName) {
        try {
            // Find the device name
            By deviceNameLocator = By.xpath("//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='" + deviceName + "']");
            WebElement deviceNameElement = driver.findElement(deviceNameLocator);
            
            // Get the parent RelativeLayout
            WebElement parentRow = (WebElement) driver.executeScript("return arguments[0].parentElement.parentElement.parentElement", deviceNameElement);
            
            // Find Connect button within the same row
            By connectButtonLocator = By.xpath(".//android.widget.Button[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/ConnectButton']");
            WebElement connectButtonElement = parentRow.findElement(connectButtonLocator);
            
            // Click the Connect button
            connectButtonElement.click();
            
            LOGGER.log(Level.INFO, "Clicked Connect button for device: {0}", deviceName);
            
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click Connect button for device: " + deviceName, e);
            return false;
        }
    }
}
