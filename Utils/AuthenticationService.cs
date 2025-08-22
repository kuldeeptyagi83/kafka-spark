using System;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Playwright;
using MTIDriverAppTestAutomation.API;
using MTIDriverAppTestAutomation.Utils;
using MTIDriverAppTestAutomation.Tests;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Centralized authentication service for all API tests
    /// Handles both WebTelOps bearer tokens and CNP idTokens with storage state validation
    /// </summary>
    public static class AuthenticationService
    {
        /// <summary>
        /// Gets a valid WebTelOps bearer token
        /// </summary>
        public static async Task<string> GetWebTelOpsBearerTokenAsync()
        {
            TestContext.Out.WriteLine("=== Getting WebTelOps bearer token ===");

            // First, try to load existing valid token from file
            var existingTokenInfo = await LoadBearerTokenFromFileAsync(APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH);
            if (existingTokenInfo != null && !string.IsNullOrEmpty(existingTokenInfo.AccessToken))
            {
                TestContext.Out.WriteLine("✅ Bearer token loaded from file");
                return existingTokenInfo.AccessToken;
            }

            // Check if storage state exists and is recent enough
            string? accessToken = null;
            if (IsWebTelOpsStorageStateValid())
            {
                accessToken = ExtractWebTelOpsAccessTokenFromStorageState();
                TestContext.Out.WriteLine("✅ Access token extracted from existing WebTelOps storage state");
            }
            else
            {
                // No valid storage state, authenticate and get new access token
                TestContext.Out.WriteLine("WebTelOps storage state is invalid or expired, authenticating to get new access token...");
                accessToken = await AuthenticateWebTelOpsAndSaveStorageStateAsync();
            }

            if (!string.IsNullOrEmpty(accessToken))
            {
                // Get bearer token from Identity API and save to file
                var tokenInfo = await GetBearerTokenFromIdentityAPI(accessToken, APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH);
                if (tokenInfo != null && !string.IsNullOrEmpty(tokenInfo.AccessToken))
                {
                    var expiresAt = DateTimeOffset.FromUnixTimeSeconds(tokenInfo.Timestamp + tokenInfo.ExpiresIn).DateTime;
                    TestContext.Out.WriteLine($"✅ Bearer token obtained: {tokenInfo.AccessToken.Substring(0, Math.Min(50, tokenInfo.AccessToken.Length))}...");
                    TestContext.Out.WriteLine($"Token expires at: {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");
                    return tokenInfo.AccessToken;
                }
                else
                {
                    TestContext.Out.WriteLine("⚠️ Failed to obtain bearer token from Identity API.");
                    throw new InvalidOperationException("Failed to obtain WebTelOps bearer token from Identity API");
                }
            }
            else
            {
                TestContext.Out.WriteLine("⚠️ Failed to obtain access token from web.");
                throw new InvalidOperationException("Failed to obtain WebTelOps access token from web");
            }
        }

        /// <summary>
        /// Gets a valid CNP idToken
        /// </summary>
        public static async Task<string> GetCnpIdTokenAsync()
        {
            TestContext.Out.WriteLine("=== Getting CNP idToken ===");

            // Check if storage state exists and is recent enough
            if (IsCnpStorageStateValid())
            {
                var token = ExtractCnpIdTokenFromStorageState();
                if (!string.IsNullOrEmpty(token))
                {
                    TestContext.Out.WriteLine("✅ CNP idToken loaded from existing storage state");
                    return token;
                }
            }

            // Need to authenticate and get a new token
            TestContext.Out.WriteLine("CNP storage state is invalid or expired, authenticating to get new idToken...");
            var newToken = await AuthenticateCnpAndSaveStorageStateAsync();

            if (string.IsNullOrEmpty(newToken))
            {
                throw new InvalidOperationException("Failed to obtain a valid CNP idToken");
            }

            TestContext.Out.WriteLine("✅ Successfully obtained new CNP idToken");
            return newToken;
        }

        #region WebTelOps Authentication Methods

        /// <summary>
        /// Authenticates with WebTelOps website and saves storage state
        /// </summary>
        /// <returns>Access token string extracted from storage state</returns>
        private static async Task<string?> AuthenticateWebTelOpsAndSaveStorageStateAsync()
        {
            // Load credentials from .env file
            EnvironmentConfigManager.LoadEnvironmentVariables();
            var username = EnvironmentConfigManager.GetWebTelOpsUsername();
            var password = EnvironmentConfigManager.GetWebTelOpsPassword();

            TestContext.Out.WriteLine($"Using WebTelOps credentials from .env file for user: {username}");

            var webTelOpsBaseUrl = EnvironmentConfigManager.GetWebTelOpsBaseUrl();
            var loginUrl = $"{webTelOpsBaseUrl}/login";

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false, // Set to true for headless mode
            });

            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            try
            {
                TestContext.Out.WriteLine($"Navigating to WebTelOps login: {loginUrl}");
                await page.GotoAsync(loginUrl);

                var page1 = await page.RunAndWaitForPopupAsync(async () =>
                {
                    await page.GetByTestId("test-id-uicontainer-logincard-submit").ClickAsync();
                });

                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Enter your email, phone, or" }).ClickAsync();
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Enter your email, phone, or" }).FillAsync(username);
                await page1.GetByRole(AriaRole.Button, new() { Name = "Next" }).ClickAsync();

                // Handle "Use your password" button if it appears
                await HandleUsePasswordButtonAsync(page1);

                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).ClickAsync();
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync(password);
                await page1.GetByTestId("primaryButton").ClickAsync();
                await page1.GetByTestId("primaryButton").ClickAsync();
                await page1.CloseAsync();

                await Task.Delay(5000); // Wait for browser to sync storage state

                await Expect(page.GetByTestId("test-id-uicontainer-tabmenu-book").GetByRole(AriaRole.Paragraph)).ToContainTextAsync("Book");

                TestContext.Out.WriteLine("WebTelOps login completed, saving storage state...");

                // Save storage state to local file
                var storageStateContent = await context.StorageStateAsync();
                await File.WriteAllTextAsync(APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH, storageStateContent);

                TestContext.Out.WriteLine($"Storage state saved to: {APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH}");

                // Extract access token from storage state
                var accessToken = ExtractWebTelOpsAccessTokenFromStorageState();
                if (!string.IsNullOrEmpty(accessToken))
                {
                    TestContext.Out.WriteLine("Access token extracted successfully");
                }

                return accessToken;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"WebTelOps Authentication failed: {ex.Message}");

                // Take screenshot for debugging
                await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = "webtelops-authentication-error.png",
                    FullPage = true
                });

                throw;
            }
            finally
            {
                // Close browser - this automatically closes all contexts and pages
                try
                {
                    if (browser != null)
                    {
                        await browser.CloseAsync();
                        TestContext.Out.WriteLine("Browser closed successfully (contexts and pages closed automatically)");
                    }
                }
                catch (Exception ex)
                {
                    TestContext.Out.WriteLine($"Error closing browser: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Handles the "Use your password" button if it appears during WebTelOps authentication
        /// </summary>
        /// <param name="page">The page containing the authentication form</param>
        /// <returns>Task representing the async operation</returns>
        private static async Task HandleUsePasswordButtonAsync(IPage page)
        {
            try
            {
                var usePasswordByRole = page.GetByRole(AriaRole.Button, new() { Name = "Use your password" });
                if (await usePasswordByRole.IsVisibleAsync())
                {
                    TestContext.Out.WriteLine("Found 'Use your password' using GetByRole, clicking it");
                    await usePasswordByRole.ClickAsync(new LocatorClickOptions { Force = true });
                    await Task.Delay(500); // Add a short delay after force click
                    return;
                }
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Error handling 'Use your password' button: {ex.Message}");
            }
        }

        /// <summary>
        /// Extracts access token from saved WebTelOps storage state file
        /// Looks for AccessToken with credentialType "AccessToken" in localStorage
        /// </summary>
        /// <returns>Access token string</returns>
        private static string? ExtractWebTelOpsAccessTokenFromStorageState()
        {
            try
            {
                var storageStatePath = APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH;
                if (!File.Exists(storageStatePath))
                {
                    TestContext.Out.WriteLine("WebTelOps storage state file not found");
                    return null;
                }

                var storageStateContent = File.ReadAllText(storageStatePath);
                TestContext.Out.WriteLine($"WebTelOps storage state content loaded successfully from: {storageStatePath}");
                var storageState = JsonDocument.Parse(storageStateContent);

                // Check localStorage for AccessToken with credentialType "AccessToken"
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

                                    // Look for keys that contain "accesstoken" in the name
                                    if (!string.IsNullOrEmpty(keyName) && keyName.Contains("accesstoken", StringComparison.OrdinalIgnoreCase))
                                    {
                                        if (!string.IsNullOrEmpty(tokenValue) && tokenValue.StartsWith("{"))
                                        {
                                            try
                                            {
                                                var tokenJson = JsonDocument.Parse(tokenValue);

                                                // Check if this has credentialType "AccessToken"
                                                if (tokenJson.RootElement.TryGetProperty("credentialType", out var credentialTypeElement))
                                                {
                                                    var credentialType = credentialTypeElement.GetString();
                                                    if (credentialType == "AccessToken")
                                                    {
                                                        TestContext.Out.WriteLine($"Found AccessToken with credentialType: {credentialType}");

                                                        // Extract the secret (access token)
                                                        if (tokenJson.RootElement.TryGetProperty("secret", out var secretElement))
                                                        {
                                                            var accessToken = secretElement.GetString();
                                                            if (!string.IsNullOrEmpty(accessToken) && accessToken.StartsWith("eyJ"))
                                                            {
                                                                TestContext.Out.WriteLine("Successfully extracted AccessToken from WebTelOps storage state");
                                                                TestContext.Out.WriteLine($"AccessToken preview: {accessToken.Substring(0, Math.Min(50, accessToken.Length))}...");
                                                                return accessToken;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                TestContext.Out.WriteLine($"Error parsing token JSON for key {keyName}: {ex.Message}");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                TestContext.Out.WriteLine("No AccessToken with credentialType 'AccessToken' found in WebTelOps storage state");
                return null;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Error extracting access token from WebTelOps storage state: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Checks if the WebTelOps storage state file exists and is recent enough (less than 23 hours old)
        /// </summary>
        /// <returns>True if storage state is valid and recent</returns>
        private static bool IsWebTelOpsStorageStateValid()
        {
            return IsStorageStateValid(
                APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH,
                TimeSpan.FromHours(23), // 23 hours (1 hour before 24-hour expiry)
                "WebTelOps",
                ExtractWebTelOpsAccessTokenFromStorageState
            );
        }

        #endregion

        #region CNP Authentication Methods

        /// <summary>
        /// Authenticates with 13cabs website and saves storage state
        /// </summary>
        /// <param name="username">Username for authentication (optional, will use .env if not provided)</param>
        /// <param name="password">Password for authentication (optional, will use .env if not provided)</param>
        /// <returns>JWT token string extracted from storage state</returns>
        private static async Task<string?> AuthenticateCnpAndSaveStorageStateAsync(string? username = null, string? password = null)
        {
            // Load credentials from .env file if not provided
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                EnvironmentConfigManager.LoadEnvironmentVariables();
                username ??= EnvironmentConfigManager.GetUsername13Cabs();
                password ??= EnvironmentConfigManager.GetPassword13Cabs();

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
                var baseUrl = EnvironmentConfigManager.GetBaseUrl13Cabs();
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

                var triphistoryTabText = page.Locator("div:has-text('Trip History')").Nth(0);
                await Expect(triphistoryTabText).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions
                {
                    Timeout = 20000 // Timeout in milliseconds
                });

                TestContext.Out.WriteLine("Login completed, saving storage state...");

                await Task.Delay(5000); // Waiting 5 seconds for storage state to get sync with browser

                // Save storage state to local file on system
                var storageStateContent = await context.StorageStateAsync();
                await File.WriteAllTextAsync(APIConstants.AUTH_STORAGE_STATE_CNP_FILE_PATH, storageStateContent);

                TestContext.Out.WriteLine($"Storage state saved to: {APIConstants.AUTH_STORAGE_STATE_CNP_FILE_PATH}");

                // Extract idToken from storage state
                var idToken = ExtractCnpIdTokenFromStorageState();
                if (!string.IsNullOrEmpty(idToken))
                {
                    TestContext.Out.WriteLine("idToken extracted successfully");
                }

                return idToken;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"CNP Authentication failed: {ex.Message}");

                // Take screenshot for debugging
                await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = "cnp-authentication-error.png",
                    FullPage = true
                });

                throw;
            }
            finally
            {
                // Close browser - this automatically closes all contexts and pages
                try
                {
                    if (browser != null)
                    {
                        await browser.CloseAsync();
                        TestContext.Out.WriteLine("Browser closed successfully (contexts and pages closed automatically)");
                    }
                }
                catch (Exception ex)
                {
                    TestContext.Out.WriteLine($"Error closing browser: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Extracts idToken from saved CNP storage state file
        /// Specifically looks for authToken field and extracts idToken from its value
        /// </summary>
        /// <returns>idToken string</returns>
        private static string? ExtractCnpIdTokenFromStorageState()
        {
            try
            {
                var storageStatePath = APIConstants.AUTH_STORAGE_STATE_CNP_FILE_PATH;
                if (!File.Exists(storageStatePath))
                {
                    TestContext.Out.WriteLine("CNP storage state file not found");
                    return null;
                }

                var storageStateContent = File.ReadAllText(storageStatePath);
                TestContext.Out.WriteLine($"CNP storage state content loaded successfully from: {storageStatePath}");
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

                TestContext.Out.WriteLine("No authToken field found in CNP storage state");
                return null;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Error extracting idToken from CNP storage state: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Checks if the CNP storage state file exists and is recent enough (less than 1 hour 55 minutes old)
        /// </summary>
        /// <returns>True if storage state is valid and recent</returns>
        private static bool IsCnpStorageStateValid()
        {
            return IsStorageStateValid(
                APIConstants.AUTH_STORAGE_STATE_CNP_FILE_PATH,
                TimeSpan.FromMinutes(115), // 1 hour 55 minutes (5 minutes before 2-hour expiry)
                "CNP",
                ExtractCnpIdTokenFromStorageState
            );
        }

        /// <summary>
        /// Generic method to check if a storage state file exists, is recent enough, and contains a valid token
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <param name="maxAge">Maximum allowed age for the file</param>
        /// <param name="serviceName">Name of the service for logging purposes</param>
        /// <param name="tokenExtractor">Function to extract token from storage state</param>
        /// <returns>True if storage state is valid and recent</returns>
        private static bool IsStorageStateValid(string storageStatePath, TimeSpan maxAge, string serviceName, Func<string?> tokenExtractor)
        {
            try
            {
                if (!File.Exists(storageStatePath))
                {
                    TestContext.Out.WriteLine($"{serviceName} storage state file does not exist");
                    return false;
                }

                var fileInfo = new FileInfo(storageStatePath);
                var fileAge = DateTime.Now - fileInfo.LastWriteTime;

                // Log appropriate time units based on the max age
                if (maxAge.TotalHours >= 1)
                {
                    TestContext.Out.WriteLine($"{serviceName} storage state file age: {fileAge.TotalHours:F1} hours");
                    TestContext.Out.WriteLine($"Max allowed age: {maxAge.TotalHours} hours");
                }
                else
                {
                    TestContext.Out.WriteLine($"{serviceName} storage state file age: {fileAge.TotalMinutes:F1} minutes");
                    TestContext.Out.WriteLine($"Max allowed age: {maxAge.TotalMinutes} minutes");
                }

                if (fileAge > maxAge)
                {
                    TestContext.Out.WriteLine($"{serviceName} storage state file is too old, needs refresh");
                    return false;
                }

                // Also check if we can extract a valid token
                var token = tokenExtractor();
                if (string.IsNullOrEmpty(token))
                {
                    TestContext.Out.WriteLine($"No valid token found in {serviceName} storage state");
                    return false;
                }

                TestContext.Out.WriteLine($"{serviceName} storage state is valid and recent");
                return true;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"Error checking {serviceName} storage state validity: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Creates standard headers with CNP idToken for REST API requests
        /// </summary>
        public static async Task<Dictionary<string, string>> CreateCnpIdTokenHeadersAsync()
        {
            var idToken = await GetCnpIdTokenAsync();

            if (string.IsNullOrEmpty(idToken))
            {
                throw new InvalidOperationException("No CNP idToken available. Please authenticate first.");
            }

            return new Dictionary<string, string>
            {
                ["Authorization"] = $"Bearer {idToken}",
                ["Content-Type"] = "application/json",
            };
        }

        /// <summary>
        /// Creates an API request context with CNP idToken
        /// </summary>
        public static async Task<IAPIRequestContext> CreateCnpAuthenticatedApiContextAsync(IPlaywright playwright, string? baseUrl = null)
        {
            // Use 13CABS_API_BASE_URL from .env if no baseUrl provided
            baseUrl ??= EnvironmentConfigManager.GetApiBaseUrl13Cabs();

            var idToken = await GetCnpIdTokenAsync();

            if (!string.IsNullOrEmpty(idToken))
            {
                TestContext.Out.WriteLine("Creating CNP API context with idToken");

                var headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {idToken}",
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
            else
            {
                throw new InvalidOperationException("Failed to obtain CNP idToken for API context");
            }
        }

        /// <summary>
        /// Token information from Identity API
        /// </summary>
        public class TokenInfo
        {
            public string? AccessToken { get; set; }
            public int ExpiresIn { get; set; }
            public long Timestamp { get; set; }
        }

        /// <summary>
        /// Gets bearer token from Identity API using access token and saves to file
        /// </summary>
        /// <param name="accessToken">The access token to exchange</param>
        /// <param name="tokenFilePath">Path to save token information (optional)</param>
        /// <returns>TokenInfo with access_token and expiration details</returns>
        private static async Task<TokenInfo?> GetBearerTokenFromIdentityAPI(string accessToken, string? tokenFilePath = null)
        {
            TestContext.Out.WriteLine("=== Getting Bearer Token from Identity API ===");

            tokenFilePath ??= APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH;

            using var playwright = await Playwright.CreateAsync();

            // Create API context for identity API
            var identityApiContext = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = EnvironmentConfigManager.GetWebTelOpsApiBaseUrl(),
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    ["ocp-apim-subscription-key"] = EnvironmentConfigManager.GetWebTelOpsSubscriptionKey(),
                    ["Content-Type"] = "application/x-www-form-urlencoded;charset=UTF-8",
                    ["Access-token"] = accessToken
                }
            });

            try
            {
                // Prepare the form data for token exchange
                var formData = new Dictionary<string, string>
                {
                    ["client_id"] = "multi_tenant_client",
                    ["client_secret"] = "client_secret",
                    ["grant_type"] = "delegation",
                    ["scope"] = "openid",
                    ["tenant_id"] = EnvironmentConfigManager.GetWebTelOpsTenantId(),
                    ["token"] = accessToken,
                    ["issuer"] = "https://login.microsoftonline.com/9188040d-6c67-4c5b-b112-36a304b66dad/v2.0",
                    ["audience"] = "64178a8d-c184-421b-94a4-38a032156f80"
                };

                // Convert to URL-encoded form data
                var formBody = string.Join("&", formData.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

                // Make the POST request to identity API
                var response = await identityApiContext.PostAsync("identityapi/api/identity/connect/token", new APIRequestContextOptions
                {
                    Data = formBody,
                });

                TestContext.Out.WriteLine($"Identity API Response Status: {response.Status}");

                // Get response body
                var responseText = await response.TextAsync();

                // Parse and extract access_token and expires_in
                if (response.Ok && !string.IsNullOrEmpty(responseText))
                {
                    try
                    {
                        var responseJson = System.Text.Json.JsonDocument.Parse(responseText);

                        if (responseJson.RootElement.TryGetProperty("access_token", out var accessTokenElement))
                        {
                            var newAccessToken = accessTokenElement.GetString();
                            var expiresIn = 86400; // Default to 24 hours

                            // Try to get expires_in if available
                            if (responseJson.RootElement.TryGetProperty("expires_in", out var expiresInElement))
                            {
                                expiresIn = expiresInElement.GetInt32();
                            }

                            // Get current Unix timestamp
                            var currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                            var tokenInfo = new TokenInfo
                            {
                                AccessToken = newAccessToken,
                                ExpiresIn = expiresIn,
                                Timestamp = currentTimestamp
                            };

                            // Save token info to file
                            await SaveTokenInfoToFile(tokenInfo, tokenFilePath);

                            var expiresAt = DateTimeOffset.FromUnixTimeSeconds(currentTimestamp + expiresIn).DateTime;
                            TestContext.Out.WriteLine($"✅ Successfully obtained bearer token from Identity API");
                            TestContext.Out.WriteLine($"Token expires in {expiresIn} seconds at {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");

                            return tokenInfo;
                        }
                        else
                        {
                            TestContext.Out.WriteLine("❌ No 'access_token' property found in response");
                            return null;
                        }
                    }
                    catch (System.Text.Json.JsonException ex)
                    {
                        TestContext.Out.WriteLine($"❌ Failed to parse response as JSON: {ex.Message}");
                        return null;
                    }
                }
                else
                {
                    TestContext.Out.WriteLine($"❌ Identity API call failed. Status: {response.Status}, Body: {responseText}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"❌ Identity API call failed: {ex.Message}");
                return null;
            }
            finally
            {
                await identityApiContext.DisposeAsync();
            }
        }

        /// <summary>
        /// Saves token information to a JSON file
        /// </summary>
        /// <param name="tokenInfo">Token information to save</param>
        /// <param name="filePath">Path to save the file</param>
        private static async Task SaveTokenInfoToFile(TokenInfo tokenInfo, string filePath)
        {
            try
            {
                // Ensure the directory exists
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = System.Text.Json.JsonSerializer.Serialize(tokenInfo, new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                });

                await File.WriteAllTextAsync(filePath, json);
                TestContext.Out.WriteLine($"✅ Token info saved to file: {filePath}");
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"❌ Failed to save token info to file: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads token information from a JSON file, automatically authenticating if file doesn't exist
        /// </summary>
        /// <param name="filePath">Path to the token file</param>
        /// <returns>TokenInfo if file exists and is valid, or newly created token info</returns>
        private static async Task<TokenInfo?> LoadBearerTokenFromFileAsync(string? filePath = null)
        {
            filePath ??= APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH;

            try
            {
                if (!File.Exists(filePath))
                {
                    TestContext.Out.WriteLine($"Bearer Token file not found: {filePath}");
                    return null;
                }

                var json = File.ReadAllText(filePath);
                var existingTokenInfo = System.Text.Json.JsonSerializer.Deserialize<TokenInfo>(json, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                });

                if (existingTokenInfo != null && !string.IsNullOrEmpty(existingTokenInfo.AccessToken))
                {
                    // Check if token is still valid using timestamp and expires_in (with 5 minute buffer)
                    var currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                    var expirationTimestamp = existingTokenInfo.Timestamp + existingTokenInfo.ExpiresIn - 300; // 5 minute buffer (300 seconds)

                    if (currentTimestamp < expirationTimestamp)
                    {
                        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(existingTokenInfo.Timestamp + existingTokenInfo.ExpiresIn).DateTime;
                        TestContext.Out.WriteLine($"✅ Valid token loaded from file, expires at {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");
                        return existingTokenInfo;
                    }
                    else
                    {
                        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(existingTokenInfo.Timestamp + existingTokenInfo.ExpiresIn).DateTime;
                        TestContext.Out.WriteLine($"⚠️ Bearer token from file has expired or will expire soon (expires at {expiresAt:yyyy-MM-dd HH:mm:ss} UTC)");
                        return null;
                    }
                }

                TestContext.Out.WriteLine("❌ Invalid bearer token info in file");
                return null;
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"❌ Failed to load bearer token info from file: {ex.Message}");
                return null;
            }
        }

        #endregion
    }
}
