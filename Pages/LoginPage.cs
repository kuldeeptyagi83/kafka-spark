using OpenQA.Selenium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Login screen
    /// </summary>
    public class LoginPage : BasePage
    {
        private static readonly new ILogger<LoginPage> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<LoginPage>();

        // Element locators
        private readonly By DriverNumberElement = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DriverNumberTextView");
        private readonly By DriverPinElement = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/DriverPINTextView");
        private readonly By LoginButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/LoginButton");
        private readonly By CancelButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/CancelButton");

        // Login Failed screen elements
        private readonly By LoginFailedText = By.XPath("//android.widget.TextView[contains(@text, 'Login Failed')]");
        private readonly By NoDriverNumberText = By.XPath("//android.widget.TextView[contains(@text, 'No Driver Number')]");
        private readonly By AcknowledgeButton = By.XPath("//android.widget.Button[contains(@text, 'Acknowledge')]");

        /// <summary>
        /// Constructor
        /// </summary>
        public LoginPage() : base()
        {
            Logger.LogInformation("LoginPage initialized");
        }

        /// <summary>
        /// Enter driver number
        /// </summary>
        /// <param name="driverNumber">Driver number to enter</param>
        /// <returns>LoginPage instance for method chaining</returns>
        public LoginPage EnterDriverNumber(string driverNumber)
        {
            Driver.FindElement(DriverNumberElement).Click();
            // Enter the driver number
            ClearAndEnterText(driverNumber);
            Logger.LogInformation("Driver number entered successfully");
            return this;
        }

        /// <summary>
        /// Enter driver PIN
        /// </summary>
        /// <param name="driverPin">Driver PIN to enter</param>
        /// <returns>LoginPage instance for method chaining</returns>
        public LoginPage EnterDriverPIN(string driverPin)
        {
            Driver.FindElement(DriverPinElement).Click();
            // Enter the driver PIN
            ClearAndEnterText(driverPin);
            Logger.LogInformation("Driver pin entered successfully");
            return this;
        }

        /// <summary>
        /// Click login button
        /// </summary>
        /// <returns>HomePage instance (navigation)</returns>
        public HomePage ClickLoginButton()
        {
            Driver.FindElement(LoginButton).Click();
            Logger.LogInformation("Login button clicked successfully");
            try
            {
                HomePage _homePage = new HomePage();
                if (_homePage.IsHomePageDisplayed())
                {
                    Logger.LogInformation("Login-In successfully");
                    return _homePage;
                }
                else
                {
                    Logger.LogWarning("Home page was not displayed after login");
                    return _homePage; // Return the page object anyway, let caller handle validation
                }
            }
            catch (System.Exception e)
            {
                Logger.LogDebug(e, "Could not Log-In...");
                throw; // Re-throw the exception to let caller handle it
            }
        }

        /// <summary>
        /// Click cancel button
        /// </summary>
        public void ClickCancelButton()
        {
            Driver.FindElement(CancelButton).Click();
            Logger.LogInformation("Cancel button clicked successfully");
        }

        /// <summary>
        /// Login with driver credentials
        /// </summary>
        /// <param name="driverNumber">Driver number (optional, reads from config if null)</param>
        /// <param name="driverPin">Driver PIN (optional, reads from config if null)</param>
        /// <returns>HomePage instance (navigation)</returns>
        public HomePage Login(string driverNumber, string driverPin)
        {
            // If parameters are null, read from config
            string number = driverNumber ?? TestConstants.DefaultDriverNumber;
            string pin = driverPin ?? TestConstants.DefaultDriverPin;

            // Keep high-level business operation logging
            Logger.LogInformation("Performing login with driver number: {DriverNumber}", number);

            // Method chaining for fluent interface
            return EnterDriverNumber(number)
                    .EnterDriverPIN(pin)
                    .ClickLoginButton();
        }

        /// <summary>
        /// Login with default driver credentials from config
        /// </summary>
        /// <returns>HomePage instance (navigation)</returns>
        public HomePage LoginWithDefaultCredentials()
        {
            // Keep high-level business operation logging
            Logger.LogInformation("Performing login with default driver number: {DriverNumber}", TestConstants.DefaultDriverNumber);

            // Method chaining for fluent interface
            return Login(TestConstants.DefaultDriverNumber, TestConstants.DefaultDriverPin);
        }

        /// <summary>
        /// Check if login page is displayed
        /// </summary>
        /// <returns>true if login page is displayed, false otherwise</returns>
        public bool IsLoginPageDisplayed()
        {
            try
            {
                bool isDisplayed = IsElementDisplayed(LoginButton);
                if (!isDisplayed)
                {
                    Logger.LogWarning("Login page is not displayed");
                    return false;
                }
                return true;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Login page is not displayed");
                return false;
            }
        }

        /// <summary>
        /// Check if login failed screen is displayed
        /// </summary>
        /// <returns>true if login failed screen is displayed, false otherwise</returns>
        public bool IsLoginFailedDisplayed()
        {
            try
            {
                // Try different approaches to find the login failed text
                // 1. Using the loginFailedText element
                if (IsElementDisplayed(LoginFailedText))
                {
                    Logger.LogInformation("Login failed screen is displayed (found by loginFailedText)");
                    return true;
                }

                // 2. Using XPath directly
                try
                {
                    bool isDisplayed = IsElementDisplayed(By.XPath("//android.widget.TextView[@text='Login Failed']"));
                    if (isDisplayed)
                    {
                        Logger.LogInformation("Login failed screen is displayed (found by direct XPath)");
                        return true;
                    }
                }
                catch (System.Exception e)
                {
                    Logger.LogDebug(e, "Could not find Login Failed text using direct XPath");
                }

                // 3. Using contains for partial text match
                try
                {
                    bool isDisplayed = IsElementDisplayed(By.XPath("//android.widget.TextView[contains(@text, 'Login')]"));
                    if (isDisplayed)
                    {
                        Logger.LogInformation("Login failed screen is displayed (found by partial text match)");
                        return true;
                    }
                }
                catch (System.Exception e)
                {
                    Logger.LogDebug(e, "Could not find Login Failed text using partial match");
                }

                // 4. Check for the Acknowledge button
                if (IsElementDisplayed(AcknowledgeButton))
                {
                    Logger.LogInformation("Login failed screen is displayed (found by acknowledgeButton)");
                    return true;
                }

                Logger.LogWarning("Login failed screen is not displayed");
                return false;
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Error checking if login failed screen is displayed");
                return false;
            }
        }

        /// <summary>
        /// Click the acknowledge button on the login failed screen
        /// </summary>
        public void ClickAcknowledgeButton()
        {
            try
            {
                Logger.LogInformation("Clicking acknowledge button");

                // Try different approaches to find and click the acknowledge button
                // 1. Using the acknowledgeButton element
                if (IsElementDisplayed(AcknowledgeButton))
                {
                    Driver.FindElement(AcknowledgeButton).Click();
                    Logger.LogInformation("Acknowledge button clicked (using element)");
                    return;
                }

                // 2. Using XPath directly
                try
                {
                    var button = Driver.FindElement(By.XPath("//android.widget.Button[@text='Acknowledge']"));
                    button.Click();
                    Logger.LogInformation("Acknowledge button clicked (using direct XPath)");
                    return;
                }
                catch (System.Exception e)
                {
                    Logger.LogDebug(e, "Could not click Acknowledge button using direct XPath");
                }

                // 3. Using contains for partial text match
                try
                {
                    var button = Driver.FindElement(By.XPath("//android.widget.Button[contains(@text, 'Acknowledge')]"));
                    button.Click();
                    Logger.LogInformation("Acknowledge button clicked (using partial text match)");
                    return;
                }
                catch (System.Exception e)
                {
                    Logger.LogDebug(e, "Could not click Acknowledge button using partial match");
                }

                // 4. Try clicking by coordinates (bottom center of screen)
                int screenWidth = Driver.Manage().Window.Size.Width;
                int screenHeight = Driver.Manage().Window.Size.Height;
                CreateClickAction(screenWidth / 2, (int)(screenHeight * 0.9));
                Logger.LogInformation("Attempted to click acknowledge button by coordinates");
            }
            catch (System.Exception e)
            {
                Logger.LogWarning(e, "Failed to click acknowledge button");
                throw;
            }
        }
    }
}
