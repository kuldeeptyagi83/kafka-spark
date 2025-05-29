package A2BTA.DriverApp.utils;

import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.util.Properties;
import java.util.logging.Level;
import java.util.logging.Logger;

/**
 * Configuration manager to handle loading and accessing properties
 * from configuration files.
 */
public class ConfigManager {
    private static final Logger LOGGER = Logger.getLogger(ConfigManager.class.getName());
    private static final Properties properties = new Properties();
    private static ConfigManager instance;
    
    private ConfigManager() {
        loadProperties();
    }
    
    /**
     * Get singleton instance of ConfigManager
     * @return ConfigManager instance
     */
    public static synchronized ConfigManager getInstance() {
        if (instance == null) {
            instance = new ConfigManager();
        }
        return instance;
    }
    
    /**
     * Load properties from config.properties file
     */
    private void loadProperties() {
        try (InputStream input = getClass().getClassLoader().getResourceAsStream("config.properties")) {
            if (input == null) {
                LOGGER.log(Level.SEVERE, "Unable to find config.properties");
                return;
            }
            properties.load(input);
            LOGGER.log(Level.INFO, "Configuration properties loaded successfully");
        } catch (IOException ex) {
            LOGGER.log(Level.SEVERE, "Error loading properties file", ex);
        }
    }
    
    /**
     * Load properties from a specific file path
     * @param filePath Path to the properties file
     */
    public void loadPropertiesFromFile(String filePath) {
        try (FileInputStream input = new FileInputStream(filePath)) {
            properties.load(input);
            LOGGER.log(Level.INFO, "Properties loaded from: {0}", filePath);
        } catch (IOException ex) {
            LOGGER.log(Level.SEVERE, "Error loading properties from file: " + filePath, ex);
        }
    }
    
    /**
     * Get property value as String
     * @param key Property key
     * @return Property value or null if not found
     */
    public String getProperty(String key) {
        return properties.getProperty(key);
    }
    
    /**
     * Get property value as String with default value
     * @param key Property key
     * @param defaultValue Default value if property not found
     * @return Property value or defaultValue if not found
     */
    public String getProperty(String key, String defaultValue) {
        return properties.getProperty(key, defaultValue);
    }
    
    /**
     * Get property value as integer
     * @param key Property key
     * @param defaultValue Default value if property not found or not a valid integer
     * @return Property value as integer or defaultValue
     */
    public int getIntProperty(String key, int defaultValue) {
        String value = properties.getProperty(key);
        if (value == null) {
            return defaultValue;
        }
        
        try {
            return Integer.parseInt(value);
        } catch (NumberFormatException e) {
            LOGGER.log(Level.WARNING, "Invalid integer property: {0}", key);
            return defaultValue;
        }
    }
    
    /**
     * Get property value as boolean
     * @param key Property key
     * @param defaultValue Default value if property not found
     * @return Property value as boolean or defaultValue
     */
    public boolean getBooleanProperty(String key, boolean defaultValue) {
        String value = properties.getProperty(key);
        if (value == null) {
            return defaultValue;
        }
        return Boolean.parseBoolean(value);
    }
}
