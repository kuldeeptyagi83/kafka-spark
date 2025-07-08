using NUnit.Framework;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;
using MTIDriverAppTestAutomation.Pages;
using System.Diagnostics;
using OpenQA.Selenium.Appium;

namespace MTIDriverAppTestAutomation.Tests
{
    [TestFixture]
    public class BaseTest
    {
        private static readonly ILogger _logger = LoggingConfig.CreateLogger<BaseTest>();
        
        // Page objects
        protected DisclaimerAndConditionScreen? DisclaimerAndConditionScreen;
        protected SetupPage? SetupPage;
        protected LoginPage? LoginPage;
        protected DevicesPage? DevicePage;
        protected HomePage? HomePage;
        protected MyTripsPage? MyTripsPage;
        protected TransactionPage? TransactionPage;
        protected ModulesPage? ModulesPage;
        protected FareBreakdownPage? FareBreakdownPage;
        protected TripPage? TripPage;
        
        // Configuration
        protected ConfigManager? Config;
        
        [OneTimeSetUp]
        public void GlobalAppSetup()
        {
            _logger.LogInformation("Setting up test environment");
            
            // Initialize configuration
            Config = ConfigManager.Instance;
            
            // Start Appium server
            StartAppiumServer();
            
            if (Config!.GetProperty("Test.ReinitializeDriver", "true") == "false")
            {
                DriverManager.QuitDriver();
                InitializeDriver();
            }
        }
        
        [SetUp]
        public void CleanSetup()
        {
            _logger.LogInformation("Terminating and launching app...");
            
            if (Config!.GetProperty("Test.ReinitializeDriver", "true") == "true")
            {
                // Full driver reinitialization
                DriverManager.QuitDriver();
                InitializeDriver();
            }
            else
            {
                // Just terminate and relaunch app
                string appPackage = Config!.GetProperty("App.Package");
                var args = new Dictionary<string, object> { { "appId", appPackage } };
                DriverManager.Driver!.ExecuteScript("mobile: terminateApp", args);
                DriverManager.Driver.ExecuteScript("mobile: activateApp", args);
                
                // Ensure session is valid
                EnsureValidSession();
            }
            
            // Initialize pages
            InitializePages();
            
            SetupApp();
            
            _logger.LogInformation("Terminated and launched app successfully");
        }
        
        private void EnsureValidSession()
        {
            try
            {
                // Check if Appium server is running
                if (!AppiumServerManager.IsServerRunning())
                {
                    _logger.LogWarning("Appium server not responding, restarting...");
                    AppiumServerManager.StopServer();
                    StartAppiumServer();
                    InitializeDriver();
                    return;
                }
                
                // Try a simple command to check if session is valid
                string pageSource = DriverManager.Driver!.PageSource;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Session appears to be invalid, resetting...");
                try
                {
                    DriverManager.QuitDriver();
                }
                catch (Exception innerEx)
                {
                    // Ignore errors when quitting an already dead driver
                    _logger.LogDebug(innerEx, "Error quitting driver, likely already dead");
                }
                
                InitializeDriver();
            }
        }
        
        private void StartAppiumServer()
        {
            try
            {
                string appiumJsPath = Config?.GetProperty("Appium.JsPath") ?? "appium";
                string serverIp = Config?.GetProperty("Appium.ServerIp") ?? "127.0.0.1";
                int serverPort = Config?.GetIntProperty("Appium.ServerPort", 4723) ?? 4723;
                
                _logger.LogInformation("Starting Appium server at {ServerIp}:{ServerPort}", serverIp, serverPort);
                
                // Check if the Appium server is already running
                bool isServerRunning = false;
                try
                {
                    using (var client = new System.Net.Http.HttpClient())
                    {
                        client.Timeout = TimeSpan.FromSeconds(5);
                        var response = client.GetAsync($"http://{serverIp}:{serverPort}/status").Result;
                        isServerRunning = response.StatusCode == System.Net.HttpStatusCode.OK;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "Error checking if Appium server is already running (this is expected if server is not running)");
                }
                
                if (isServerRunning)
                {
                    _logger.LogInformation("Appium server is already running at {ServerIp}:{ServerPort}", serverIp, serverPort);
                    
                    // Set the service URL for AppiumServerManager
                    // Since ServiceUrl is a public property, we can set it directly
                    var serviceUrl = new Uri($"http://{serverIp}:{serverPort}");
                    _logger.LogInformation($"Setting Appium service URL to: {serviceUrl}");
                    
                    // Use reflection to set the private _serviceUrl field
                    var field = typeof(AppiumServerManager).GetField("_serviceUrl", 
                        System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                    if (field != null)
                    {
                        field.SetValue(null, serviceUrl);
                        _logger.LogInformation("Successfully set Appium service URL");
                    }
                    else
                    {
                        _logger.LogWarning("Could not set Appium service URL via reflection");
                    }
                }
                else
                {
                    _logger.LogInformation("Starting new Appium server instance");
                    AppiumServerManager.StartServer(appiumJsPath, serverIp, serverPort);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start Appium server");
                throw;
            }
        }
        
        private void InitializeDriver()
        {
            try
            {
                _logger.LogInformation("Initializing Android driver");
                
                if (Config == null)
                {
                    throw new InvalidOperationException("Configuration is not initialized");
                }
                
                string platformName = Config.GetProperty("Device.Platform");
                string deviceName = Config.GetProperty("Device.Name");
                string platformVersion = Config.GetProperty("Device.Version");
                string appPackage = Config.GetProperty("App.Package");
                string appActivity = Config.GetProperty("App.Activity");
                
                _logger.LogInformation("Device info - Platform: {Platform}, Name: {Name}, Version: {Version}", 
                    platformName, deviceName, platformVersion);
                _logger.LogInformation("App info - Package: {Package}, Activity: {Activity}", 
                    appPackage, appActivity);
                
                // Verify Appium server is running before initializing driver
                if (!AppiumServerManager.IsServerRunning())
                {
                    _logger.LogWarning("Appium server does not appear to be running. Attempting to restart...");
                    AppiumServerManager.StopServer();
                    StartAppiumServer();
                }
                
                // Initialize the driver with retry logic
                int maxRetries = 2;
                Exception? lastException = null;
                
                for (int attempt = 0; attempt <= maxRetries; attempt++)
                {
                    try
                    {
                        if (attempt > 0)
                        {
                            _logger.LogInformation("Retry attempt {Attempt} of {MaxRetries}", attempt, maxRetries);
                        }
                        
                        DriverManager.InitializeAndroidDriver(platformName, deviceName, platformVersion, appPackage, appActivity);
                        _logger.LogInformation("Android driver initialized successfully");
                        return; // Success, exit the method
                    }
                    catch (Exception ex)
                    {
                        lastException = ex;
                        _logger.LogWarning(ex, "Failed to initialize Android driver on attempt {Attempt}", attempt);
                        
                        if (attempt < maxRetries)
                        {
                            _logger.LogInformation("Waiting before retry...");
                            System.Threading.Thread.Sleep(5000); // Wait 5 seconds before retrying
                            
                            // Check if Appium server is still running
                            if (!AppiumServerManager.IsServerRunning())
                            {
                                _logger.LogWarning("Appium server appears to have stopped. Restarting...");
                                AppiumServerManager.StopServer();
                                StartAppiumServer();
                            }
                        }
                    }
                }
                
                // If we get here, all retries failed
                if (lastException != null)
                {
                    _logger.LogError(lastException, "Failed to initialize Android driver after {MaxRetries} retries", maxRetries);
                    throw new Exception($"Failed to initialize Android driver after {maxRetries} retries", lastException);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in InitializeDriver method");
                throw;
            }
        }
        
        private void InitializePages()
        {
            // Initialize page objects
            SetupPage = new SetupPage();
            DisclaimerAndConditionScreen = new DisclaimerAndConditionScreen();
            LoginPage = new LoginPage();
            DevicePage = new DevicesPage();
            HomePage = new HomePage();
            MyTripsPage = new MyTripsPage();
            FareBreakdownPage = new FareBreakdownPage();
            ModulesPage = new ModulesPage();
            TransactionPage = new TransactionPage();
            TripPage = new TripPage();
            
            _logger.LogInformation("Page objects initialized successfully");
        }
        
        private void SetupApp()
        {
            // Setup app for testing
            SetupPage!.ClickSettingOnDispatchSystem();
            Assert.That(SetupPage.IsSetupPageDisplayedForAdminPin(), Is.True, "Setup screen for Admin pin should be displayed");

            SetupPage.EnterAdminPinOnSetup(null);
            Assert.That(SetupPage.IsSetupPageDisplayedForURI(), Is.True, "Setup screen for URI, Port and Asset Id should be displayed");

            SetupPage.EnterUriPortAndAsset();
            Assert.That(DisclaimerAndConditionScreen!.IsDisclaimerScreenDisplayed(), Is.True, "Disclaimer page should be displayed");
            
            _logger.LogInformation("App setup completed successfully");
        }

        /// <summary>
        /// Take a screenshot manually during test execution
        /// </summary>
        /// <param name="screenshotName">Name of the screenshot</param>
        /// <returns>Path to the saved screenshot</returns>
        protected string? TakeScreenshot(string screenshotName)
        {
            _logger.LogInformation("Taking manual screenshot: {ScreenshotName}", screenshotName);
            var appiumUtils = new AppiumUtils(DriverManager.Driver!);
            return appiumUtils.TakeScreenshot(screenshotName);
        }
        
        [TearDown]
        public void TestTearDown()
        {
            _logger.LogInformation("Test teardown");
            // Take screenshot on failure
            TestListener.TakeScreenshotOnFailure(TestContext.CurrentContext.Test.Name);
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _logger.LogInformation("Tearing down test environment");
            DriverManager.QuitDriver();
            AppiumServerManager.StopServer();
            _logger.LogInformation("Test environment torn down successfully");
        }
    }
}
