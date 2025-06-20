package A2BTA.DriverApp.pages;

import io.appium.java_client.AppiumBy;
import io.appium.java_client.pagefactory.AndroidFindBy;
import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;

import java.util.logging.Level;
import java.util.logging.Logger;

public class DevicesPage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(DevicesPage.class.getName());

    // Page title
    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Devices']")
    private WebElement devicesPageTitle;

    // Back button
    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Close_Button_Left")
    private WebElement backButton;

    // Shadow Meter row elements
    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']")
    private WebElement shadowMeterDevice;

    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Disconnected_TextView']")
    private WebElement shadowMeterDisconnectedStatus;

    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Connected_TextView']")
    private WebElement shadowMeterConnectedStatus;

    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/ConnectButton']")
    private WebElement shadowMeterConnectButton;

    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DisconnectButton']")
    private WebElement shadowMeterDisconnectButton;

    // Bluetooth/terminal dropdown for Shadow Meter
    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Shadow Meter']/../..//*[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceAddress_Spinner']")
    private WebElement shadowMeterBluetoothDropdown;

    // Unable to connect Shadow Meter
    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Unable to connect Shadow Meter')]")
    private WebElement shadowMeterUnableText;

    @AndroidFindBy(xpath = "//android.widget.Button[contains(@text, 'Acknowledge')]")
    private WebElement acknowledgeButton;

    public DevicesPage() {
        // Call the BasePage constructor which will initialize driver, wait, and finger from AndroidActions
        super();
        // Page elements are initialized in BasePage constructor
    }

    /**
     * Check if Devices page is displayed
     *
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
     *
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


    public boolean isShadowMeterConnected() {
        try {
            waitForElement(shadowMeterConnectedStatus);
            LOGGER.log(Level.INFO, "Shadow Meter status is Connected");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Shadow Meter status is not Disconnected", e);
            if (isElementDisplayed(shadowMeterUnableText)) {
                acknowledgeButton.click();
                return false;
            }
            return false;
        }
    }

    public void clickConnectForShadowMeter() {
        // Click the Connect button
        connectToDeviceByName("Shadow Meter");
        LOGGER.log(Level.INFO, "Clicked Connect button for shadow meter");
    }
    
    /**
     * Ensure Shadow Meter is connected
     * Checks if Shadow Meter is connected, and if not, connects it
     * 
     * @param bluetoothAddress The Bluetooth address to use for connection
     * @return true if Shadow Meter is connected (either already or after connecting), false otherwise
     */
    public boolean ensureShadowMeterIsConnected(String bluetoothAddress) {
        LOGGER.log(Level.INFO, "Ensuring Shadow Meter is connected");
        
        try {
            // Check if Shadow Meter is already connected
            if (isShadowMeterConnected()) {
                LOGGER.log(Level.INFO, "Shadow Meter is already connected");
                return true;
            }
            
            // Shadow Meter is not connected, so connect it
            LOGGER.log(Level.INFO, "Shadow Meter is not connected, connecting now");
            
            // Select the terminal for Shadow Meter
            selectTerminalForShadowMeter("Shadow Meter", bluetoothAddress);
            
            // Click connect button
            clickConnectForShadowMeter();
            
            // Verify connection was successful
            boolean connected = isShadowMeterConnected();
            if (connected) {
                LOGGER.log(Level.INFO, "Successfully connected Shadow Meter");
            } else {
                LOGGER.log(Level.WARNING, "Failed to connect Shadow Meter");
            }
            
            return connected;
        } catch (Exception e) {
            LOGGER.log(Level.SEVERE, "Error ensuring Shadow Meter is connected", e);
            return false;
        }
    }

    /**
     * Check if Shadow Meter status is Disconnected
     *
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
     * Find and click a button associated with a specific device name
     * Uses parent-child relationship in XPath
     *
     * @param deviceName The name of the device to connect to
     */
    public void connectToDeviceByName(String deviceName) {
        LOGGER.log(Level.INFO, "Attempting to connect to device: {0}", deviceName);

        try {
            // Combined XPath using parent-child relationship
            String xpath = String.format(
                    "//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='%s']"
                            + "/parent::*/parent::*"  // Navigate up to common ancestor
                            + "//android.widget.Button[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/ConnectButton']",
                    deviceName);

            WebElement connectButton = driver.findElement(By.xpath(xpath));
            waitForElementToBeClickable(connectButton);
            connectButton.click();
            LOGGER.log(Level.INFO, "Successfully clicked connect button for device: {0}", deviceName);
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to connect to device: " + deviceName, e);
        }
    }

    /**
     * Find Shadow Meter row by device name, status, and Bluetooth address
     *
     * @param deviceName       Device name to find
     * @param status           Status to find
     * @param bluetoothAddress Bluetooth address to find
     * @return true if row is found with all matching criteria, false otherwise
     */
    public boolean findDeviceRowByDetails(String deviceName, String status, String bluetoothAddress) {
        try {
            String deviceRowXPath = String.format(
                    "//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='%s']"
                            + "/parent::*/parent::*",
                    deviceName);
            WebElement deviceRow = driver.findElement(By.xpath(deviceRowXPath));

            // Find status within the same row
            By statusLocator = By.xpath(".//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Connected_TextView' and @text='" + status + "']");
            WebElement statusElement = deviceRow.findElement(statusLocator);

            // Find Bluetooth address within the same row
            By addressLocator = By.xpath(".//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and contains(@text, '" + bluetoothAddress + "')]");
            WebElement addressElement = deviceRow.findElement(addressLocator);

            // Find Connect button within the same row
            By connectButtonLocator = By.xpath(".//android.widget.Button[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DisconnectButton']");
            WebElement connectButtonElement = deviceRow.findElement(connectButtonLocator);

            LOGGER.log(Level.INFO, "Found device row with name: {0}, status: {1}, address: {2}",
                    new Object[]{deviceName, status, bluetoothAddress});

            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to find device row with specified details", e);
            return false;
        }
    }


    /**
     * Click Bluetooth dropdown and select option for Shadow Meter
     */
    public void selectTerminalForShadowMeter(String deviceName, String bluetoothAddress) {
        LOGGER.log(Level.INFO, "Selecting terminal for Shadow Meter");

        try {
            // Find the Shadow Meter row using XPath ancestor
            String deviceRowXPath = String.format(
                    "//android.widget.TextView[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceName_TextView' and @text='%s']"
                            + "/parent::*/parent::*",
                    deviceName);
            WebElement shadowMeterRow = waitForElementByLocator(By.xpath(deviceRowXPath));

            // Find the Bluetooth dropdown within the row
            WebElement dropdownElement = shadowMeterRow.findElement(
                    By.xpath(".//android.widget.Spinner[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/DeviceAddress_Spinner']")
            );

            // Click the dropdown
            dropdownElement.click();
            LOGGER.log(Level.INFO, "Clicked Bluetooth dropdown for Shadow Meter");

            // Wait for dropdown options to appear and select terminal
            // Using UIAutomator selector for better performance and reliability
            By terminalOptionLocator = AppiumBy.androidUIAutomator(
                    "new UiSelector().text(\"" + bluetoothAddress + "\")"
            );
            WebElement terminalElement = waitForElementByLocator(terminalOptionLocator);
            terminalElement.click();
            LOGGER.log(Level.INFO, "Selected bluetooth option for Shadow Meter");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to select bluetooth option", e);
            throw e;
        }
    }


}
