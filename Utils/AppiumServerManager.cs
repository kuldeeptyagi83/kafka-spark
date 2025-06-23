using OpenQA.Selenium.Appium.Service;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using Microsoft.Extensions.Logging;

namespace MTIDriverAppTestAutomation.Utils
{
    public static class AppiumServerManager
    {
        private static readonly ILogger _logger = LoggingConfig.CreateLogger(typeof(AppiumServerManager));
        private static Process? _appiumProcess;
        private static Uri? _serviceUrl;
        
        public static Uri? ServiceUrl => _serviceUrl;
        
        public static void StartServer(string appiumJsPath = "appium", string serverIp = "127.0.0.1", int serverPort = 4723)
        {
            try
            {
                _serviceUrl = new Uri($"http://{serverIp}:{serverPort}");
                
                // Always use the global appium command
                string appiumExecutable = "appium";
                
                // If running on Windows, use appium.cmd
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    appiumExecutable = "appium.cmd";
                }
                
                _logger.LogInformation($"Using Appium executable: {appiumExecutable}");
                
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = appiumExecutable,
                    Arguments = $"--address {serverIp} --port {serverPort} --session-override --log-level info",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                
                _appiumProcess = new Process { StartInfo = psi };
                
                // Set up output handling to capture important logs
                _appiumProcess.OutputDataReceived += (sender, e) => 
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        // Only log important messages to avoid excessive logging
                        if (e.Data.Contains("error", StringComparison.OrdinalIgnoreCase) || 
                            e.Data.Contains("fail", StringComparison.OrdinalIgnoreCase) ||
                            e.Data.Contains("exception", StringComparison.OrdinalIgnoreCase) ||
                            e.Data.Contains("warn", StringComparison.OrdinalIgnoreCase) ||
                            e.Data.Contains("listening on", StringComparison.OrdinalIgnoreCase) ||
                            e.Data.Contains("appium server", StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogInformation($"Appium: {e.Data}");
                        }
                    }
                };
                
                _appiumProcess.ErrorDataReceived += (sender, e) => 
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        _logger.LogWarning($"Appium error: {e.Data}");
                    }
                };
                
                _appiumProcess.Start();
                _appiumProcess.BeginOutputReadLine();
                _appiumProcess.BeginErrorReadLine();
                
                _logger.LogInformation($"Starting Appium server on {serverIp}:{serverPort}");
                
                // Wait for server to start
                bool serverStarted = false;
                int maxRetries = 60; // Increase timeout to 60 seconds
                _logger.LogInformation($"Waiting up to {maxRetries} seconds for Appium server to start...");
                
                for (int i = 0; i < maxRetries; i++)
                {
                    if (IsServerRunning())
                    {
                        serverStarted = true;
                        _logger.LogInformation($"Appium server started successfully after {i+1} seconds");
                        break;
                    }
                    
                    if (i % 10 == 0 && i > 0)
                    {
                        _logger.LogInformation($"Still waiting for Appium server to start... ({i} seconds elapsed)");
                    }
                    
                    System.Threading.Thread.Sleep(1000);
                }
                
                if (!serverStarted)
                {
                    throw new Exception("Appium server failed to start within the timeout period");
                }
                
                _logger.LogInformation("Appium server started successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start Appium server");
                throw new Exception("Failed to start Appium server", ex);
            }
        }
        
        /// <summary>
        /// Checks if the Appium server is running by making a GET call to the status endpoint
        /// </summary>
        /// <returns>True if the server is running, false otherwise</returns>
        public static bool IsServerRunning()
        {
            try
            {
                // If _serviceUrl is null, we need to create a temporary one for checking
                if (_serviceUrl == null)
                {
                    // Use default values for checking
                    string serverIp = "127.0.0.1";
                    int serverPort = 4723;
                    
                    _logger.LogDebug($"ServiceUrl is null, using default values for checking: {serverIp}:{serverPort}");
                    return CheckServerStatusWithHttpGet(serverIp, serverPort);
                }
                
                return CheckServerStatusWithHttpGet(_serviceUrl.Host, _serviceUrl.Port);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error checking server status");
                return false;
            }
        }
        
        /// <summary>
        /// Makes a GET call to the Appium server status endpoint to check if it's running
        /// </summary>
        /// <param name="host">The host address of the Appium server</param>
        /// <param name="port">The port number of the Appium server</param>
        /// <returns>True if the server is running, false otherwise</returns>
        public static bool CheckServerStatusWithHttpGet(string host, int port)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10); // Increase timeout to 10 seconds
                    
                    // Log the URL we're trying to connect to
                    string statusUrl = $"http://{host}:{port}/status";
                    _logger.LogDebug($"Making GET call to Appium server status endpoint: {statusUrl}");
                    
                    // Try the new status endpoint first (Appium 2.x)
                    var response = client.GetAsync(statusUrl).Result;
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        string content = response.Content.ReadAsStringAsync().Result;
                        _logger.LogDebug($"Appium server status response: {content}");
                        return true;
                    }
                                       
                    _logger.LogWarning($"Appium server status check failed. Status code: {response.StatusCode}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error making GET call to check server status");
                return false;
            }
        }
        
        public static void StopServer()
        {
            if (_appiumProcess != null && !_appiumProcess.HasExited)
            {
                try
                {
                    _appiumProcess.Kill();
                    _appiumProcess.WaitForExit(5000);
                    _logger.LogInformation("Appium server stopped successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error stopping Appium server");
                }
                finally
                {
                    _appiumProcess.Dispose();
                    _appiumProcess = null!;
                }
            }
        }
    }
}
