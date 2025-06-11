package A2BTA.DriverApp.pages;

import java.util.logging.Level;
import java.util.logging.Logger;

import io.appium.java_client.pagefactory.AndroidFindBy;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.interactions.PointerInput;
import org.openqa.selenium.support.FindBy;

/**
 * Page object for the Home screen
 */
public class HomePage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(HomePage.class.getName());

    @AndroidFindBy(xpath = "//android.widget.Button[@resource-id=\"mtdata_taxi_tablet.mtdata_taxi_tablet:id/LogoffButton_LTR\"]")
    private WebElement logoffButton;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton")
    private WebElement confirmLogoffButton;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/StartMeter_Button_LTR")
    private WebElement startMeterButton;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton")
    private WebElement confirmStartMeterButton;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/DevicesButton")
    private WebElement devicesButton;

    @AndroidFindBy(accessibility = "location_svg : configured_connected")
    private WebElement navigateToDeviceButton;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/SettingsButton_LTR")
    private WebElement settingButton;

    @AndroidFindBy(xpath = "//android.widget.TextView[contains(@text, 'Are you sure you want to start the meter?')]")
    private WebElement areYouSureStartMeterText;

    @AndroidFindBy(xpath = "//android.widget.Button[@resource-id='mtdata_taxi_tablet.mtdata_taxi_tablet:id/Button1TextButton']")
    private WebElement areYouSureStartMeterButton;

    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/JobButton_Compact")
    private WebElement myTripsButton;


    public HomePage() {
        super();
        // Page elements are initialized in BasePage constructor
    }

    /**
     * Click logoff button
     */
    public void clickLogoffButton() {
        LOGGER.log(Level.INFO, "Clicking logoff button");

        try {
            waitForElementToBeClickable(logoffButton);
            logoffButton.click();
            LOGGER.log(Level.INFO, "Logoff button clicked");
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to click logoff button", e);
            throw e;
        }
    }

    /**
     * Click confirm logoff button
     */
    public void clickConfirmLogoffButton() {
        LOGGER.log(Level.INFO, "Clicking confirm logoff button");


        confirmLogoffButton.click();
        LOGGER.log(Level.INFO, "Confirm logoff button clicked");

    }

    /**
     * Click start meter button
     */
    public void clickStartMeterButton() {
        LOGGER.log(Level.INFO, "Clicking start meter button");

        startMeterButton.click();

        clickElementIfPresent(areYouSureStartMeterButton);
        LOGGER.log(Level.INFO, "Start meter button clicked");

    }

    public void clickMyTripsButton() {
        LOGGER.log(Level.INFO, "Clicking my trips  button");

        myTripsButton.click();

        LOGGER.log(Level.INFO, "my trips button clicked");

    }

    /**
     * Click setting button
     */
    public void clickSettingButton() {
        LOGGER.log(Level.INFO, "Clicking setting button");

        settingButton.click();
        LOGGER.log(Level.INFO, "Setting button clicked");

    }

    /**
     * Click confirm start meter button
     *
     * @param finger PointerInput for touch actions
     */
    public void clickConfirmStartMeterButton(PointerInput finger) {
        LOGGER.log(Level.INFO, "Clicking confirm start meter button");

        confirmStartMeterButton.click();
        LOGGER.log(Level.INFO, "Confirm start meter button clicked directly");

    }

    /**
     * Navigate to Devices page
     */
    public void navigateToDevices() {
        LOGGER.log(Level.INFO, "Navigating to Devices page");

        try {
            waitForElementToBeClickable(navigateToDeviceButton);
            navigateToDeviceButton.click();
            LOGGER.log(Level.INFO, "Devices button clicked");
            new DevicesPage();
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Failed to navigate to Devices page", e);
            throw e;
        }
    }

    /**
     * Check if home page is displayed
     * @return true if home page is displayed, false otherwise
     */
    public boolean isHomePageDisplayed() {
        try {
            waitForElement(myTripsButton);
            LOGGER.log(Level.INFO, "Home page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Home page is not displayed", e);
            return false;
        }
    }

}
