using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.IO;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Tests;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// NUnit listener to capture screenshots on test failure
    /// </summary>
    [SetUpFixture]
    public class TestListener
    {
        private static readonly ILogger<TestListener> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<TestListener>();

        [OneTimeSetUp]
        public void OnStart()
        {
            Logger.LogInformation("Starting test suite");
            
            // Log current directory
            Logger.LogInformation("Current directory: {Directory}", Environment.CurrentDirectory);
            Logger.LogInformation("Base directory: {Directory}", AppDomain.CurrentDomain.BaseDirectory);
            
            // Navigate up from bin/Debug/net6.0 to the root directory
            string rootPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../"));
            string screenshotsPath = Path.Combine(rootPath, "test-output/screenshots");
            
            // Create screenshots directory if it doesn't exist
            var screenshotsDir = new DirectoryInfo(screenshotsPath);
            if (!screenshotsDir.Exists)
            {
                screenshotsDir.Create();
                Logger.LogInformation("Created screenshots directory: {Path}", screenshotsDir.FullName);
            }
        }

        [OneTimeTearDown]
        public void OnFinish()
        {
            Logger.LogInformation("Finished test suite");
        }

        /// <summary>
        /// Take screenshot on test failure
        /// This method should be called from test teardown methods
        /// </summary>
        /// <param name="testName">Name of the test</param>
        public static void TakeScreenshotOnFailure(string testName)
        {
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                {
                    Logger.LogWarning("Test failed: {TestName}", testName);
                    
                    // Take screenshot on failure
                    var appiumUtils = new AppiumUtils(DriverManager.Driver);
                    string screenshotPath = appiumUtils.TakeScreenshot(testName);
                    
                    Logger.LogInformation("Screenshot taken for failed test: {TestName}, saved at: {Path}", 
                        testName, screenshotPath);
                    
                    // Add screenshot path to test context
                    TestContext.AddTestAttachment(screenshotPath, "Screenshot on failure");
                    
                    // Check if failure was due to connection issues
                    var exception = TestContext.CurrentContext.Result.Message;
                    if (!string.IsNullOrEmpty(exception) && 
                        (exception.Contains("socket hang up") || 
                         exception.Contains("connection refused")))
                    {
                        Logger.LogError("Connection issue detected, attempting recovery");
                        try
                        {
                            // Restart Appium server and driver
                            AppiumServerManager.StopServer();
                            DriverManager.QuitDriver();
                            
                            // Wait a moment before restarting
                            System.Threading.Thread.Sleep(5000);
                            
                            Logger.LogInformation("Recovery completed");
                        }
                        catch (Exception e)
                        {
                            Logger.LogError(e, "Recovery failed");
                        }
                    }
                }
                else if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed)
                {
                    Logger.LogInformation("Test passed: {TestName}", testName);
                }
                else if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Skipped)
                {
                    Logger.LogInformation("Test skipped: {TestName}", testName);
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Failed to take screenshot on test failure");
            }
        }
    }

    /// <summary>
    /// Attribute to automatically take screenshots on test failure
    /// </summary>
    public class ScreenshotOnFailureAttribute : Attribute, ITestAction
    {
        private static readonly ILogger<ScreenshotOnFailureAttribute> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<ScreenshotOnFailureAttribute>();

        public ActionTargets Targets => ActionTargets.Test;

        public void BeforeTest(ITest test)
        {
            Logger.LogInformation("Starting test: {TestName}", test.Name);
        }

        public void AfterTest(ITest test)
        {
            TestListener.TakeScreenshotOnFailure(test.Name);
        }
    }
}
