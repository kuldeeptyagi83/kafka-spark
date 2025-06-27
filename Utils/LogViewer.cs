using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Extensions.Logging;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Utility class for viewing logs during debugging.
    /// </summary>
    public static class LogViewer
    {
        private static readonly ILogger _logger = LoggingConfig.CreateLogger(typeof(LogViewer));
        
        /// <summary>
        /// Opens the current log file in the default text editor.
        /// </summary>
        public static void OpenLogFile()
        {
            try
            {
                string logFilePath = LoggingConfig.GetLogFilePath();
                
                if (File.Exists(logFilePath))
                {
                    _logger.LogInformation("Opening log file: {LogFilePath}", logFilePath);
                    
                    // Use Process.Start to open the file with the default application
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = logFilePath,
                        UseShellExecute = true
                    });
                    
                    _logger.LogInformation("Log file opened successfully");
                }
                else
                {
                    _logger.LogWarning("Log file does not exist: {LogFilePath}", logFilePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open log file");
            }
        }
        
        /// <summary>
        /// Displays the path to the current log file in the Debug Console.
        /// </summary>
        public static void ShowLogFilePath()
        {
            string logFilePath = LoggingConfig.GetLogFilePath();
            _logger.LogInformation("Current log file path: {LogFilePath}", logFilePath);
            
            // Also output directly to Debug console for immediate visibility
            Debug.WriteLine($"Current log file path: {logFilePath}");
            Console.WriteLine($"Current log file path: {logFilePath}");
        }
        
        /// <summary>
        /// Displays the last N lines of the log file in the Debug Console.
        /// </summary>
        /// <param name="lineCount">Number of lines to display (default: 20)</param>
        public static void ShowLastLogEntries(int lineCount = 20)
        {
            try
            {
                string logFilePath = LoggingConfig.GetLogFilePath();
                
                if (File.Exists(logFilePath))
                {
                    string[] allLines = File.ReadAllLines(logFilePath);
                    int startIndex = Math.Max(0, allLines.Length - lineCount);
                    
                    _logger.LogInformation("Displaying last {LineCount} log entries", lineCount);
                    
                    // Output directly to Debug console
                    Debug.WriteLine($"=== Last {Math.Min(lineCount, allLines.Length)} log entries ===");
                    Console.WriteLine($"=== Last {Math.Min(lineCount, allLines.Length)} log entries ===");
                    
                    for (int i = startIndex; i < allLines.Length; i++)
                    {
                        Debug.WriteLine(allLines[i]);
                        Console.WriteLine(allLines[i]);
                    }
                    
                    Debug.WriteLine("=== End of log entries ===");
                    Console.WriteLine("=== End of log entries ===");
                }
                else
                {
                    _logger.LogWarning("Log file does not exist: {LogFilePath}", logFilePath);
                    Debug.WriteLine($"Log file does not exist: {logFilePath}");
                    Console.WriteLine($"Log file does not exist: {logFilePath}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show log entries");
                Debug.WriteLine($"Failed to show log entries: {ex.Message}");
                Console.WriteLine($"Failed to show log entries: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Adds a debug breakpoint in the code and displays log information.
        /// This method can be called during debugging to inspect logs at a specific point.
        /// </summary>
        /// <param name="message">Optional message to log</param>
        public static void DebugBreakpoint(string message = "Debug breakpoint reached")
        {
            _logger.LogInformation(message);
            
            // Output directly to Debug console
            Debug.WriteLine($"=== {message} ===");
            Console.WriteLine($"=== {message} ===");
            
            // Show log file path
            ShowLogFilePath();
            
            // Show last 10 log entries
            ShowLastLogEntries(10);
            
            // Add a breakpoint here for debugging
            if (Debugger.IsAttached)
            {
                Debug.WriteLine("Debugger is attached. You can inspect variables now.");
                Console.WriteLine("Debugger is attached. You can inspect variables now.");
                Debugger.Break();
            }
        }
    }
}
