package A2BTA.DriverApp.pages;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.logging.Level;
import java.util.logging.Logger;
import java.util.regex.Pattern;

import io.appium.java_client.pagefactory.AndroidFindBy;
import org.openqa.selenium.By;
import org.openqa.selenium.WebElement;

/**
 * Page object for the Modules screen
 */
public class ModulesPage extends BasePage {
    private static final Logger LOGGER = Logger.getLogger(ModulesPage.class.getName());
    
    // Check module tab displayed
    @SuppressWarnings("unused") // Field is implicitly written by PageFactory
    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Config Module']")
    private WebElement modulesColumnTitle;
    
    // Table headers
    @SuppressWarnings("unused") // Field is implicitly written by PageFactory
    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Config Module']")
    private WebElement configModuleHeader;
    
    @SuppressWarnings("unused") // Field is implicitly written by PageFactory
    @AndroidFindBy(xpath = "//android.widget.TextView[@text='Version']")
    private WebElement versionHeader;

    @SuppressWarnings("unused") // Field is implicitly written by PageFactory
    @AndroidFindBy(id = "mtdata_taxi_tablet.mtdata_taxi_tablet:id/ShowModulesSettingsButton")
    private WebElement modulesButton;

    
    // Pattern to match fraction format (e.g., "123 / 456")
    private static final Pattern FRACTION_PATTERN = Pattern.compile("\\d+\\s*/\\s*\\d+");
    
    // Pattern to match decimal format (e.g., "1.2" or "3.45")
    private static final Pattern DECIMAL_PATTERN = Pattern.compile("\\d+\\.\\d+");
    
    public ModulesPage() {
        super();
        // Page elements are initialized in BasePage constructor
    }
    
    /**
     * Click on the Modules button to navigate to the Modules page
     */
    public void clickModulesButton() {
        LOGGER.log(Level.INFO, "Clicking Modules button");
        modulesButton.click();
        LOGGER.log(Level.INFO, "Modules button clicked");
    }
    
    /**
     * Check if Modules page is displayed
     * @return true if Modules page is displayed, false otherwise
     */
    public boolean isModulesPageDisplayed() {
        try {
            waitForElement(modulesColumnTitle);
            LOGGER.log(Level.INFO, "Modules page is displayed");
            return true;
        } catch (Exception e) {
            LOGGER.log(Level.WARNING, "Modules page is not displayed", e);
            return false;
        }
    }
    
    /**
     * Get all module rows from the table
     * @return List of WebElements representing module rows
     */
    private List<WebElement> getModuleRows() {
        // Find all rows in the table (excluding header row)
        List<WebElement> rows = driver.findElements(By.xpath(
                "//android.widget.TextView[@text='Config Module']/ancestor::android.view.ViewGroup/following-sibling::android.view.ViewGroup"));
        LOGGER.log(Level.INFO, "Found {0} module rows", rows.size());
        return rows;
    }
    
    /**
     * Get module name and version for each row
     * @return Map of module names to their versions
     */
    public Map<String, String> getModuleVersions() {
        Map<String, String> moduleVersions = new HashMap<>();
        List<WebElement> rows = getModuleRows();
        
        for (WebElement row : rows) {
            try {
                WebElement moduleNameElement = row.findElement(By.xpath(".//android.widget.TextView[1]"));
                WebElement versionElement = row.findElement(By.xpath(".//android.widget.TextView[2]"));
                
                String moduleName = moduleNameElement.getText();
                String version = versionElement.getText();
                
                moduleVersions.put(moduleName, version);
                LOGGER.log(Level.FINE, "Module: {0}, Version: {1}", new Object[]{moduleName, version});
            } catch (Exception e) {
                LOGGER.log(Level.WARNING, "Failed to extract module information from row", e);
            }
        }
        
        return moduleVersions;
    }
    
    /**
     * Check if a version string is in fraction format (e.g., "123 / 456")
     * @param version Version string to check
     * @return true if version is in fraction format, false otherwise
     */
    private boolean isVersionInFractionFormat(String version) {
        return FRACTION_PATTERN.matcher(version).matches();
    }
    
    /**
     * Check if a version string is in decimal format (e.g., "1.2" or "3.45")
     * @param version Version string to check
     * @return true if version is in decimal format, false otherwise
     */
    private boolean isVersionInDecimalFormat(String version) {
        return DECIMAL_PATTERN.matcher(version).matches();
    }
    
    /**
     * Verify all modules are loaded and none of the versions are in fraction or decimal format
     * @return List of modules that are not fully loaded or have fraction/decimal versions
     */
    public List<String> verifyAllModulesLoaded() {
        LOGGER.log(Level.INFO, "Verifying all modules are loaded and no versions are in fraction or decimal format");
        Map<String, String> moduleVersions = getModuleVersions();
        List<String> problemModules = new ArrayList<>();
        
        for (Map.Entry<String, String> entry : moduleVersions.entrySet()) {
            String moduleName = entry.getKey();
            String version = entry.getValue();
            
            // Check if version is in fraction format
            if (isVersionInFractionFormat(version)) {
                String message = String.format("Module '%s' has version in fraction format: %s", moduleName, version);
                LOGGER.log(Level.WARNING, message);
                problemModules.add(message);
            }
            // Check if version is in decimal format
            else if (isVersionInDecimalFormat(version)) {
                String message = String.format("Module '%s' has version in decimal format: %s", moduleName, version);
                LOGGER.log(Level.WARNING, message);
                problemModules.add(message);
            }
            // Check if version is "0" which might indicate not loaded
            else if ("0".equals(version.trim())) {
                String message = String.format("Module '%s' may not be loaded, version is 0", moduleName);
                LOGGER.log(Level.WARNING, message);
                problemModules.add(message);
            }
        }
        
        if (problemModules.isEmpty()) {
            LOGGER.log(Level.INFO, "All modules are properly loaded with whole number versions (no fractions or decimals)");
        } else {
            LOGGER.log(Level.WARNING, "Found {0} modules with loading issues", problemModules.size());
        }
        
        return problemModules;
    }
    
    /**
     * Verify all modules are loaded and none of the versions are in fraction or decimal format
     * @return true if all modules are properly loaded with whole number versions, false otherwise
     */
    public boolean areAllModulesProperlyLoaded() {
        return verifyAllModulesLoaded().isEmpty();
    }
    
    /**
     * Wait for all modules to be loaded (no fraction or decimal versions)
     * @param timeoutSeconds Maximum time to wait in seconds
     * @return true if all modules are properly loaded with whole number versions within timeout, false otherwise
     */
    public boolean waitForAllModulesToLoad(int timeoutSeconds) {
        LOGGER.log(Level.INFO, "Waiting up to {0} seconds for all modules to load", timeoutSeconds);
        
        long startTime = System.currentTimeMillis();
        long endTime = startTime + (timeoutSeconds * 1000);
        
        while (System.currentTimeMillis() < endTime) {
            if (areAllModulesProperlyLoaded()) {
                long elapsedTime = (System.currentTimeMillis() - startTime) / 1000;
                LOGGER.log(Level.INFO, "All modules loaded successfully after {0} seconds", elapsedTime);
                return true;
            }
            
            // Wait a bit before checking again
            try {
                Thread.sleep(1000);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
                LOGGER.log(Level.WARNING, "Thread interrupted while waiting for modules to load", e);
                return false;
            }
        }
        
        LOGGER.log(Level.WARNING, "Timed out waiting for modules to load after {0} seconds", timeoutSeconds);
        return false;
    }
}
