# Logging System Documentation

This document explains how to use the logging system in the MTIDriverAppTestAutomation project and how to view logs during debugging.

## Overview

The project uses a centralized logging system that writes logs to both the console and a file. This makes it easy to view logs during debugging and to analyze logs after test execution.

## Log Levels

The logging system supports the following log levels (from lowest to highest priority):

1. **Trace** - Very detailed logs, typically only enabled during development
2. **Debug** - Detailed information useful for debugging
3. **Information** - General information about application flow
4. **Warning** - Potential issues that don't prevent the application from working
5. **Error** - Errors that prevent a specific operation from working
6. **Critical** - Critical errors that prevent the application from working

By default, the logging system is configured to show logs at the **Information** level and above.

## How to Log Messages

To log messages in your code, follow these steps:

1. Add a logger field to your class:

```csharp
private static readonly ILogger _logger = LoggingConfig.CreateLogger<YourClassName>();
```

2. Use the logger to log messages:

```csharp
// Log a simple message
_logger.LogInformation("This is an information message");

// Log a warning
_logger.LogWarning("This is a warning message");

// Log an error with an exception
try
{
    // Some code that might throw an exception
}
catch (Exception ex)
{
    _logger.LogError(ex, "An error occurred");
}

// Log with structured data
_logger.LogInformation("User {UserId} performed {Action}", userId, action);
```

## Viewing Logs During Debugging

There are several ways to view logs during debugging:

### 1. Debug Console

When running tests in debug mode, log messages will appear in the Debug Console in Visual Studio Code.

### 2. Output Window

Log messages also appear in the Output window. You can select ".NET Core" from the dropdown to see the logs.

### 3. Log File

All logs are written to a file in the `Logs` directory. The file is named with the date and time of the test run, e.g., `test-run-20250621-184523.log`.

### 4. LogViewer Utility

The project includes a `LogViewer` utility class that makes it easy to view logs during debugging:

```csharp
// Show the path to the log file
LogViewer.ShowLogFilePath();

// Display the last 20 log entries in the Debug Console
LogViewer.ShowLastLogEntries(20);

// Open the log file in the default text editor
LogViewer.OpenLogFile();

// Add a debug breakpoint and show log information
LogViewer.DebugBreakpoint("Debug checkpoint reached");
```

## Example Usage

See the `LoggingExampleTest.cs` file for examples of how to use the logging system and the LogViewer utility.

## Best Practices

1. **Use the appropriate log level** for your messages:
   - Use `LogTrace` and `LogDebug` for detailed debugging information
   - Use `LogInformation` for general information about application flow
   - Use `LogWarning` for potential issues
   - Use `LogError` for errors
   - Use `LogCritical` for critical errors

2. **Include context in your log messages** to make them more useful:
   - Include relevant IDs, names, and other identifiers
   - Use structured logging with placeholders like `{UserId}` instead of string concatenation

3. **Log exceptions with context**:
   - Always include the exception object when logging an exception
   - Add context about what operation was being performed

4. **Don't log sensitive information** like passwords, tokens, or personal data

## Troubleshooting

If you're not seeing log messages during debugging:

1. Check that the log level is set appropriately in `LoggingConfig.cs`
2. Make sure you're using the correct log level for your messages
3. Check the log file to see if messages are being written there
4. Try using the `LogViewer.DebugBreakpoint()` method to see logs at a specific point
