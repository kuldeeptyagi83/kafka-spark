using OpenQA.Selenium;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

namespace MTIDriverAppTestAutomation.Pages
{
    /// <summary>
    /// Page object for the Modules screen
    /// </summary>
    public class ModulesPage : BasePage
    {
        private static readonly new ILogger<ModulesPage> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<ModulesPage>();
        
        // Element locators
        private readonly By ModulesColumnTitle = By.XPath("//android.widget.TextView[@text='Config Module']");
        private readonly By ConfigModuleHeader = By.XPath("//android.widget.TextView[@text='Config Module']");
        private readonly By VersionHeader = By.XPath("//android.widget.TextView[@text='Version']");
        private readonly By ModulesButton = By.Id("mtdata_taxi_tablet.mtdata_taxi_tablet:id/ShowModulesSettingsButton");
        
        // Pattern to match fraction format (e.g., "123 / 456")
        private static readonly Regex FractionPattern = new Regex(@"\d+\s*/\s*\d+");
        
        // Pattern to match decimal format (e.g., "1.2" or "3.45")
        private static readonly Regex DecimalPattern = new Regex(@"\d+\.\d+");
        
        /// <summary>
        /// Constructor
        /// </summary>
        public ModulesPage() : base()
        {
            Logger.LogInformation("ModulesPage initialized");
        }
        
        /// <summary>
        /// Click on the Modules button to navigate to the Modules page
        /// </summary>
        public void ClickModulesButton()
        {
            Logger.LogInformation("Clicking Modules button");
            Driver.FindElement(ModulesButton).Click();
            Logger.LogInformation("Modules button clicked");
        }
        
        /// <summary>
        /// Check if Modules page is displayed
        /// </summary>
        /// <returns>true if Modules page is displayed, false otherwise</returns>
        public bool IsModulesPageDisplayed()
        {
            try
            {
                bool isDisplayed = IsElementDisplayed(ModulesColumnTitle);
                if (isDisplayed)
                {
                    Logger.LogInformation("Modules page is displayed");
                }
                else
                {
                    Logger.LogWarning("Modules page is not displayed");
                }
                return isDisplayed;
            }
            catch (Exception e)
            {
                Logger.LogWarning(e, "Modules page is not displayed");
                return false;
            }
        }
        
        /// <summary>
        /// Get all module rows from the table
        /// </summary>
        /// <returns>List of WebElements representing module rows</returns>
        private System.Collections.ObjectModel.ReadOnlyCollection<OpenQA.Selenium.Appium.AppiumElement> GetModuleRows()
        {
            // Find all rows in the table (excluding header row)
            var rows = Driver.FindElements(By.XPath(
                "//android.widget.TextView[@text='Config Module']/ancestor::android.view.ViewGroup/following-sibling::android.view.ViewGroup"));
            Logger.LogInformation("Found {RowCount} module rows", rows.Count);
            return rows;
        }
        
        /// <summary>
        /// Get module name and version for each row
        /// </summary>
        /// <returns>Dictionary of module names to their versions</returns>
        public Dictionary<string, string> GetModuleVersions()
        {
            var moduleVersions = new Dictionary<string, string>();
            var rows = GetModuleRows();
            
            foreach (var row in rows)
            {
                try
                {
                    var moduleNameElement = row.FindElement(By.XPath(".//android.widget.TextView[1]"));
                    var versionElement = row.FindElement(By.XPath(".//android.widget.TextView[2]"));
                    
                    string moduleName = moduleNameElement.Text;
                    string version = versionElement.Text;
                    
                    moduleVersions[moduleName] = version;
                    Logger.LogDebug("Module: {ModuleName}, Version: {Version}", moduleName, version);
                }
                catch (Exception e)
                {
                    Logger.LogWarning(e, "Failed to extract module information from row");
                }
            }
            
            return moduleVersions;
        }
        
        /// <summary>
        /// Check if a version string is in fraction format (e.g., "123 / 456")
        /// </summary>
        /// <param name="version">Version string to check</param>
        /// <returns>true if version is in fraction format, false otherwise</returns>
        private bool IsVersionInFractionFormat(string version)
        {
            return FractionPattern.IsMatch(version);
        }
        
        /// <summary>
        /// Check if a version string is in decimal format (e.g., "1.2" or "3.45")
        /// </summary>
        /// <param name="version">Version string to check</param>
        /// <returns>true if version is in decimal format, false otherwise</returns>
        private bool IsVersionInDecimalFormat(string version)
        {
            return DecimalPattern.IsMatch(version);
        }
        
        /// <summary>
        /// Verify all modules are loaded and none of the versions are in fraction or decimal format
        /// </summary>
        /// <returns>List of modules that are not fully loaded or have fraction/decimal versions</returns>
        public List<string> VerifyAllModulesLoaded()
        {
            Logger.LogInformation("Verifying all modules are loaded and no versions are in fraction or decimal format");
            var moduleVersions = GetModuleVersions();
            var problemModules = new List<string>();
            
            foreach (var entry in moduleVersions)
            {
                string moduleName = entry.Key;
                string version = entry.Value;
                
                // Check if version is in fraction format
                if (IsVersionInFractionFormat(version))
                {
                    string message = $"Module '{moduleName}' has version in fraction format: {version}";
                    Logger.LogWarning(message);
                    problemModules.Add(message);
                }
                // Check if version is in decimal format
                else if (IsVersionInDecimalFormat(version))
                {
                    string message = $"Module '{moduleName}' has version in decimal format: {version}";
                    Logger.LogWarning(message);
                    problemModules.Add(message);
                }
                // Check if version is "0" which might indicate not loaded
                else if ("0".Equals(version.Trim()))
                {
                    string message = $"Module '{moduleName}' may not be loaded, version is 0";
                    Logger.LogWarning(message);
                    problemModules.Add(message);
                }
            }
            
            if (problemModules.Count == 0)
            {
                Logger.LogInformation("All modules are properly loaded with whole number versions (no fractions or decimals)");
            }
            else
            {
                Logger.LogWarning("Found {ProblemCount} modules with loading issues", problemModules.Count);
            }
            
            return problemModules;
        }
        
        /// <summary>
        /// Verify all modules are loaded and none of the versions are in fraction or decimal format
        /// </summary>
        /// <returns>true if all modules are properly loaded with whole number versions, false otherwise</returns>
        public bool AreAllModulesProperlyLoaded()
        {
            return VerifyAllModulesLoaded().Count == 0;
        }
        
        /// <summary>
        /// Wait for all modules to be loaded (no fraction or decimal versions)
        /// </summary>
        /// <param name="timeoutSeconds">Maximum time to wait in seconds</param>
        /// <returns>true if all modules are properly loaded with whole number versions within timeout, false otherwise</returns>
        public bool WaitForAllModulesToLoad(int timeoutSeconds)
        {
            Logger.LogInformation("Waiting up to {TimeoutSeconds} seconds for all modules to load", timeoutSeconds);
            
            var startTime = DateTime.Now;
            var endTime = startTime.AddSeconds(timeoutSeconds);
            
            while (DateTime.Now < endTime)
            {
                if (AreAllModulesProperlyLoaded())
                {
                    var elapsedTime = (DateTime.Now - startTime).TotalSeconds;
                    Logger.LogInformation("All modules loaded successfully after {ElapsedSeconds} seconds", elapsedTime);
                    return true;
                }
                
                // Wait a bit before checking again
                Thread.Sleep(1000);
            }
            
            Logger.LogWarning("Timed out waiting for modules to load after {TimeoutSeconds} seconds", timeoutSeconds);
            return false;
        }
    }
}
