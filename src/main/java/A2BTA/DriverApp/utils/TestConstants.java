package A2BTA.DriverApp.utils;

/**
 * Centralized constants class for the Driver App Test Automation project.
 * This class provides a single source of truth for configuration values and constants
 * used throughout the test framework.
 */
public class TestConstants {
    private static final ConfigManager config = ConfigManager.getInstance();
    
    // Device configurations
    public static final String BLUETOOTH_TERMINAL_NAME = config.getProperty("bluetooth.terminal.name");
    
    // Driver credentials
    public static final String DEFAULT_DRIVER_NUMBER = config.getProperty("default.driver.number", "11");
    public static final String DEFAULT_DRIVER_PIN = config.getProperty("default.driver.pin", "11");
    public static final String DEFAULT_ADMIN_PIN = config.getProperty("default.admin.pin", "445566");
    
    // Setup configurations
    public static final String SETUP_URI = config.getProperty("setup.uri", "auv-tcs-001.13cabs.com.au");
    public static final String SETUP_PORT = config.getProperty("setup.port", "13162");
    public static final String SETUP_ASSET_ID = config.getProperty("setup.asset.id", "28041911");
    
    // App package
    public static final String APP_PACKAGE = config.getProperty("app.package");
    
    // Timeouts
    public static final int DEFAULT_TIMEOUT_SECONDS = config.getIntProperty("test.explicit.wait", 30);
    public static final int DEFAULT_POLLING_INTERVAL_MS = config.getIntProperty("test.polling.interval", 500);
    
    // Private constructor to prevent instantiation
    private TestConstants() {
        throw new AssertionError("Utility class should not be instantiated");
    }
}
