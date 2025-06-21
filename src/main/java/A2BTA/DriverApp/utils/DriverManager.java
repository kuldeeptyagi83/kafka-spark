package A2BTA.DriverApp.utils;

import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.android.options.UiAutomator2Options;

import java.time.Duration;

/**
 * Centralized driver management class using ThreadLocal for thread safety
 */
public class DriverManager {
    private static final ThreadLocal<AndroidDriver> driver = new ThreadLocal<>();
    private static final ConfigManager config = ConfigManager.getInstance();

    public static final boolean developmentMode = Boolean.parseBoolean(config.getProperty("development.mode", "false"));

    /**
     * Get the driver instance for the current thread
     *
     * @return AndroidDriver instance
     */
    public static AndroidDriver getDriver() {
        return driver.get();
    }

    /**
     * Set the driver instance for the current thread
     *
     * @param driverInstance AndroidDriver instance
     */
    public static void setDriver(AndroidDriver driverInstance) {
        driver.set(driverInstance);
    }

    /**
     * Initialize a new driver instance with the specified capabilities
     *
     * @param platformName    Platform name (e.g., "Android")
     * @param deviceName      Device name
     * @param platformVersion Platform version
     * @param appPackage      Application package
     * @param appActivity     Application activity
     */
    public static void initializeAndroidDriver(String platformName, String deviceName, String platformVersion,
                                               String appPackage, String appActivity) {
        UiAutomator2Options options = new UiAutomator2Options();
        options.setPlatformName(platformName);
        options.setDeviceName(deviceName);
        options.setPlatformVersion(platformVersion);
        options.setAppPackage(appPackage);
        options.setAppActivity(appActivity);
        options.setAutomationName("UiAutomator2");
        options.setCapability("noReset", false);  // Don't clear the app data, such as its cache
//        options.setCapability("fastReset", true);  // Faster alternative to fullReset when app is already installed
        // Changed fullReset to false as it requires an app capability (APK path), which we don't have
        options.setCapability("fullReset", false);  // Don't uninstall app before new session
        options.setCapability("autoGrantPermissions", true);
        // 🚀 Key capabilities for keyboard control - Not working as expected
        options.setCapability("hideKeyboard", true); // Enables Appium's Unicode keyboard
        options.setCapability("resetKeyboard", true);   // Resets to original keyboard after test

        // To avoid connection timeout or socket hang up issues
        options.setCapability("newCommandTimeout", 120); // 2 minutes
        options.setCapability("uiautomator2ServerLaunchTimeout", 60000); // 60 seconds
        options.setCapability("adbExecTimeout", 60000); // 60 seconds


        setDriver(new AndroidDriver(AppiumServerManager.getServiceUrl(), options));

        // Read implicit wait value from config.properties
        int implicitWaitSeconds = config.getIntProperty("test.implicit.wait", 10);
        getDriver().manage().timeouts().implicitlyWait(Duration.ofSeconds(implicitWaitSeconds));
    }

    /**
     * Quit the driver instance for the current thread
     */
    public static void quitDriver() {
        if (getDriver() != null) {
            getDriver().quit();
        }
    }
}
