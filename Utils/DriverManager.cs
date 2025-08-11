using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Enums;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium;
using System;
using System.Threading;
using Microsoft.Extensions.Logging;

namespace MTIDriverAppTestAutomation.Utils
{
    public static class DriverManager
    {
        private static readonly ILogger _logger = LoggingConfig.CreateLogger(typeof(DriverManager));
        // private static readonly ThreadLocal<AndroidDriver<IWebElement>> _driver = new ThreadLocal<AndroidDriver<IWebElement>>();
        private static readonly ConfigManager _config = ConfigManager.Instance;

        private static AndroidDriver ? _driver;
        
        public static AndroidDriver ? Driver => _driver;
        
        public static void InitializeAndroidDriver(string platformName, string deviceName, 
                                                  string platformVersion, string appPackage, 
                                                  string appActivity)
        {
            try
            {
                _logger.LogInformation("Initializing Android driver");
                
                var options = new AppiumOptions();

                // Set required capabilities
                options.PlatformName = platformName;
                options.DeviceName = deviceName;
                // Set automation name explicitly
                options.AutomationName = "UiAutomator2";
                options.PlatformVersion = platformVersion;
                
        
                
                // Set app package and activity
                options.AddAdditionalAppiumOption(AndroidMobileCapabilityType.AppPackage, appPackage);
                options.AddAdditionalAppiumOption(AndroidMobileCapabilityType.AppActivity, appActivity);
                
                // Add intent action and category for better app launching
                options.AddAdditionalAppiumOption("intentAction", "android.intent.action.MAIN");
                options.AddAdditionalAppiumOption("intentCategory", "android.intent.category.LAUNCHER");
                options.AddAdditionalAppiumOption(MobileCapabilityType.NoReset, false);
                options.AddAdditionalAppiumOption(MobileCapabilityType.FullReset, false);
                options.AddAdditionalAppiumOption(AndroidMobileCapabilityType.AutoGrantPermissions, true);
                
                // Timeout settings
                // Increase timeouts to handle potential delays
                options.AddAdditionalAppiumOption(MobileCapabilityType.NewCommandTimeout, 180); // Increase to 3 minutes
                options.AddAdditionalAppiumOption("uiautomator2ServerLaunchTimeout", 120000); // Increase to 2 minutes
                options.AddAdditionalAppiumOption("adbExecTimeout", 120000); // Increase to 2 minutes
                options.AddAdditionalAppiumOption(AndroidMobileCapabilityType.AndroidDeviceReadyTimeout, 60); // Add device ready timeout (seconds)
                options.AddAdditionalAppiumOption("appWaitDuration", 60000); // Add app wait duration (milliseconds)
                
                // Verify Appium server URL is not null
                if (AppiumServerManager.ServiceUrl == null)
                {
                    throw new InvalidOperationException("Appium server URL is null. Cannot initialize driver.");
                }
                
                _logger.LogInformation("Connecting to Appium server at: {Url}", AppiumServerManager.ServiceUrl);
                
                // Check if Appium server is running before attempting to connect
                if (!AppiumServerManager.IsServerRunning())
                {
                    _logger.LogWarning("Appium server does not appear to be running. Attempting to connect anyway...");
                }
                
                // Log all capabilities for debugging
                _logger.LogInformation("Appium capabilities:");
                foreach (var capability in options.ToDictionary())
                {
                    _logger.LogInformation("  {Key}: {Value}", capability.Key, capability.Value);
                }

                try
                {
                    // Create driver with increased command timeout
                    _driver = new AndroidDriver(
                        AppiumServerManager.ServiceUrl,
                        options,
                        TimeSpan.FromSeconds(120) // Increase HTTP request timeout to 2 minutes
                    );
                }
                catch (WebDriverException ex) when (ex.Message.Contains("automationName"))
                {
                    _logger.LogError("Error with automationName capability. Trying alternative approach...");

                }
                // Set implicit wait
                int implicitWaitSeconds = _config.GetIntProperty("Test.ImplicitWait", 10);
                _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(implicitWaitSeconds);
                
                _logger.LogInformation("Android driver initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Android driver");
                throw;
            }
        }
        
        public static void QuitDriver()
        {
            if (_driver != null)
            {
                try
                {
                    _driver.Quit();
                    _driver = null!;
                    _logger.LogInformation("Driver quit successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error quitting driver");
                }
            }
        }
    }
}
