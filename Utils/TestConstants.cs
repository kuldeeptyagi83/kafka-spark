using System;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Configuration reader class for the Driver App Test Automation project.
    /// This class provides access to all configuration values from the YAML config file
    /// without hardcoded defaults, ensuring all values come from the configuration.
    /// </summary>
    public static class TestConstants
    {
        private static readonly ConfigManager Config = ConfigManager.Instance;
        
        #region Device Configuration
        /// <summary>
        /// Gets the device platform (Android/iOS) from config
        /// </summary>
        public static string DevicePlatform => Config.GetProperty("Device.Platform") 
            ?? throw new InvalidOperationException("Device.Platform not configured in config file");
            
        /// <summary>
        /// Gets the device name from config
        /// </summary>
        public static string DeviceName => Config.GetProperty("Device.Name") 
            ?? throw new InvalidOperationException("Device.Name not configured in config file");
            
        /// <summary>
        /// Gets the device version from config
        /// </summary>
        public static string DeviceVersion => Config.GetProperty("Device.Version") 
            ?? throw new InvalidOperationException("Device.Version not configured in config file");
        #endregion

        #region Application Configuration
        /// <summary>
        /// Gets the app package name from config
        /// </summary>
        public static string AppPackage => Config.GetProperty("App.Package") 
            ?? throw new InvalidOperationException("App.Package not configured in config file");
            
        /// <summary>
        /// Gets the app activity from config
        /// </summary>
        public static string AppActivity => Config.GetProperty("App.Activity") 
            ?? throw new InvalidOperationException("App.Activity not configured in config file");
        #endregion

        #region Driver Credentials
        /// <summary>
        /// Gets the default driver number from config
        /// </summary>
        public static string DefaultDriverNumber => Config.GetProperty("Default.DriverNumber") 
            ?? throw new InvalidOperationException("Default.DriverNumber not configured in config file");
            
        /// <summary>
        /// Gets the default driver PIN from config
        /// </summary>
        public static string DefaultDriverPin => Config.GetProperty("Default.DriverPin") 
            ?? throw new InvalidOperationException("Default.DriverPin not configured in config file");
            
        /// <summary>
        /// Gets the admin PIN from config
        /// </summary>
        public static string DefaultAdminPin => Config.GetProperty("Default.AdminPin") 
            ?? throw new InvalidOperationException("Default.AdminPin not configured in config file");
            
        /// <summary>
        /// Gets the vehicle identifier from config
        /// </summary>
        public static string Vehicle => Config.GetProperty("Default.Vehicle") 
            ?? throw new InvalidOperationException("Default.Vehicle not configured in config file");
        #endregion

        #region Setup Configuration
        /// <summary>
        /// Gets the setup URI from config
        /// </summary>
        public static string SetupUri => Config.GetProperty("Setup.Uri") 
            ?? throw new InvalidOperationException("Setup.Uri not configured in config file");
            
        /// <summary>
        /// Gets the setup port from config
        /// </summary>
        public static string SetupPort => Config.GetProperty("Setup.Port") 
            ?? throw new InvalidOperationException("Setup.Port not configured in config file");
            
        /// <summary>
        /// Gets the asset ID from config
        /// </summary>
        public static string SetupAssetId => Config.GetProperty("Setup.AssetId") 
            ?? throw new InvalidOperationException("Setup.AssetId not configured in config file");
            
        /// <summary>
        /// Gets the fleet ID from config
        /// </summary>
        public static string FleetId => Config.GetProperty("Setup.FleetId") 
            ?? throw new InvalidOperationException("Setup.FleetId not configured in config file");
        #endregion

        #region Bluetooth Configuration
        /// <summary>
        /// Gets the Bluetooth terminal name from config
        /// </summary>
        public static string BluetoothTerminalName => Config.GetProperty("Bluetooth.TerminalName") 
            ?? throw new InvalidOperationException("Bluetooth.TerminalName not configured in config file");
        #endregion

        #region Test Configuration
        /// <summary>
        /// Gets the implicit wait timeout in seconds from config
        /// </summary>
        public static int ImplicitWaitSeconds => Config.GetIntProperty("Test.ImplicitWait") == 0 
            ? throw new InvalidOperationException("Test.ImplicitWait not configured in config file") 
            : Config.GetIntProperty("Test.ImplicitWait");
            
        /// <summary>
        /// Gets the explicit wait timeout in seconds from config
        /// </summary>
        public static int ExplicitWaitSeconds => Config.GetIntProperty("Test.ExplicitWait") == 0 
            ? throw new InvalidOperationException("Test.ExplicitWait not configured in config file") 
            : Config.GetIntProperty("Test.ExplicitWait");
            
        /// <summary>
        /// Gets the polling interval in milliseconds from config
        /// </summary>
        public static int PollingIntervalMs => Config.GetIntProperty("Test.PollingInterval") == 0 
            ? throw new InvalidOperationException("Test.PollingInterval not configured in config file") 
            : Config.GetIntProperty("Test.PollingInterval");
            
        /// <summary>
        /// Gets whether to reinitialize driver for each test from config
        /// </summary>
        public static bool ReinitializeDriver => Config.GetBoolProperty("Test.ReinitializeDriver");
        #endregion

        #region Appium Configuration
        /// <summary>
        /// Gets the Appium server IP from config
        /// </summary>
        public static string AppiumServerIp => Config.GetProperty("Appium.ServerIp") 
            ?? throw new InvalidOperationException("Appium.ServerIp not configured in config file");
            
        /// <summary>
        /// Gets the Appium server port from config
        /// </summary>
        public static int AppiumServerPort => Config.GetIntProperty("Appium.ServerPort") == 0 
            ? throw new InvalidOperationException("Appium.ServerPort not configured in config file") 
            : Config.GetIntProperty("Appium.ServerPort");
            
        /// <summary>
        /// Gets the Appium JS path from config
        /// </summary>
        public static string AppiumJsPath => Config.GetProperty("Appium.JsPath") 
            ?? throw new InvalidOperationException("Appium.JsPath not configured in config file");
        #endregion

        #region API Test Data
        /// <summary>
        /// Gets the from location for API tests from config
        /// </summary>
        public static string FromLocation => Config.GetProperty("FromLocation") 
            ?? throw new InvalidOperationException("FromLocation not configured in config file");
            
        /// <summary>
        /// Gets the to location for API tests from config
        /// </summary>
        public static string ToLocation => Config.GetProperty("ToLocation") 
            ?? throw new InvalidOperationException("ToLocation not configured in config file");
            
        /// <summary>
        /// Gets the payment card ID for API tests from config
        /// </summary>
        public static string PaymentCardId => Config.GetProperty("PaymentCardId") 
            ?? throw new InvalidOperationException("PaymentCardId not configured in config file");
        #endregion

        #region Connection Strings
        /// <summary>
        /// Gets the test database connection string from config (with environment variable expansion)
        /// </summary>
        public static string TestDatabaseConnectionString => Config.GetProperty("ConnectionStrings.TestDatabase") 
            ?? throw new InvalidOperationException("ConnectionStrings.TestDatabase not configured in config file");
            
        /// <summary>
        /// Gets the .NET format database connection string from config (with environment variable expansion)
        /// </summary>
        public static string TestDatabaseDotNetConnectionString => Config.GetProperty("ConnectionStrings.TestDatabaseDotNet") 
            ?? throw new InvalidOperationException("ConnectionStrings.TestDatabaseDotNet not configured in config file");
        #endregion

        // Legacy properties for backward compatibility (deprecated - use specific properties above)
        [Obsolete("Use ExplicitWaitSeconds instead")]
        public static int DefaultTimeoutSeconds => ExplicitWaitSeconds;
        
        [Obsolete("Use PollingIntervalMs instead")]
        public static int DefaultPollingIntervalMs => PollingIntervalMs;
    }
}
