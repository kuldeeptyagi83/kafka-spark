using Microsoft.Playwright;
using System.Threading.Tasks;
using System.IO;
using System;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;
using System.Threading.Tasks;
using DispatchSoapApiClient.Utils;

namespace MTIDriverAppTestAutomation.Utils
{
    public class WebTelOpsApiAuthHelper
    {
        private static string WEB_TELOPS_BASE_URL => ConfigurationHelper.GetWebTelOpsBaseUrl();
        private static string HOME_URL => $"{WEB_TELOPS_BASE_URL}/home";
        private static string LOGIN_URL => $"{WEB_TELOPS_BASE_URL}/login";
        private static string WEB_TELOPS_API_BASE_URL => ConfigurationHelper.GetWebTelOpsApiBaseUrl();
        private const int DEFAULT_TIMEOUT = 30000; // 30 seconds
        private static string? _bearerToken;

        /// <summary>   
        /// Authenticates with 13CABS website by navigating to home page, clicking login, and saving storage state
        /// </summary>
        /// <param name="storageStatePath">Path to save the storage state file</param>
        /// <param name="headless">Whether to run browser in headless mode</param>
        /// <param name="username">Username for authentication (optional, will use .env if not provided)</param>
        /// <param name="password">Password for authentication (optional, will use .env if not provided)</param>
        /// <returns>JWT token extracted from storage state</returns>
        public static async Task<string?> AuthenticateAndSaveStorageStateAsync(string? storageStatePath = null, bool headless = true, string? username = null, string? password = null)
        {
            storageStatePath ??= APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH;

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
            });
            var context = await browser.NewContextAsync();

            var page = await context.NewPageAsync();
            try
            {

                await page.GotoAsync(LOGIN_URL);
                var page1 = await page.RunAndWaitForPopupAsync(async () =>
                {
                    await page.GetByTestId("test-id-uicontainer-logincard-submit").ClickAsync();
                });
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Enter your email, phone, or" }).ClickAsync();
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Enter your email, phone, or" }).FillAsync("webqueryoperator@hotmail.com");
                await page1.GetByRole(AriaRole.Button, new() { Name = "Next" }).ClickAsync();

                await Task.Delay(5000);
                // Handle "Use your password" button if it appears
                // await HandleUsePasswordButtonAsync(page1);

                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).ClickAsync();
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("r6tJ4We7x8JtMzW");
                await page1.GetByTestId("primaryButton").ClickAsync();
                await page1.GetByTestId("primaryButton").ClickAsync();
                await page1.CloseAsync();
                await Task.Delay(5000); // Dont remove it browser need some time to sync storage state
                // await page.GetByText("Loading TelOp, please wait.").ClickAsync();
                await Expect(page.GetByTestId("test-id-uicontainer-tabmenu-book").GetByRole(AriaRole.Paragraph)).ToContainTextAsync("Book");

                // Ensure the directory exists
                var directory = Path.GetDirectoryName(storageStatePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                Console.WriteLine($"Saving storage state to: {storageStatePath}");
                await context.StorageStateAsync(new BrowserContextStorageStateOptions
                {
                    Path = storageStatePath
                });

                Console.WriteLine("Authentication state saved successfully");

                // Extract and return the JWT token
                var accessTokenAuth = await ExtractAccessTokenFromStorageStateAsync(storageStatePath);
                if (!string.IsNullOrEmpty(accessTokenAuth))
                {
                    Console.WriteLine($"Access token extracted successfully from storage state : {accessTokenAuth}");
                }

                return accessTokenAuth;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during authentication: {ex.Message}");

                // Take a screenshot for debugging
                var screenshotPath = Path.ChangeExtension(storageStatePath, ".png");
                await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = screenshotPath
                });
                Console.WriteLine($"Screenshot saved to: {screenshotPath}");

                throw;
            }
            finally
            {
                await browser.CloseAsync();
            }
        }

        /// <summary>
        /// Handles the "Use your password" button if it appears during authentication
        /// </summary>
        /// <param name="page">The page containing the authentication form</param>
        /// <returns>Task representing the async operation</returns>
        private static async Task HandleUsePasswordButtonAsync(IPage page)
        {
            try
            {

                // await page1.GetByRole(AriaRole.Button, new() { Name = "Use your password" }).ClickAsync();
                // Try multiple approaches to find the "Use your password" element
                Console.WriteLine("Looking for 'Use your password' element...");

                // Approach 0: Use GetByText which is more flexible with text matching
                var usePasswordByRole = page.GetByRole(AriaRole.Button, new() { Name = "Use your password" });
                if (await usePasswordByRole.IsVisibleAsync())
                {
                    Console.WriteLine("Found 'Use your password' using GetByRole, clicking it");
                    await usePasswordByRole.ClickAsync();
                    return;
                }

                // Approach 1: Use GetByText which is more flexible with text matching
                var usePasswordByText = page.GetByText("Use your password");
                if (await usePasswordByText.IsVisibleAsync())
                {
                    Console.WriteLine("Found 'Use your password' using GetByText, clicking it");
                    await usePasswordByText.ClickAsync();
                    return;
                }

                // Approach 2: Use span[role='button'] with HasText (more flexible than HasTextString)
                var usePasswordSpan = page.Locator("span[role='button']").Filter(new LocatorFilterOptions { HasText = "Use your password" });
                if (await usePasswordSpan.IsVisibleAsync())
                {
                    Console.WriteLine("Found 'Use your password' using span[role='button'] with HasText filter, clicking it");
                    await usePasswordSpan.ClickAsync();
                    return;
                }

                // Approach 3: Try to find any clickable element containing the text
                var usePasswordGeneric = page.Locator("*").Filter(new LocatorFilterOptions { HasText = "Use your password" }).First;
                if (await usePasswordGeneric.IsVisibleAsync())
                {
                    Console.WriteLine("Found 'Use your password' using generic selector, clicking it");
                    await usePasswordGeneric.ClickAsync();
                    return;
                }

                Console.WriteLine("'Use your password' element not found with any approach, continuing with authentication");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling 'Use your password' button: {ex.Message}");
            }
        }

        /// <summary>
        /// Extracts bearer token from saved storage state file with one-time setup
        /// Looks for AccessToken with credentialType "AccessToken" in localStorage
        /// Uses static field for one-time token extraction to improve performance
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <returns>Bearer token string (AccessToken)</returns>
        public static async Task<string?> ExtractAccessTokenFromStorageStateAsync(string? storageStatePath = null)
        {
            storageStatePath ??= APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH;

            try
            {
                if (!File.Exists(storageStatePath))
                {
                    Console.WriteLine($"Storage state file not found: {storageStatePath}");
                    await AuthenticateAndSaveStorageStateAsync(storageStatePath);
                }

                var storageStateContent = File.ReadAllText(storageStatePath);
                Console.WriteLine($"Storage state content loaded from: {storageStatePath}");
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
                                                        Console.WriteLine($"Found AccessToken with credentialType: {credentialType}");

                                                        // Extract the secret (access token)
                                                        if (tokenJson.RootElement.TryGetProperty("secret", out var secretElement))
                                                        {
                                                            var accessToken = secretElement.GetString();
                                                            if (!string.IsNullOrEmpty(accessToken) && accessToken.StartsWith("eyJ"))
                                                            {
                                                                Console.WriteLine("Successfully extracted AccessToken from storage state");
                                                                Console.WriteLine($"AccessToken preview: {accessToken.Substring(0, Math.Min(50, accessToken.Length))}...");

                                                                return accessToken;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"Error parsing token JSON for key {keyName}: {ex.Message}");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                Console.WriteLine("No AccessToken with credentialType 'AccessToken' found in storage state");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting bearer token from storage state: {ex.Message}");
                return null;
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
        public static async Task<TokenInfo?> GetBearerTokenFromIdentityAPI(string accessToken, string? tokenFilePath = null)
        {
            Console.WriteLine("=== Getting Bearer Token from Identity API ===");

            tokenFilePath ??= APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH;

            using var playwright = await Playwright.CreateAsync();

            // Create API context for identity API
            var identityApiContext = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = WEB_TELOPS_API_BASE_URL,
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    ["ocp-apim-subscription-key"] = "36762fa6fc644bc1a0ee73f9c6cb255b",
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
                    ["tenant_id"] = "AUV_TCS",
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

                Console.WriteLine($"Identity API Response Status: {response.Status}");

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
                            Console.WriteLine($"✅ Successfully obtained bearer token from Identity API");
                            Console.WriteLine($"Token expires in {expiresIn} seconds at {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");

                            return tokenInfo;
                        }
                        else
                        {
                            Console.WriteLine("❌ No 'access_token' property found in response");
                            return null;
                        }
                    }
                    catch (System.Text.Json.JsonException ex)
                    {
                        Console.WriteLine($"❌ Failed to parse response as JSON: {ex.Message}");
                        return null;
                    }
                }
                else
                {
                    Console.WriteLine($"❌ Identity API call failed. Status: {response.Status}, Body: {responseText}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Identity API call failed: {ex.Message}");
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
                Console.WriteLine($"✅ Token info saved to file: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to save token info to file: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads token information from a JSON file, automatically authenticating if file doesn't exist
        /// </summary>
        /// <param name="filePath">Path to the token file</param>
        /// <returns>TokenInfo if file exists and is valid, or newly created token info</returns>
        public static async Task<TokenInfo?> LoadBearerTokenFromFileAsync(string? filePath = null)
        {
            filePath ??= APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH;

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Bearer Token file not found: {filePath}");
                    Console.WriteLine("Attempting to extract access token from storage state and authenticate...");

                    // Extract access token from storage state (this will authenticate if storage state doesn't exist)
                    var accessToken = await ExtractAccessTokenFromStorageStateAsync();
                    if (!string.IsNullOrEmpty(accessToken))
                    {
                        Console.WriteLine($"✅ Access token extracted: {accessToken.Substring(0, Math.Min(50, accessToken.Length))}...");

                        // Get bearer token from Identity API and save to file
                        var tokenInfo = await GetBearerTokenFromIdentityAPI(accessToken, filePath);
                        if (tokenInfo != null && !string.IsNullOrEmpty(tokenInfo.AccessToken))
                        {
                            Console.WriteLine($"✅ Bearer token obtained and saved to file: {filePath}");
                            return tokenInfo;
                        }
                        else
                        {
                            Console.WriteLine("⚠️ Failed to obtain bearer token from Identity API.");
                            return null;
                        }
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Failed to extract access token from storage state.");
                        return null;
                    }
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
                        Console.WriteLine($"✅ Valid token loaded from file, expires at {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");
                        return existingTokenInfo;
                    }
                    else
                    {
                        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(existingTokenInfo.Timestamp + existingTokenInfo.ExpiresIn).DateTime;
                        Console.WriteLine($"⚠️ Bearer token from file has expired or will expire soon (expires at {expiresAt:yyyy-MM-dd HH:mm:ss} UTC)");

                        // Token expired, get a new one
                        Console.WriteLine("Attempting to get new token...");
                        var newAccessToken = await ExtractAccessTokenFromStorageStateAsync();
                        if (!string.IsNullOrEmpty(newAccessToken))
                        {
                            var refreshedTokenInfo = await GetBearerTokenFromIdentityAPI(newAccessToken, filePath);
                            if (refreshedTokenInfo != null && !string.IsNullOrEmpty(refreshedTokenInfo.AccessToken))
                            {
                                Console.WriteLine($"✅ New bearer token obtained from file: {filePath}");
                                return refreshedTokenInfo;
                            }
                        }

                        return null;
                    }
                }

                Console.WriteLine("❌ Invalid bearer token info in file");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to load bearer token info from file: {ex.Message}");
                return null;
            }
        }
    }
}
