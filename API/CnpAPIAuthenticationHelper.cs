using System;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Collections.Generic;

namespace MTIDriverAppTestAutomation.Tests
{
    public static class AuthenticationHelper
    {
        private static string? _cachedToken;
        private static string _storageStatePath = "../auth-storage-state.json";
        // private static DateTime? _tokenExpiryTime;
        private static readonly TimeSpan TokenRefreshThreshold = TimeSpan.FromMinutes(5); // Refresh if less than 5 minutes remaining

        /// <summary>
        /// Authenticates with 13cabs website and saves storage state
        /// </summary>
        /// <param name="username">Username for authentication (optional, will use .env if not provided)</param>
        /// <param name="password">Password for authentication (optional, will use .env if not provided)</param>
        /// <returns>JWT token string extracted from storage state</returns>
        public static async Task<string?> AuthenticateAndSaveStorageStateAsync(string? username = null, string? password = null)
        {
            // Load credentials from .env file if not provided
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                DispatchSoapApiClient.Utils.ConfigurationHelper.LoadEnvironmentVariables();
                username ??= DispatchSoapApiClient.Utils.ConfigurationHelper.GetUsername13Cabs();
                password ??= DispatchSoapApiClient.Utils.ConfigurationHelper.GetPassword13Cabs();

                TestContext.Out.WriteLine($"Using credentials from .env file for user: {username}");
            }

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false, // Set to true for headless mode
                SlowMo = 1000 // Slow down for debugging
            });

            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            try
            {
                // Get base URL from .env file
                var baseUrl = DispatchSoapApiClient.Utils.ConfigurationHelper.GetBaseUrl13Cabs();
                TestContext.Out.WriteLine($"Navigating to 13cabs booking website: {baseUrl}");
                await page.GotoAsync(baseUrl);

                // Look for login elements
                TestContext.Out.WriteLine("Looking for login elements...");
                var loginDialogButtonSelector = "span:has-text('Log in')";
                await page.WaitForSelectorAsync(loginDialogButtonSelector, new PageWaitForSelectorOptions { Timeout = 10000 });
                await page.ClickAsync(loginDialogButtonSelector);

                // Fill in credentials
                var emailSelector = "input[type='email'], input[name*='email'], input[name*='username'], input[placeholder*='email']";
                await page.WaitForSelectorAsync(emailSelector, new PageWaitForSelectorOptions { Timeout = 10000 });

                TestContext.Out.WriteLine("Filling in username...");
                await page.FillAsync(emailSelector, username);

                var passwordSelector = "input[type='password'], input[name*='password']";
                await page.FillAsync(passwordSelector, password);

                TestContext.Out.WriteLine("Clicking login button...");
                var loginButtonSelector = "button:has-text('Log in')";
                await page.ClickAsync(loginButtonSelector);

                // Wait for login to complete
                await Task.Delay(15000); // Wait 15 seconds for login to process

                // Verify login success
                var loginElements = await page.QuerySelectorAllAsync(loginDialogButtonSelector);
                Assert.That(loginElements.Count, Is.EqualTo(0), "Login button should not be present after successful login");

                TestContext.Out.WriteLine("Login completed, saving storage state...");

                // Save storage state to local file on system
                var storageStateContent = await context.StorageStateAsync();
                await File.WriteAllTextAsync(_storageStatePath, storageStateContent);

                TestContext.Out.WriteLine($"Storage state saved to: {_storageStatePath}");

                // Extract bearer token from storage state
                var bearerToken = ExtractBearerTokenFromStorageState();
                if (!string.IsNullOrEmpty(bearerToken))
                {
                    _cachedToken = bearerToken;
                    TestContext.Out.WriteLine("Bearer token extracted and cached successfully");
                }

                return bearerToken;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Authentication failed: {ex.Message}");

                // Take screenshot for debugging
                await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = "authentication-error.png",
                    FullPage = true
                });

                throw;
            }
        }

        /// <summary>
        /// Extracts bearer token from saved storage state file
        /// Specifically looks for authToken field and extracts idToken from its value
        /// </summary>
        /// <returns>Bearer token string (idToken)</returns>
        public static string? ExtractBearerTokenFromStorageState()
        {
            try
            {
                if (!File.Exists(_storageStatePath))
                {
                    TestContext.Out.WriteLine("Storage state file not found");
                    return null;
                }

                var storageStateContent = File.ReadAllText(_storageStatePath);
                TestContext.Out.WriteLine($"Storage state content loaded successfully from: {_storageStatePath}");
                var storageState = JsonDocument.Parse(storageStateContent);

                // Check localStorage for authToken field
                if (storageState.RootElement.TryGetProperty("origins", out var origins))
                {
                    foreach (var origin in origins.EnumerateArray())
                    {
                        if (origin.TryGetProperty("localStorage", out var localStorage))
                        {
                            foreach (var item in localStorage.EnumerateArray())
                            {
                                if (item.TryGetProperty("name", out var name) &&
                                    item.TryGetProperty("value", out var value))
                                {
                                    var keyName = name.GetString();
                                    var tokenValue = value.GetString();

                                    // Look specifically for authToken field
                                    if (!string.IsNullOrEmpty(keyName) && keyName.Equals("authToken", StringComparison.OrdinalIgnoreCase))
                                    {
                                        TestContext.Out.WriteLine($"Found authToken field in localStorage");

                                        if (!string.IsNullOrEmpty(tokenValue) && tokenValue.StartsWith("{"))
                                        {
                                            try
                                            {
                                                var authTokenJson = JsonDocument.Parse(tokenValue);

                                                // Extract idToken from authToken JSON
                                                if (authTokenJson.RootElement.TryGetProperty("idToken", out var idTokenElement))
                                                {
                                                    var idToken = idTokenElement.GetString();
                                                    if (!string.IsNullOrEmpty(idToken) && idToken.StartsWith("eyJ"))
                                                    {
                                                        TestContext.Out.WriteLine("Successfully extracted idToken from authToken");
                                                        TestContext.Out.WriteLine($"idToken preview: {idToken.Substring(0, Math.Min(50, idToken.Length))}...");
                                                        return idToken;
                                                    }
                                                }

                                                TestContext.Out.WriteLine("authToken found but no valid idToken inside");
                                            }
                                            catch (Exception ex)
                                            {
                                                TestContext.Out.WriteLine($"Error parsing authToken JSON: {ex.Message}");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                TestContext.Out.WriteLine("No authToken field found in storage state");
                return null;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Error extracting bearer token from storage state: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Creates an API request context with bearer token from storage state
        /// </summary>
        public static async Task<IAPIRequestContext> CreateAuthenticatedApiContextAsync(IPlaywright playwright, string? baseUrl = null)
        {
            // Use API_BASE_URL_13CABS from .env if no baseUrl provided
            baseUrl ??= DispatchSoapApiClient.Utils.ConfigurationHelper.GetApiBaseUrl13Cabs();

            // First try to get bearer token from storage state
            var bearerToken = ExtractBearerTokenFromStorageState();

            TestContext.Out.WriteLine("################### token: " + bearerToken);

            if (!string.IsNullOrEmpty(bearerToken))
            {
                TestContext.Out.WriteLine("Creating API context with bearer token from storage state");

                var headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {bearerToken}",
                    ["Content-Type"] = "application/json",
                };

                var context = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
                {
                    BaseURL = baseUrl,
                    IgnoreHTTPSErrors = true,
                    ExtraHTTPHeaders = headers
                });

                return context;
            }
            else if (File.Exists(_storageStatePath))
            {
                TestContext.Out.WriteLine("Creating API context with storage state (no bearer token found)");

                var context = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
                {
                    BaseURL = baseUrl,
                    IgnoreHTTPSErrors = true,
                    StorageStatePath = _storageStatePath
                });

                return context;
            }
            else
            {
                TestContext.Out.WriteLine("No storage state or bearer token found, creating basic API context");

                var context = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
                {
                    BaseURL = baseUrl,
                    IgnoreHTTPSErrors = true
                });

                return context;
            }
        }

        /// <summary>
        /// Gets the cached bearer token
        /// </summary>
        public static string? GetCachedBearerToken()
        {
            return _cachedToken ?? ExtractBearerTokenFromStorageState();
        }

        /// <summary>
        /// Creates standard headers with bearer token for REST API requests
        /// </summary>
        public static Dictionary<string, string> CreateBearerHeaders()
        {
            var bearerToken = GetCachedBearerToken();

            if (string.IsNullOrEmpty(bearerToken))
            {
                throw new InvalidOperationException("No bearer token available. Please authenticate first using AuthenticateAndSaveStorageStateAsync()");
            }

            return new Dictionary<string, string>
            {
                ["Authorization"] = $"Bearer {bearerToken}",
                ["Content-Type"] = "application/json",
            };
        }

        /// <summary>
        /// Checks if the storage state file exists and is recent enough (less than 1 hour 55 minutes old)
        /// </summary>
        /// <returns>True if storage state is valid and recent</returns>
        public static bool IsStorageStateValid()
        {
            try
            {
                if (!File.Exists(_storageStatePath))
                {
                    TestContext.Out.WriteLine("Storage state file does not exist");
                    return false;
                }

                var fileInfo = new FileInfo(_storageStatePath);
                var fileAge = DateTime.Now - fileInfo.LastWriteTime;
                var maxAge = TimeSpan.FromMinutes(115); // 1 hour 55 minutes (5 minutes before 2-hour expiry)

                TestContext.Out.WriteLine($"Storage state file age: {fileAge.TotalMinutes:F1} minutes");
                TestContext.Out.WriteLine($"Max allowed age: {maxAge.TotalMinutes} minutes");

                if (fileAge > maxAge)
                {
                    TestContext.Out.WriteLine("Storage state file is too old, needs refresh");
                    return false;
                }

                // Also check if we can extract a valid token
                var token = ExtractBearerTokenFromStorageState();
                if (string.IsNullOrEmpty(token))
                {
                    TestContext.Out.WriteLine("No valid token found in storage state");
                    return false;
                }

                TestContext.Out.WriteLine("Storage state is valid and recent");
                return true;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Error checking storage state validity: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Gets a valid JWT token, creating a new one if needed
        /// This method implements smart token management with time-based refresh
        /// </summary>
        /// <returns>Valid JWT token</returns>
        public static async Task<string> GetValidTokenAsync()
        {
            // Check if we have a cached token that's still valid
            if (!string.IsNullOrEmpty(_cachedToken) && IsStorageStateValid())
            {
                TestContext.Out.WriteLine("Using cached token (storage state is still valid)");
                return _cachedToken;
            }

            // Check if storage state exists and is recent enough
            if (IsStorageStateValid())
            {
                var token = ExtractBearerTokenFromStorageState();
                if (!string.IsNullOrEmpty(token))
                {
                    _cachedToken = token;
                    TestContext.Out.WriteLine("Extracted token from existing valid storage state");
                    return token;
                }
            }

            // Need to authenticate and get a new token
            TestContext.Out.WriteLine("Storage state is invalid or expired, authenticating to get new token...");
            var newToken = await AuthenticateAndSaveStorageStateAsync();

            if (string.IsNullOrEmpty(newToken))
            {
                throw new InvalidOperationException("Failed to obtain a valid authentication token");
            }

            _cachedToken = newToken;
            TestContext.Out.WriteLine("Successfully obtained new authentication token");
            return newToken;
        }

    }
}
