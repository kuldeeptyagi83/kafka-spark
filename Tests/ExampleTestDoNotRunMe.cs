using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium;
using Microsoft.Playwright.NUnit;
using FluentAssertions;
using Microsoft.Playwright;
namespace MTIDriverAppTestAutomation.Tests
{
    [TestFixture]
    [ScreenshotOnFailure]
    public class ExampleTestDoNotRun : PlaywrightTest
    {
        private static readonly ILogger _logger = LoggingConfig.CreateLogger<ExampleTestDoNotRun>();
        private static readonly ConfigManager _config = ConfigManager.Instance;




        [Test]
        [Ignore("Test is currently disabled because it is a example test")]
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

        [Test]
        [Ignore("Playwright StorageState test for demonstration purposes only")]
        public async Task Demo_Storage_State_Creation_Playwright()
        {
            TestContext.Out.WriteLine("=== Starting Storage State Demo ===");

            // Authenticate (this will create storage state file)
            var jwtToken = await AuthenticationHelper.AuthenticateAndSaveStorageStateAsync();

            TestContext.Out.WriteLine("######################");
            TestContext.Out.WriteLine($"JWT Token: {jwtToken}");
            TestContext.Out.WriteLine("######################");

            // Create API context using storage state
            var apiContext = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = "https://mgmt.mtidev.net",
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {jwtToken}",
                    ["Content-Type"] = "application/json",
                }
            });

            try
            {

                var response = await apiContext.PostAsync("/api/v1/vic/User/GetMyProfile");
                // var responseGet = await apiContext.GetAsync("/api/v1/vic/User/GetMyProfile");

                // Print complete request URL and all headers from response
                var requestUrl = response.Url;
                TestContext.Out.WriteLine($"🌐 Complete Request URL from Response: {requestUrl}");

                TestContext.Out.WriteLine($"🌐 Test API call status: {response.Status}");

                if (response.Ok)
                {
                    TestContext.Out.WriteLine("✅ Authenticated API call successful");
                }
                else
                {
                    TestContext.Out.WriteLine($"⚠️ API call returned status: {response.Status}");
                }
            }
            finally
            {
                await apiContext.DisposeAsync();
            }

            TestContext.Out.WriteLine("=== Storage State Demo Completed ===");
        }


    }
}
