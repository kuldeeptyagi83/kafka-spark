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

The project uses a YAML configuration file (`config.yaml`) file. This allows for better organization of configuration values and supports comments.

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
- .NET 9.0 SDK
- Appium Server
- Android SDK and setup Environment variable as per screenshot ![Android SDK Environment Variables](Docs/ANDROID_SDK_ENVIRONMENT.png)
- Node.js (for running Appium Server)

## Setup

1. Install the .NET 9.0 SDK 

2. Install Appium globally:
```bash
npm install -g appium
```

3. Install the required Appium drivers:
```bash
appium driver install uiautomator2
```

4. Update the `config.yaml` file with your device and Appium settings

5. Restore/Install NuGet packages:
```bash
dotnet restore
```

## Running Tests

To run all tests from terminal:

```bash
dotnet test
```

To run a specific test from terminal:

```bash
dotnet test --filter "Name=LoginWithValidCredentials"
```


## Key Features

1. **YAML Configuration**: Uses YAML for configuration with support for comments and hierarchical structure
2. **Parallel Test Execution**: TODO: NUnit supports parallel test execution for faster test runs we will 
3. **Improved Error Handling**: Better error handling for Appium server and driver issues
4. **Session Management**: Automatic session recovery if the Appium session becomes invalid
5. **Logging**: Comprehensive logging using Microsoft.Extensions.Logging

## Page Objects

Page objects represent screens in the application and provide methods to interact with them. All page objects inherit from `BasePage` which provides common functionality.

## Writing Tests

Tests are written using NUnit and inherit from `BaseTest` which provides common setup and teardown functionality.

## Running Tests in VS Code IDE

To run and debug tests individually from within VS Code, the recommended extension is:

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


## .NET SDK Management

### List installed .NET SDKs and runtimes
```bash
dotnet --list-sdks
```

```bash
dotnet --list-runtimes
```

## ADB Commands

### Kill ADB server
```bash
adb kill-server
```

### Start ADB server
```bash
adb start-server
```

### List connected devices
```bash
adb devices
```

## Common Development Commands

### Build the project
```bash
dotnet build
```

### Clean build artifacts
```bash
dotnet clean
```

### Run tests with verbose output
```bash
dotnet test --verbosity normal
```
