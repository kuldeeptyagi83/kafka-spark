package A2BTA.DriverApp.pages;

import java.time.Duration;
import java.util.logging.Level;
import java.util.logging.Logger;

import org.openqa.selenium.support.PageFactory;

import A2BTA.DriverApp.utils.AndroidActions;
import A2BTA.DriverApp.utils.DriverManager;
import io.appium.java_client.pagefactory.AppiumFieldDecorator;

/**
 * Base page class that all page objects extend
 * Extends AndroidActions to provide access to Android-specific actions
 */
public abstract class BasePage extends AndroidActions {
    protected static final Logger LOGGER = Logger.getLogger(BasePage.class.getName());
    
    // Default timeout for element initialization
    private static final Duration ELEMENT_TIMEOUT = Duration.ofSeconds(15);
    
    /**
     * Constructor
     */
    public BasePage() {
        // Call the AndroidActions constructor with the driver from DriverManager
        super(DriverManager.getDriver());
        
        // Initialize page elements using PageFactory with AppiumFiledDecorator
        //  handles both WebElement and MobileElement fields
        PageFactory.initElements(new AppiumFieldDecorator(DriverManager.getDriver(), ELEMENT_TIMEOUT), this);
        
        LOGGER.log(Level.INFO, "Initialized {0}", this.getClass().getSimpleName());
    }
}
