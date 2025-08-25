# MTI Driver App Test Automation (.NET)

This project is a .NET C# conversion of the Java-based MTI Driver App Test Automation framework. It uses Appium for mobile test automation and NUnit as the test framework.

## Table of Contents
- [Project Structure](#project-structure)
- [Configuration](#configuration)
- [User-Specific Configuration](#user-specific-configuration)
- [Prerequisites](#prerequisites)
- [Setup](#setup)
- [.NET SDK Version Management](#net-sdk-version-management)
- [Running Tests](#running-tests)
- [Key Features](#key-features)
- [Page Objects](#page-objects)
- [Writing Tests](#writing-tests)
- [Running Tests in VS Code IDE](#running-tests-in-vs-code-ide)
- [.NET SDK Management](#net-sdk-management)
- [ADB Commands](#adb-commands)
- [Common Development Commands](#common-development-commands)
- [Troubleshooting](#troubleshooting)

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

## User-Specific Configuration

The MTI Driver App Test Automation suite supports user-specific configuration files. This allows multiple team members to work with the same codebase while maintaining their own device and environment settings.

### How It Works

The `ConfigManager` automatically looks for configuration files in this priority order:

1. **Explicit specification** - Via `TEST_CONFIG_FILE` environment variable or `.env` file (highest priority)
2. **`TestData/config-[username].yaml`** - Your personal configuration file
3. **`TestData/config.yaml`** - Default/fallback configuration file (lowest priority)

**Important:** If `TEST_CONFIG_FILE` is specified (either as environment variable or in .env file), that file will be used regardless of whether user-specific or default config files exist.

Where `[username]` is your Windows username (e.g., `config-john.yaml`, `config-mary.yaml`).

### Multiple Ways to Specify Config Files

#### Method 1: Automatic User-Specific (Recommended)
The system automatically uses `config-[your-username].yaml` if it exists.

#### Method 2: Environment Variable
Set the `TEST_CONFIG_FILE` environment variable to specify exactly which config file to use:

**Windows Command Prompt:**
```cmd
set TEST_CONFIG_FILE=config-staging.yaml
dotnet test
```

**Windows PowerShell:**
```powershell
$env:TEST_CONFIG_FILE="config-staging.yaml"
dotnet test
```

**For specific test runs:**
```cmd
set TEST_CONFIG_FILE=config-john.yaml && dotnet test --filter "Category=API"
```

#### Method 3: .env File Configuration
You can also set `TEST_CONFIG_FILE` in your `.env` file for persistent configuration:

**Edit `.env` file:**
```env
# Uncomment and set your preferred config file
TEST_CONFIG_FILE=config-staging.yaml
```

This method is convenient because:
- The setting persists across terminal sessions
- No need to set environment variables each time
- Can be easily toggled by commenting/uncommenting the line
- Environment variables still take priority if set

**Note:** Environment variables have higher priority than `.env` file settings.

#### Method 4: Different Configs for Different Environments
You can create environment-specific configs:
- `config-dev.yaml` - Development environment
- `config-staging.yaml` - Staging environment  
- `config-prod.yaml` - Production environment
- `config-integration.yaml` - Integration testing

Then specify which one to use:
```cmd
set TEST_CONFIG_FILE=config-staging.yaml
dotnet test
```

### Setting Up Your Configuration

#### Step 1: Create Your Personal Config File

1. Copy `TestData/config-example.yaml` 
2. Rename it to `TestData/config-[your-username].yaml`
   - Example: `config-john.yaml` if your username is "john"
   - Example: `config-mary.yaml` if your username is "mary"

#### Step 2: Update Your Settings

Edit your personal config file and update these key sections:

**Device Configuration**
```yaml
Device:
  Platform: Android                    # Your platform
  Name: Samsung Tab Active3            # YOUR device name/model
  Version: 13                          # YOUR Android/iOS version
```

#### Step 3: Run Your Tests

Once your personal config file is created, the system will automatically use it when you run tests. You'll see a log message indicating which config file is being loaded.

### Benefits

✅ **Personal Settings**: Each team member can have their own device and credential settings  
✅ **Version Control**: All config files are tracked in Git for team collaboration  
✅ **Easy Sharing**: Team members can reference each other's configurations  
✅ **Fallback Support**: If your personal config doesn't exist, it falls back to the default  
✅ **No Conflicts**: Multiple people can work on the same codebase simultaneously  

### Example Team Setup

```
TestData/
├── config.yaml              # template configuration
├── config-example.yaml      # Template for new users
├── config-john.yaml         # John's personal settings
├── config-mary.yaml         # Mary's personal settings
├── config-alex.yaml         # Alex's personal settings
└── config-sarah.yaml        # Sarah's personal settings
```

### Configuration Troubleshooting

**Config File Not Found**
If you see an error about configuration file not found:
1. Check that your file is named correctly: `config-[your-exact-username].yaml`
2. Ensure the file is in the `TestData/` directory

**Wrong Settings Being Used**
If the wrong settings are being loaded:
1. Check the log output to see which config file is being used
2. Verify your username matches the filename exactly
3. Ensure your personal config file exists and is valid YAML

**Sharing Configurations**
To share your configuration with a team member:
1. Commit your `config-[username].yaml` file to Git
2. Other team members can copy your settings to their own config file
3. Or they can temporarily rename your file to match their username for testing

### Configuration Best Practices

1. **Keep Sensitive Data Secure**: While config files are in version control, avoid putting highly sensitive credentials in them
2. **Document Changes**: Add comments to your config file explaining any special settings
3. **Regular Updates**: Keep your config file updated as your test environment changes
4. **Team Communication**: Let team members know when you add new configuration options

### Practical Configuration Examples

**Scenario 1: Personal Development**
```cmd
# John creates his personal config
copy TestData\config-example.yaml TestData\config-john.yaml
# Edit config-john.yaml with his device settings
# Run tests - automatically uses config-john.yaml
dotnet test
```

**Scenario 2: Testing Different Environments**
```cmd
# Test against staging environment
set TEST_CONFIG_FILE=config-staging.yaml
dotnet test --filter "Category=API"

# Test against production environment  
set TEST_CONFIG_FILE=config-prod.yaml
dotnet test --filter "Category=Smoke"
```

**Scenario 3: Team Member Testing Another's Config**
```cmd
# Mary wants to test with John's device settings
set TEST_CONFIG_FILE=config-john.yaml
dotnet test --filter "TestName~Device"
```

**Scenario 4: CI/CD Pipeline**
```cmd
# In build pipeline, specify environment-specific config
set TEST_CONFIG_FILE=config-ci.yaml
dotnet test --logger trx --results-directory TestResults
```

**Scenario 5: Multiple Device Testing**
```cmd
# Test with different devices in sequence
set TEST_CONFIG_FILE=config-tablet1.yaml && dotnet test
set TEST_CONFIG_FILE=config-tablet2.yaml && dotnet test  
set TEST_CONFIG_FILE=config-phone1.yaml && dotnet test
```

## Prerequisites
- Git for windows (version control)
- .NET 9.0 SDK (for building and running C#tests)
- Node.js (for running Appium Server)
- Appium Server (for mobile automation)
- Android SDK (for Android device management e.g ADB) 


## Setup

1. Download and install [Git](https://git-scm.com/downloads/win)
   
   **Note:** Optional - Select GitBash as your terminal while installing git

2. Download and Install the [.NET 9.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

3. Download and Install [Node.js](https://nodejs.org/en/download)

4. Install Appium globally: In your command/bash/PowerShell terminal run below command
```bash
npm install -g appium
```

5. Install the required Appium drivers:
```bash
appium driver install uiautomator2
```

7. Download and install [android SDK](https://developer.android.com/studio) here is the [screenshot to download exe](Docs/ANDROID_SDK.png) and setup Environment variable as per screenshot ![Android SDK Environment Variables](Docs/ANDROID_SDK_ENVIRONMENT.png)

8. Clone repo from Azure DevOps in your working folder
   
   Navigate to desired folder using terminal:
   ```bash
   git clone https://a2baustralia@dev.azure.com/a2baustralia/QA%20DevOps/_git/MTIDriverAppTestAutomation
   ```

9. Download and install [Visual Studio Code](https://code.visualstudio.com/download) or [Visual Studio](https://visualstudio.microsoft.com/)

10. Open MTIDriverAppTestAutomation folder in VS code or Visual studio

11. Restore/Install NuGet packages:
```bash
dotnet restore
```

10. Update the `config.yaml` file with your device and other test data settings. 

## .NET SDK Version Management 

### ⚠️ **CRITICAL: Visual Studio SDK Conflict Issue when building project using Visual Studio**

**This project requires .NET 9.0 SDK specifically.** Visual Studio installations often include different .NET SDK versions that can cause build failures.

### **Common Error When Using Wrong SDK Version:**
```
error : Could not resolve SDK "Microsoft.NET.Sdk"
error : The NuGetSdkResolver did not resolve this SDK because there was no version specified
error MSB4276: The default SDK resolver failed to resolve SDK "Microsoft.NET.Sdk" because directory "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Sdks\Microsoft.NET.Sdk\Sdk" did not exist
error MSB4236: The SDK 'Microsoft.NET.Sdk' specified could not be found
```

### **Step 1: Check Current .NET SDK Versions**

First, verify what .NET SDKs are currently installed:

```bash
# List all installed .NET SDKs
dotnet --list-sdks

# Check current .NET version being used
dotnet --version

# Get detailed .NET information
dotnet --info
```

**Expected Output for Correct Setup:**
```
9.0.xxx [C:\Program Files\dotnet\sdk]
```

### **Step 2: Identify and Remove Conflicting SDKs**

#### **Option A: Uninstall via Control Panel (Recommended)**
1. Open **Control Panel** → **Programs and Features**
2. Look for entries like:
   - "Microsoft .NET SDK 8.x.x"
   - Any .NET SDK version that is NOT 9.0.x
3. **Uninstall all non-9.0 SDK versions**

#### **Option B: Uninstall via Visual Studio Installer**
1. Open **Visual Studio Installer**
2. Click **Modify** on your Visual Studio installation
3. Go to **Individual Components** tab
4. Uncheck any .NET SDK versions that are not 9.0
5. Click **Modify** to apply changes


4. Verify the setup:

```bash
# Should show only 9.0.x version
dotnet --list-sdks

# Should show 9.0.x
dotnet --version

# Verify project builds correctly
dotnet build

# Verify tests can run
dotnet test --dry-run
```

### **Step 5: Set Environment Variables (If Needed)**

If you still encounter issues, manually set the .NET path:

**Windows Environment Variables:**
```
DOTNET_ROOT=C:\Program Files\dotnet\
PATH=%PATH%;C:\Program Files\dotnet\
```

### **Step 6: IDE Configuration**

#### **For Visual Studio Code:**
- Install **C# Dev Kit** extension (recommended)
- Restart VS Code after .NET SDK installation
- The extension should automatically detect .NET 9.0

#### **For Visual Studio:**
- Ensure Visual Studio 2022 (version 17.8 or later) for .NET 9.0 support
- If using older Visual Studio, update to latest version
- Restart Visual Studio after .NET SDK changes

### **Verification Commands Summary**

Run these commands to ensure everything is working:

```bash
# 1. Check SDK version
dotnet --version

# 1. Get detailed .NET information about sdk and runtime
dotnet --info

# 2. List all SDKs (should only show 9.0.x)
dotnet --list-sdks

# 2. List all runtimes (should show .NET 9.0.x)
dotnet --list-runtimes

# 3. Build project
dotnet build

# 4. Restore packages
dotnet restore

# 5. Force restore packages
dotnet restore --force

# 6. Clean project
dotnet clean

# 7. (Optional) Clear NuGet cache to resolve package issues
# This step is helpful if you encounter restore errors or corrupted cache.
dotnet nuget locals all --clear

# 8. List all tests
dotnet test --list-tests
```

### **Important Notes:**

- **Always use standalone .NET SDK** rather than Visual Studio bundled versions
- **Restart your IDE and terminal** after making SDK changes
- **This project will NOT work** with .NET 6, 7, or 8 SDKs
- **Multiple SDK versions can coexist**, but ensure 9.0 is the default

## Running Tests

To run all tests from terminal:

```bash
dotnet test
```

To run a specific test from terminal:

```bash
dotnet test --filter "Name=LoginWithValidCredentials"
```

```bash
dotnet test --filter "ClassName~DispatchSoapApiClientPlaywrightTests"
```

```bash
dotnet test --filter "Category=Authentication"
```

## Running Tests in VS Code IDE

To run and debug tests individually from within VS Code, the recommended extension is:

**C# Dev Kit**: Microsoft's official extension for C# development in VS Code with comprehensive test runner capabilities.
- Install from VS Code Marketplace: [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)
- Key features:
  - Integrated test explorer for discovering and running individual tests
  - Debugging support for tests
  - IntelliSense and code navigation

After installing C# Dev Kit:
1. Open the "Testing" option from the VS Code activity bar (breaker icon) and select "Test in Project"
2. The extension will automatically discover NUnit tests in your project
3. Navigate to the test you want to run
4. Click the "Run Test" button next to the test name or right-click for more options
5. To debug a test, right-click on it and select "Debug Test"
6. View test results directly in the VS Code interface

## Optional : Install C# extension if you ar eusing VS code not required for Visual Studio

## Key Features

1. **YAML Configuration**: Uses YAML for configuration with support for comments and hierarchical structure
2. **Parallel Test Execution**: NUnit supports parallel test execution for faster test runs (can be configured in future releases) TODO:
3. **Improved Error Handling**: Better error handling for Appium server and driver issues
4. **Session Management**: Automatic session recovery if the Appium session becomes invalid
5. **Logging**: Comprehensive logging using Microsoft.Extensions.Logging

## Page Objects

Page objects represent screens in the application and provide methods to interact with them. All page objects inherit from `BasePage` which provides common functionality.

## Writing Tests

Tests are written using NUnit and inherit from `BaseTest` which provides common setup and teardown functionality.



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

## Configuration

The application uses environment variables for configuration. You must set up the following required environment variables:

### Environment Variables

Create a `.env` file in the project root with the following variables refer env-example:

```env
SOAP_API_BASE_URL=your_soap_service_url
SOAP_API_USERNAME=your_username
SOAP_API_PASSWORD=your_password
```


### Configuration Requirements

- **All environment variables are required** - the application will throw an `InvalidOperationException` if any are missing
- **No default values** - for security reasons, no hardcoded defaults are provided
- **Environment file loading** - the application automatically loads variables from the `.env` file

## Troubleshooting

### Common Issues and Solutions

**Issue: Appium server fails to start**
- Ensure Node.js is installed and accessible from command line
- Check if port 4723 is already in use: `netstat -an | findstr 4723`
- Try starting Appium manually: `appium --port 4723`

**Issue: Device not detected**
- Enable USB debugging on your Android device
- Check device connection: `adb devices`
- Restart ADB server: `adb kill-server && adb start-server`

**Issue: Tests fail with "Session not created" error**
- Verify device capabilities in `config.yaml` match your device
- Ensure the app package and activity names are correct
- Check if the device has sufficient storage space

**Issue: NuGet package restore fails**
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Restore packages: `dotnet restore --force`

**Issue: VS Code doesn't discover tests**
- Ensure C# Dev Kit extension is installed and enabled
- Reload VS Code window: `Ctrl+Shift+P` → "Developer: Reload Window"
- Check if the project builds successfully: `dotnet build`

**Issue: .NET SDK Resolution Error (Visual Studio Conflict)**
```
error : Could not resolve SDK "Microsoft.NET.Sdk"
error MSB4236: The SDK 'Microsoft.NET.Sdk' specified could not be found
```
- **Root Cause**: Visual Studio installed a different .NET SDK version than required (.NET 9.0)
- **Solution**: Follow the [.NET SDK Version Management](#net-sdk-version-management) section above
- **Quick Fix**: 
  1. Uninstall non-9.0 .NET SDKs via Control Panel
  2. Install standalone .NET 9.0 SDK
  3. Restart IDE and terminal
  4. Verify with `dotnet --version`

**Issue: Multiple .NET SDK versions causing conflicts**
- Check installed versions: `dotnet --list-sdks`
- Ensure .NET 9.0.x is listed and is the default
- If multiple versions exist, ensure 9.0 is the highest version number
- Set DOTNET_ROOT environment variable if needed: `C:\Program Files\dotnet\`
