using System;
using System.IO;
using Microsoft.Extensions.Logging;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Centralized utility for managing screenshot paths and directories
    /// </summary>
    public static class ScreenshotPathHelper
    {
        private static readonly ILogger Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger(typeof(ScreenshotPathHelper));
        private static readonly string BaseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly Lazy<string> _rootPath = new Lazy<string>(CalculateRootPath);
        private static readonly Lazy<string> _screenshotsDirectory = new Lazy<string>(CalculateScreenshotsDirectory);

        /// <summary>
        /// Gets the root path of the project (calculated once and cached)
        /// </summary>
        public static string RootPath => _rootPath.Value;

        /// <summary>
        /// Gets the screenshots directory path (calculated once and cached)
        /// </summary>
        public static string ScreenshotsDirectory => _screenshotsDirectory.Value;

        /// <summary>
        /// Calculate the root path by navigating up from the base directory
        /// </summary>
        private static string CalculateRootPath()
        {
            // Navigate up from bin/Debug/net6.0 (or similar) to the root directory
            string rootPath = Path.GetFullPath(Path.Combine(BaseDirectory, "../../../"));
            Logger.LogInformation("Calculated root path: {RootPath} (from base: {BaseDirectory})", rootPath, BaseDirectory);
            return rootPath;
        }

        /// <summary>
        /// Calculate the screenshots directory path
        /// </summary>
        private static string CalculateScreenshotsDirectory()
        {
            string screenshotsPath = Path.Combine(RootPath, "test-output/screenshots");
            Logger.LogInformation("Calculated screenshots directory: {ScreenshotsPath}", screenshotsPath);
            return screenshotsPath;
        }

        /// <summary>
        /// Ensure the screenshots directory exists
        /// </summary>
        public static void EnsureScreenshotsDirectoryExists()
        {
            var screenshotsDir = new DirectoryInfo(ScreenshotsDirectory);
            if (!screenshotsDir.Exists)
            {
                screenshotsDir.Create();
                Logger.LogInformation("Created screenshots directory: {Path}", screenshotsDir.FullName);
            }
        }

        /// <summary>
        /// Generate a full screenshot file path with timestamp
        /// </summary>
        /// <param name="screenshotName">Base name for the screenshot</param>
        /// <returns>Full path to the screenshot file</returns>
        public static string GenerateScreenshotPath(string screenshotName)
        {
            EnsureScreenshotsDirectoryExists();
            string fileName = $"{screenshotName}_{DateTimeOffset.Now.ToUnixTimeMilliseconds()}.png";
            string fullPath = Path.Combine(ScreenshotsDirectory, fileName);
            Logger.LogDebug("Generated screenshot path: {FullPath}", fullPath);
            return fullPath;
        }
    }
}
