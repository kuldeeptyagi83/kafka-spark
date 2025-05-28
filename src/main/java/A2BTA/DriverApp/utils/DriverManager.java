package A2BTA.DriverApp.utils;

import java.time.Duration;

import io.appium.java_client.android.AndroidDriver;
import io.appium.java_client.android.options.UiAutomator2Options;

/**
 * Centralized driver management class using ThreadLocal for thread safety
 */
public class DriverManager {
    private static ThreadLocal<AndroidDriver> driver = new ThreadLocal<>();
    
    /**
     * Get the driver instance for the current thread
     * @return AndroidDriver instance
     */
    public static AndroidDriver getDriver() {
        return driver.get();
    }
    
    /**
     * Set the driver instance for the current thread
     * @param driverInstance AndroidDriver instance
     */
    public static void setDriver(AndroidDriver driverInstance) {
        driver.set(driverInstance);
    }
    
    /**
     * Initialize a new driver instance with the specified capabilities
     * @param platformName Platform name (e.g., "Android")
     * @param deviceName Device name
     * @param platformVersion Platform version
     * @param appPackage Application package
     * @param appActivity Application activity
     */
    public static void initializeDriver(String platformName, String deviceName, String platformVersion, 
                                        String appPackage, String appActivity) {
        UiAutomator2Options options = new UiAutomator2Options();
        options.setPlatformName(platformName);
        options.setDeviceName(deviceName);
        options.setPlatformVersion(platformVersion);
        options.setAppPackage(appPackage);
        options.setAppActivity(appActivity);
        options.setAutomationName("UiAutomator2");
        options.setCapability("noReset", false);
        options.setCapability("fullReset", false);
        options.setCapability("autoGrantPermissions", true);
        
        setDriver(new AndroidDriver(AppiumServerManager.getServiceUrl(), options));
        getDriver().manage().timeouts().implicitlyWait(Duration.ofSeconds(10));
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
