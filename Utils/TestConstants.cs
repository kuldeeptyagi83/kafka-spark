using System;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Centralized constants class for the Driver App Test Automation project.
    /// This class provides a single source of truth for configuration values and constants
    /// used throughout the test framework.
    /// </summary>
    public static class TestConstants
    {
        private static readonly ConfigManager Config = ConfigManager.Instance;
        
        // Device configurations
        public static readonly string BluetoothTerminalName = Config.GetProperty("Bluetooth.TerminalName");
        
        // Driver credentials
        public static readonly string DefaultDriverNumber = Config.GetProperty("Default.DriverNumber", "11");
        public static readonly string DefaultDriverPin = Config.GetProperty("Default.DriverPin", "11");
        public static readonly string DefaultAdminPin = Config.GetProperty("Default.AdminPin", "445566");
        
        // Setup configurations
        public static readonly string SetupUri = Config.GetProperty("Setup.Uri", "auv-tcs-001.13cabs.com.au");
        public static readonly string SetupPort = Config.GetProperty("Setup.Port", "13162");
        public static readonly string SetupAssetId = Config.GetProperty("Setup.AssetId", "28041911");
        
        // App package
        public static readonly string AppPackage = Config.GetProperty("App.Package");
        
        // Timeouts
        public static readonly int DefaultTimeoutSeconds = Config.GetIntProperty("Test.ExplicitWait", 30);
        public static readonly int DefaultPollingIntervalMs = Config.GetIntProperty("Test.PollingInterval", 500);
    }
}
