package A2BTA.DriverApp.pages;

import io.appium.java_client.pagefactory.AndroidFindBy;
import org.openqa.selenium.WebElement;

public class TransactionPage extends BasePage {

    @AndroidFindBy(xpath = "//android.widget.Button[@resource-id=\"au.com.dmg.axispay:id/buttonCash\"]")
    private WebElement cashButton;

    public TransactionPage() {
        // Call the BasePage constructor which will initialize driver, wait, and finger from AndroidActions
        super();
        // Page elements are initialized in BasePage constructor
    }

    public void ClickCashButton() {
        // Use BasePage methods for waiting and clicking
        cashButton.click();
    }

    public void ClickCashPaymentButton() {
        // Use AndroidActions method for creating click actions
        createClickAction(200, 1000);
    }

    public void ClickNoButton() {
        // Use AndroidActions method for creating click actions
        createClickAction(200, 1000);
    }

}
