using NUnit.Framework;
using System;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium;

namespace MTIDriverAppTestAutomation.Tests
{
    [TestFixture]
    public class LoggingExampleTest
    {
        private static readonly ILogger _logger = LoggingConfig.CreateLogger<LoggingExampleTest>();
        private static readonly ConfigManager _config = ConfigManager.Instance;
        
    
        [Test]
        public void DemonstrateAppiumAndAndroidDriver()
        {
            _logger.LogInformation("Starting test with Appium and Android Driver");
            
            try
            {
                // Check if Appium server is running with HTTP GET call
                _logger.LogInformation("Checking if Appium server is running with HTTP GET call");

                AppiumServerManager.StartServer();




                // Use default values for host and port
                string host = "127.0.0.1";
                int port = 4723;
                
                // Make a GET call to check if the server is running
                bool isAppiumRunning = AppiumServerManager.CheckServerStatusWithHttpGet(host, port);
                if (!isAppiumRunning)
                {
                    _logger.LogInformation("Appium server is not running. Starting it now...");
                    try
                    {
                        // Use the default parameters (appium, 127.0.0.1, 4723)
                        AppiumServerManager.StartServer();
                        
                        // Verify that the server started successfully with another GET call
                        isAppiumRunning = AppiumServerManager.CheckServerStatusWithHttpGet(host, port);
                        if (isAppiumRunning)
                        {
                            _logger.LogInformation("Appium server started successfully");
                        }
                        else
                        {
                            _logger.LogError("Failed to start Appium server");
                            Assert.Fail("Cannot initialize Android driver because Appium server is not running");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error starting Appium server");
                        Assert.Fail("Cannot initialize Android driver because Appium server is not running");
                        return;
                    }
                }
                else
                {
                    _logger.LogInformation("Appium server is already running");
                }
                
                // Get device and app configuration
                string platformName = _config.GetProperty("Device.Platform", "Android");
                string deviceName = _config.GetProperty("Device.Name", "emulator-5554");
                string platformVersion = _config.GetProperty("Device.Version", "11.0");
                string appPackage = _config.GetProperty("App.Package", "com.example.app");
                string appActivity = _config.GetProperty("App.Activity", ".MainActivity");
                
                _logger.LogInformation("Device and app configuration:");
                _logger.LogInformation("  Platform: {Platform}", platformName);
                _logger.LogInformation("  Device: {Device}", deviceName);
                _logger.LogInformation("  Version: {Version}", platformVersion);
                _logger.LogInformation("  App Package: {Package}", appPackage);
                _logger.LogInformation("  App Activity: {Activity}", appActivity);
                
                // Initialize the Android driver
                DriverManager.InitializeAndroidDriver(
                    platformName,
                    deviceName,
                    platformVersion,
                    appPackage,
                    appActivity
                );
                
                // Get the driver instance
                AndroidDriver driver = DriverManager.Driver;
                
                if (driver != null)
                {
                    _logger.LogInformation("Android driver initialized successfully");
                    
                    // Perform some basic actions
                    _logger.LogInformation("Current activity: {Activity}", driver.CurrentActivity);
                    _logger.LogInformation("Current package: {Package}", driver.CurrentPackage);
                    
                    // Take a screenshot
                    var appiumUtils = new AppiumUtils(driver);
                    string screenshotPath = appiumUtils.TakeScreenshot("LoggingExample");
                    _logger.LogInformation("Screenshot saved to: {Path}", screenshotPath);
                    
                    // This is where you would add a breakpoint during debugging
                    // When debugging, uncomment the next line to see the logs
                    // LogViewer.DebugBreakpoint("Debug checkpoint reached");
                    
                    // Quit the driver
                    DriverManager.QuitDriver();
                    _logger.LogInformation("Android driver quit successfully");
                }
                else
                {
                    _logger.LogError("Failed to initialize Android driver");
                    Assert.Fail("Android driver initialization failed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the test");
                
                // Clean up resources
                DriverManager.QuitDriver();
                AppiumServerManager.StopServer();
                
                Assert.Fail($"Test failed with error: {ex.Message}");
            }
            finally
            {
                // Stop Appium server
                AppiumServerManager.StopServer();
                _logger.LogInformation("Appium server stopped");
            }
            
            _logger.LogInformation("Test with Appium and Android Driver completed");
            Assert.Pass("Test completed successfully");
        }
    }
}
