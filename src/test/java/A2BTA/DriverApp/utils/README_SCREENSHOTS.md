# Screenshot Functionality and Driver Reset in MTI Driver App Test Automation

This document explains how to use the screenshot functionality and driver reset feature in the MTI Driver App Test Automation framework.

## Automatic Screenshots on Test Failure

The framework is configured to automatically take screenshots when a test fails. This is implemented using a TestNG listener (`TestListener`) that captures screenshots at the moment of failure.

### How It Works

1. The `TestListener` class implements the TestNG `ITestListener` interface
2. When a test fails, the `onTestFailure` method is called
3. The listener takes a screenshot using the `AppiumUtils.takeScreenshot` method
4. The screenshot is saved to the `test-output/screenshots` directory with a filename that includes the test method name and a timestamp

### Configuration

The automatic screenshot functionality is enabled by default for all test classes that extend `BaseTest`. This is done using the `@Listeners` annotation on the `BaseTest` class:

```java
@Listeners(TestListener.class)
public class BaseTest {
    // ...
}
```

## Manual Screenshots

In addition to automatic screenshots on failure, you can also take screenshots manually at any point during test execution.

### How to Take Manual Screenshots

The `BaseTest` class provides a `takeScreenshot` method that you can use in your test methods:

```java
protected String takeScreenshot(String screenshotName) {
    LOGGER.log(Level.INFO, "Taking manual screenshot: {0}", screenshotName);
    AppiumUtils appiumUtils = new AppiumUtils(DriverManager.getDriver());
    return appiumUtils.takeScreenshot(screenshotName);
}
```

### Example Usage

Here's an example of how to take manual screenshots in your test methods:

```java
@Test
public void demonstrateManualScreenshot() {
    // Accept disclaimer
    disclaimerPage.clickAcceptButton();
    
    // Take a screenshot after accepting disclaimer
    String disclaimerScreenshotPath = takeScreenshot("after_disclaimer");
    LOGGER.log(Level.INFO, "Screenshot taken after accepting disclaimer: {0}", disclaimerScreenshotPath);
    
    // Login with default credentials
    loginPage.loginWithDefaultCredentials();
    
    // Take a screenshot after login
    String loginScreenshotPath = takeScreenshot("after_login");
    LOGGER.log(Level.INFO, "Screenshot taken after login: {0}", loginScreenshotPath);
    
    // ... rest of test ...
}
```

## Screenshot Location

All screenshots (both automatic and manual) are saved to the `test-output/screenshots` directory. The directory is created automatically if it doesn't exist.

The filename format is:
- For automatic screenshots: `[test_method_name]_[timestamp].png`
- For manual screenshots: `[screenshot_name]_[timestamp].png`

## Android Driver Reset

The framework is configured to reset the Android driver before each test method. This ensures that each test starts with a clean state, preventing issues caused by the state of previous tests.

### How It Works

1. The `BaseTest` class has a `@BeforeMethod` method that resets the Android driver before each test
2. The method quits the existing driver, re-initializes it, and re-initializes all page objects
3. This ensures that each test starts with a fresh driver instance

### Configuration

The driver reset functionality is enabled by default for all test classes that extend `BaseTest`. This is done using the `@BeforeMethod` annotation on the `resetDriverAndLaunchApp` method:

```java
@BeforeMethod
public void resetDriverAndLaunchApp() throws MalformedURLException {
    LOGGER.log(Level.INFO, "Resetting Android driver and launching app ...");
    
    // Quit the existing driver
    DriverManager.quitDriver();
    
    // Re-initialize the driver
    String platformName = config.getProperty("device.platform");
    String deviceName = config.getProperty("device.name");
    String platformVersion = config.getProperty("device.version");
    String appPackage = config.getProperty("app.package");
    String appActivity = config.getProperty("app.activity");
    DriverManager.initializeAndroidDriver(platformName, deviceName, platformVersion, appPackage, appActivity);
    
    // Re-initialize page objects
    initializePages();
    
    LOGGER.log(Level.INFO, "Android driver reset and app launched successfully");
}
```

## Best Practices

1. **Use descriptive names**: When taking manual screenshots, use descriptive names that indicate what the screenshot is showing.
2. **Take screenshots at key points**: Take screenshots at key points in your test, such as after important actions or before/after state changes.
3. **Log screenshot paths**: Log the paths of the screenshots you take, so you can easily find them later.
4. **Clean up old screenshots**: The screenshot directory can grow large over time. Consider implementing a cleanup mechanism to delete old screenshots.
5. **Reset driver between tests**: The driver is automatically reset between tests, but if you need to reset it manually within a test, you can call `DriverManager.quitDriver()` and then re-initialize it.

## Example Test Class

See the `ScreenshotTest` class for examples of both automatic and manual screenshots:

```java
public class ScreenshotTest extends BaseTest {
    // Test to demonstrate automatic screenshots on failure
    @Test(description = "Demonstrate automatic screenshots on failure")
    public void demonstrateAutomaticScreenshotOnFailure() {
        // ... test steps ...
        assertTrue(false, "This assertion is intentionally failing to demonstrate automatic screenshots");
    }
    
    // Test to demonstrate manual screenshots
    @Test(description = "Demonstrate manual screenshots")
    public void demonstrateManualScreenshot() {
        // ... test steps with manual screenshots ...
    }
}
```
