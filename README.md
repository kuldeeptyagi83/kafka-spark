# MTI Driver App Test Automation (.NET)

This project is a .NET C# conversion of the Java-based MTI Driver App Test Automation framework. It uses Appium for mobile test automation and NUnit as the test framework.

## Project Structure

```
MTIDriverAppTestAutomation/
├── Pages/                  # Page object classes
│   ├── BasePage.cs         # Base class for all page objects
│   ├── MyTripsPage.cs      # My Trips page object
│   └── ...                 # Other page objects
├── Utils/                  # Utility classes
│   ├── AppiumServerManager.cs  # Manages Appium server lifecycle
│   ├── ConfigManager.cs    # Reads configuration from YAML
│   ├── DriverManager.cs    # Manages Android driver lifecycle
│   └── ...                 # Other utility classes
├── Tests/                  # Test classes
│   ├── BaseTest.cs         # Base class for all tests
│   ├── SmokeTests.cs       # Smoke tests
│   └── ...                 # Other test classes
├── TestData/               # Test data and configuration
│   └── config.yaml         # Configuration file
└── MTIDriverAppTestAutomation.csproj  # Project file
```

## Configuration

The project uses a YAML configuration file (`config.yaml`) instead of the Java properties file. This allows for better organization of configuration values and supports comments.

Example configuration:

```yaml
# Appium server configuration
appium:
  js_path: C:\Program Files\Appium\resources\app\node_modules\appium\build\lib\main.js
  server_ip: 127.0.0.1
  server_port: 4723  # Default Appium port

# Device configuration
device:
  platform: Android
  name: Samsung Tab Active3
  version: 13  # Android version

# Application settings
app:
  package: mtdata_taxi_tablet.mtdata_taxi_tablet
  activity: crc643ff5b1a2c1d37782.MainActivity
```

## Prerequisites
- Git for windows
- .NET 6.0 SDK or later
- Appium Server
- Android SDK and setup Environment variable as per screenshot ![Android SDK Environment Variables](Docs/ANDROID_SDK_ENVIRONMENT.png)
- Node.js (for running Appium)

## Setup

1. Install the .NET 6.0 SDK or later
2. Install Appium: `npm install -g appium`
3. Install the required Appium drivers: `appium driver install uiautomator2`
4. Update the `config.yaml` file with your device and Appium settings
5. Restore/Installl NuGet packages: `dotnet restore`

## Running Tests

To run all tests:

```bash
dotnet test
```

To run a specific test:

```bash
dotnet test --filter "Name=TestMyTripsButtons"
```

To run tests in parallel:

```bash
dotnet test --settings parallel.runsettings
```

## Key Features

1. **YAML Configuration**: Uses YAML for configuration with support for comments and hierarchical structure
2. **Parallel Test Execution**: NUnit supports parallel test execution for faster test runs
3. **Improved Error Handling**: Better error handling for Appium server and driver issues
4. **Session Management**: Automatic session recovery if the Appium session becomes invalid
5. **Logging**: Comprehensive logging using Microsoft.Extensions.Logging

## Page Objects

Page objects represent screens in the application and provide methods to interact with them. All page objects inherit from `BasePage` which provides common functionality.

Example:

```csharp
public class MyTripsPage : BasePage
{
    // Page elements
    private readonly By _titleLocator = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView");
    
    // Page methods
    public bool IsMyTripsPageDisplayed()
    {
        try
        {
            WaitForElementById("mtdata_taxi_tablet.mtdata_taxi_tablet:id/TitleTextView");
            IWebElement title = Driver.FindElement(_titleLocator);
            return title.Text.Contains("My Trips");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to verify My Trips page");
            return false;
        }
    }
    
    // Other methods...
}
```

## Writing Tests

Tests are written using NUnit and inherit from `BaseTest` which provides common setup and teardown functionality.

Example:

```csharp
[TestFixture]
public class SmokeTests : BaseTest
{
    [Test]
    public void TestMyTripsButtons()
    {
        // Navigate to My Trips page
        // HomePage.NavigateToMyTrips();
        
        // Verify all buttons on My Trips page
        MyTripsPage.VerifyAllMyTripsButtons();
    }
}
```

## Differences from Java Version

1. **Configuration**: YAML instead of properties file
2. **Test Framework**: NUnit instead of TestNG
3. **Logging**: Microsoft.Extensions.Logging instead of java.util.logging
4. **Naming Conventions**: C# naming conventions (PascalCase for methods, camelCase with underscore prefix for private fields)
5. **Exception Handling**: No checked exceptions in C#
6. **Generics**: AndroidDriver is generic in C# (AndroidDriver<IWebElement>)

## Running Tests in VS Code IDE

To run and debug tests individually from within VS Code (similar to IntelliJ IDE functionality), the recommended extension is:

**C# Dev Kit**: Microsoft's official extension for C# development in VS Code with comprehensive test runner capabilities.
- Install from VS Code Marketplace: [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)
- Key features:
  - Integrated test explorer for discovering and running individual tests
  - Debugging support for tests
  - IntelliSense and code navigation
  - Project management tools
  - Seamless integration with .NET projects

After installing C# Dev Kit:
1. Open the "Testing" option from the VS Code activity bar (breaker icon) and select "Test in Project"
2. The extension will automatically discover NUnit tests in your project
3. Navigate to the test you want to run
4. Click the "Run Test" button next to the test name or right-click for more options
5. To debug a test, right-click on it and select "Debug Test"
6. View test results directly in the VS Code interface

This provides a similar experience to running tests in IntelliJ, allowing for efficient test execution and debugging during development.

# .Net list sdks
## Verify particular .NET sdk is removed
dotnet --list-sdks
dotnet --list-runtimes

# ADB commands
```adb kill-server
adb start-server
adb devices
```




# TODO
1. Enable video recording
1. Remove all C#/.NET warnings from code
1. Fix logging framework remove orphan logging code
1. Fix duplicate screenshot issue
1. How to write soft assertions using nuit or use other test framework
1. Rename existing screenshot for same test with meaningfulName_<#>
1. Ability to open screenshot from terminal for failed tests
1. Delete more tan 1 months old screenshots from folder or if folder size is greater than certain limit
1. Update readme remove unnecessary auto generated instructions
