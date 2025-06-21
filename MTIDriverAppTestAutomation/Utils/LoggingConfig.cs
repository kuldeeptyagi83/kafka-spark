using Microsoft.Extensions.Logging;
using System;
using System.IO;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Centralized logging configuration for the application.
    /// Provides consistent logging setup across all components.
    /// </summary>
    public static class LoggingConfig
    {
        private static readonly string LogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        private static readonly string LogFilePath = Path.Combine(LogDirectory, $"test-run-{DateTime.Now:yyyyMMdd-HHmmss}.log");
        
        static LoggingConfig()
        {
            // Ensure log directory exists
            if (!Directory.Exists(LogDirectory))
            {
                Directory.CreateDirectory(LogDirectory);
            }
        }
        
        /// <summary>
        /// Creates a logger with standardized configuration for the specified type.
        /// </summary>
        /// <typeparam name="T">The type requesting the logger</typeparam>
        /// <returns>Configured ILogger instance</returns>
        public static ILogger<T> CreateLogger<T>()
        {
            return LoggerFactory.Create(builder =>
            {
                ConfigureLogging(builder);
            }).CreateLogger<T>();
        }
        
        /// <summary>
        /// Creates a logger with standardized configuration for the specified type.
        /// </summary>
        /// <param name="type">The type requesting the logger</param>
        /// <returns>Configured ILogger instance</returns>
        public static ILogger CreateLogger(Type type)
        {
            return LoggerFactory.Create(builder =>
            {
                ConfigureLogging(builder);
            }).CreateLogger(type);
        }
        
        /// <summary>
        /// Configures the logging builder with standardized settings.
        /// </summary>
        /// <param name="builder">The logging builder to configure</param>
        private static void ConfigureLogging(ILoggingBuilder builder)
        {
            // Add console logger
            builder.AddConsole(options =>
            {
                options.IncludeScopes = true;
                options.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
            });
            
            // Add file logger
            builder.AddProvider(new FileLoggerProvider(LogFilePath));
            
            // Set minimum log level
            builder.SetMinimumLevel(LogLevel.Information);
        }
        
        /// <summary>
        /// Gets the path to the current log file.
        /// </summary>
        /// <returns>The full path to the current log file</returns>
        public static string GetLogFilePath()
        {
            return LogFilePath;
        }
    }
    
    /// <summary>
    /// Custom file logger provider implementation.
    /// </summary>
    public class FileLoggerProvider : ILoggerProvider
    {
        private readonly string _filePath;
        
        public FileLoggerProvider(string filePath)
        {
            _filePath = filePath;
        }
        
        public ILogger CreateLogger(string categoryName)
        {
            return new FileLogger(_filePath, categoryName);
        }
        
        public void Dispose()
        {
            // No resources to dispose
        }
    }
    
    /// <summary>
    /// Custom file logger implementation.
    /// </summary>
    public class FileLogger : ILogger
    {
        private readonly string _filePath;
        private readonly string _categoryName;
        private static readonly object _lock = new object();
        
        public FileLogger(string filePath, string categoryName)
        {
            _filePath = filePath;
            _categoryName = categoryName;
        }
        
        public IDisposable BeginScope<TState>(TState state)
        {
            return null; // Scopes not implemented for file logger
        }
        
        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel >= LogLevel.Information;
        }
        
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }
            
            var message = formatter(state, exception);
            var logLevelString = GetLogLevelString(logLevel);
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            var logMessage = $"[{timestamp}] [{logLevelString}] [{_categoryName}] {message}";
            
            if (exception != null)
            {
                logMessage += Environment.NewLine + exception.ToString();
            }
            
            lock (_lock)
            {
                File.AppendAllText(_filePath, logMessage + Environment.NewLine);
            }
        }
        
        private string GetLogLevelString(LogLevel logLevel)
        {
            return logLevel switch
            {
                LogLevel.Trace => "TRACE",
                LogLevel.Debug => "DEBUG",
                LogLevel.Information => "INFO ",
                LogLevel.Warning => "WARN ",
                LogLevel.Error => "ERROR",
                LogLevel.Critical => "CRIT ",
                _ => "NONE "
            };
        }
    }
}
