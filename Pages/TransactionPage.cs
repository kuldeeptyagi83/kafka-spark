using OpenQA.Selenium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Transaction screen
    /// </summary>
    public class TransactionPage : BasePage
    {
        private static readonly new ILogger<TransactionPage> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<TransactionPage>();
        
        // Element locators
        private readonly By CashButton = By.XPath("//android.widget.Button[@resource-id=\"au.com.dmg.axispay:id/buttonCash\"]");
        
        /// <summary>
        /// Constructor
        /// </summary>
        public TransactionPage() : base()
        {
            Logger.LogInformation("TransactionPage initialized");
        }

        /// <summary>
        /// Click cash button
        /// </summary>
        public void ClickCashButton()
        {
            Logger.LogInformation("Clicking cash button");
            Driver.FindElement(CashButton).Click();
            Logger.LogInformation("Cash button clicked");
        }

        /// <summary>
        /// Click cash payment button using coordinates
        /// </summary>
        public void ClickCashPaymentButton()
        {
            Logger.LogInformation("Clicking cash payment button using coordinates");
            CreateClickAction(200, 1000);
            Logger.LogInformation("Cash payment button clicked");
        }

        /// <summary>
        /// Click no button using coordinates
        /// </summary>
        public void ClickNoButton()
        {
            Logger.LogInformation("Clicking no button using coordinates");
            CreateClickAction(200, 1000);
            Logger.LogInformation("No button clicked");
        }
    }
}
