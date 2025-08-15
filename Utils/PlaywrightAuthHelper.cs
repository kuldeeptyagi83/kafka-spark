using Microsoft.Playwright;
using System.Threading.Tasks;
using System.IO;
using System;
using System.Text.Json;
using System.Collections.Generic;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;
using System.Threading.Tasks;

namespace MTIDriverAppTestAutomation.Utils
{
    public class PlaywrightAuthHelper
    {
        private const string BASE_URL = "https://app-ui-container-staging-estau.azurewebsites.net/13CABS";
        private const string HOME_URL = $"{BASE_URL}/home";
        private const int DEFAULT_TIMEOUT = 30000; // 30 seconds
        private static readonly string DEFAULT_STORAGE_PATH = "../auth-storage-state-13cabs.json";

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
            storageStatePath ??= DEFAULT_STORAGE_PATH;

            // Load credentials from .env file if not provided
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                DispatchSoapApiClient.Utils.ConfigurationHelper.LoadEnvironmentVariables();
                username ??= DispatchSoapApiClient.Utils.ConfigurationHelper.GetUsername13Cabs();
                password ??= DispatchSoapApiClient.Utils.ConfigurationHelper.GetPassword13Cabs();

                Console.WriteLine($"Using credentials from .env file for user: {username}");
            }

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
            });
            var context = await browser.NewContextAsync();

            var page = await context.NewPageAsync();
            try
            {

                // await page.GotoAsync("https://app-ui-container-staging-estau.azurewebsites.net/13CABS/login"); # staging
                await page.GotoAsync("https://app-multitenant-ui-container-staging-001.azurewebsites.net/AUV_TCS/login");
                var page1 = await page.RunAndWaitForPopupAsync(async () =>
                {
                    await page.GetByTestId("test-id-uicontainer-logincard-submit").ClickAsync();
                });
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Enter your email, phone, or" }).ClickAsync();
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Enter your email, phone, or" }).FillAsync("webqueryoperator@hotmail.com");
                await page1.GetByRole(AriaRole.Button, new() { Name = "Next" }).ClickAsync();
                await Task.Delay(5000);
                // if (await page1.GetByRole(AriaRole.Button, new() { Name = "Use your password" }).IsVisibleAsync(new LocatorIsVisibleOptions { Timeout = 5000 }))
                // {
                //     await page1.GetByRole(AriaRole.Button, new() { Name = "Use your password" }).ClickAsync();
                // }
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).ClickAsync();
                await page1.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("r6tJ4We7x8JtMzW");
                await page1.GetByTestId("primaryButton").ClickAsync();  
                await page1.GetByTestId("primaryButton").ClickAsync();
                await page1.CloseAsync();
                await Task.Delay(5000); // Dont remove it browser need soem time to sync storage state
                // await page.GotoAsync("https://app-ui-container-staging-estau.azurewebsites.net/13CABS/home");
                // await page.GetByText("Loading TelOp, please wait.").ClickAsync(new LocatorClickOptions
                // {
                //     Button = MouseButton.Right,
                // });
                // await page.GetByText("Loading TelOp, please wait.").ClickAsync();
                // await page.Locator(".MuiBackdrop-root").ClickAsync();
                // await page.GetByTestId("test-id-uicontainer-tabmenu-book").ClickAsync();
                await Expect(page.GetByTestId("test-id-uicontainer-tabmenu-book").GetByRole(AriaRole.Paragraph)).ToContainTextAsync("Book");

                // using var playwright = await Playwright.CreateAsync();
                // var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions 
                // { 
                //     Headless = headless,
                //     Args = new[] { "--disable-web-security", "--disable-features=VizDisplayCompositor" },
                //     SlowMo = headless ? 0 : 1000 // Slow down for debugging when not headless
                // });

                // var context = await browser.NewContextAsync(new BrowserNewContextOptions
                // {
                //     ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
                //     UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36"
                // });

                // var page = await context.NewPageAsync();

                // try
                // {
                //     Console.WriteLine($"Navigating to home page: {HOME_URL}");
                //     await page.GotoAsync(HOME_URL, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

                //     // Wait for page to load completely
                //     await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

                //     Console.WriteLine("Looking for login button...");

                //     // Try multiple selectors for the login button
                //     var loginSelectors = new[]
                //     {
                //         // "span:has-text('Log in')",
                //         "button:has-text('Login')",
                //         // "button:has-text('Log in')",
                //         // "button:has-text('Sign in')",
                //         // "a:has-text('Login')",
                //         // "a:has-text('Log in')",
                //         // "input[type='submit'][value*='Login']",
                //         // "[data-testid*='login']",
                //         // ".login-button",
                //         // "#login-button"
                //     };

                //     IElementHandle? loginButton = null;
                //     foreach (var selector in loginSelectors)
                //     {
                //         try
                //         {
                //             loginButton = await page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions 
                //             { 
                //                 Timeout = 5000 
                //             });
                //             if (loginButton != null)
                //             {
                //                 Console.WriteLine($"Found login button with selector: {selector}");
                //                 break;
                //             }
                //         }
                //         catch (TimeoutException)
                //         {
                //             // Continue to next selector
                //             continue;
                //         }
                //     }

                //     if (loginButton == null)
                //     {
                //         throw new Exception("Could not find login button on the page");
                //     }

                //     Console.WriteLine("Clicking login button...");
                //     await loginButton.ClickAsync();

                //     // Wait for login form to appear and fill credentials
                //     Console.WriteLine("Looking for login form...");
                //     var emailSelector = "input[type='email'], input[name*='email'], input[name*='username'], input[placeholder*='email']";
                //     await page.WaitForSelectorAsync(emailSelector, new PageWaitForSelectorOptions { Timeout = 10000 });

                //     Console.WriteLine("Filling in username...");
                //     await page.FillAsync(emailSelector, username);

                //     var passwordSelector = "input[type='password'], input[name*='password']";
                //     await page.FillAsync(passwordSelector, password);

                //     Console.WriteLine("Clicking login submit button...");
                //     var loginSubmitSelector = "button:has-text('Log in')";
                //     await page.ClickAsync(loginSubmitSelector);

                //     // Wait for authentication to complete - look for authenticated elements
                //     Console.WriteLine("Waiting for authentication to complete...");
                //     try
                //     {
                //         // Look for elements that indicate successful login
                //         var authenticatedSelectors = new[]
                //         {
                //             "div:has-text('Trip History')",
                //             "div:has-text('Dashboard')",
                //             "div:has-text('Profile')",
                //             "div:has-text('Logout')",
                //             "div:has-text('My Account')"
                //         };

                //         bool authenticated = false;
                //         foreach (var selector in authenticatedSelectors)
                //         {
                //             try
                //             {
                //                 await page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions { Timeout = 5000 });
                //                 Console.WriteLine($"Found authenticated element: {selector}");
                //                 authenticated = true;
                //                 break;
                //             }
                //             catch (TimeoutException)
                //             {
                //                 continue;
                //             }
                //         }

                //         if (!authenticated)
                //         {
                //             Console.WriteLine("No authenticated elements found, waiting additional time...");
                //             await page.WaitForTimeoutAsync(5000);
                //         }
                //     }
                //     catch (TimeoutException)
                //     {
                //         Console.WriteLine("Timeout waiting for authentication elements, proceeding anyway...");
                //     }

                // Wait additional time for storage state to sync
                await Task.Delay(5000);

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
                var jwtToken = ExtractBearerTokenFromStorageState(storageStatePath);
                if (!string.IsNullOrEmpty(jwtToken))
                {
                    Console.WriteLine($"JWT token extracted successfully from storage state : {jwtToken}");
                }

                return jwtToken;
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
        /// Extracts bearer token from saved storage state file
        /// Looks for AccessToken with credentialType "AccessToken" in localStorage
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <returns>Bearer token string (AccessToken)</returns>
        public static string? ExtractBearerTokenFromStorageState(string? storageStatePath = null)
        {
            storageStatePath ??= DEFAULT_STORAGE_PATH;

            try
            {
                if (!File.Exists(storageStatePath))
                {
                    Console.WriteLine($"Storage state file not found: {storageStatePath}");
                    return null;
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
                                        Console.WriteLine($"Found potential AccessToken key: {keyName}");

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
                                                                
                                                                // Log additional token info
                                                                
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
        /// Extracts all available tokens from storage state for debugging purposes
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <returns>Dictionary of token types and their values</returns>
        public static Dictionary<string, string> ExtractAllTokensFromStorageState(string? storageStatePath = null)
        {
            storageStatePath ??= DEFAULT_STORAGE_PATH;
            var tokens = new Dictionary<string, string>();

            try
            {
                if (!File.Exists(storageStatePath))
                {
                    Console.WriteLine($"Storage state file not found: {storageStatePath}");
                    return tokens;
                }

                var storageStateContent = File.ReadAllText(storageStatePath);
                var storageState = JsonDocument.Parse(storageStateContent);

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

                                    // Look for token-related keys
                                    if (!string.IsNullOrEmpty(keyName) && 
                                        (keyName.Contains("token", StringComparison.OrdinalIgnoreCase) ||
                                         keyName.Contains("accesstoken", StringComparison.OrdinalIgnoreCase) ||
                                         keyName.Contains("idtoken", StringComparison.OrdinalIgnoreCase) ||
                                         keyName.Contains("refreshtoken", StringComparison.OrdinalIgnoreCase)))
                                    {
                                        if (!string.IsNullOrEmpty(tokenValue) && tokenValue.StartsWith("{"))
                                        {
                                            try
                                            {
                                                var tokenJson = JsonDocument.Parse(tokenValue);

                                                if (tokenJson.RootElement.TryGetProperty("credentialType", out var credentialTypeElement) &&
                                                    tokenJson.RootElement.TryGetProperty("secret", out var secretElement))
                                                {
                                                    var credentialType = credentialTypeElement.GetString();
                                                    var secret = secretElement.GetString();

                                                    if (!string.IsNullOrEmpty(credentialType) && !string.IsNullOrEmpty(secret))
                                                    {
                                                        tokens[credentialType] = secret;
                                                        Console.WriteLine($"Found {credentialType}: {secret.Substring(0, Math.Min(50, secret.Length))}...");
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

                Console.WriteLine($"Total tokens found: {tokens.Count}");
                return tokens;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting all tokens from storage state: {ex.Message}");
                return tokens;
            }
        }

        /// <summary>
        /// Checks if the storage state file exists and is recent enough
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <returns>True if storage state is valid and recent</returns>
        public static bool IsStorageStateValid(string? storageStatePath = null)
        {
            storageStatePath ??= DEFAULT_STORAGE_PATH;

            try
            {
                if (!File.Exists(storageStatePath))
                {
                    Console.WriteLine($"Storage state file does not exist: {storageStatePath}");
                    return false;
                }

                var fileInfo = new FileInfo(storageStatePath);
                var fileAge = DateTime.Now - fileInfo.LastWriteTime;
                var maxAge = TimeSpan.FromMinutes(115); // 1 hour 55 minutes (5 minutes before 2-hour expiry)

                Console.WriteLine($"Storage state file age: {fileAge.TotalMinutes:F1} minutes");
                Console.WriteLine($"Max allowed age: {maxAge.TotalMinutes} minutes");

                if (fileAge > maxAge)
                {
                    Console.WriteLine("Storage state file is too old, needs refresh");
                    return false;
                }

                // Also check if we can extract a valid token
                var token = ExtractBearerTokenFromStorageState(storageStatePath);
                if (string.IsNullOrEmpty(token))
                {
                    Console.WriteLine("No valid token found in storage state");
                    return false;
                }

                Console.WriteLine("Storage state is valid and recent");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking storage state validity: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Gets a valid JWT token, creating a new one if needed
        /// This method implements smart token management with time-based refresh
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <param name="headless">Whether to run browser in headless mode for authentication</param>
        /// <returns>Valid JWT token</returns>
        public static async Task<string> GetValidTokenAsync(string? storageStatePath = null, bool headless = true)
        {
            storageStatePath ??= DEFAULT_STORAGE_PATH;

            // Check if storage state exists and is recent enough
            if (IsStorageStateValid(storageStatePath))
            {
                var token = ExtractBearerTokenFromStorageState(storageStatePath);
                if (!string.IsNullOrEmpty(token))
                {
                    Console.WriteLine("Using existing valid token from storage state");
                    return token;
                }
            }

            // Need to authenticate and get a new token
            Console.WriteLine("Storage state is invalid or expired, authenticating to get new token...");
            var newToken = await AuthenticateAndSaveStorageStateAsync(storageStatePath, headless);

            if (string.IsNullOrEmpty(newToken))
            {
                throw new InvalidOperationException("Failed to obtain a valid authentication token");
            }

            Console.WriteLine("Successfully obtained new authentication token");
            return newToken;
        }

        /// <summary>
        /// Creates an authenticated API request context using the storage state
        /// </summary>
        /// <param name="playwright">Playwright instance</param>
        /// <param name="baseUrl">Base URL for API requests</param>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <returns>Authenticated API request context</returns>
        public static async Task<IAPIRequestContext> CreateAuthenticatedApiContextAsync(IPlaywright playwright, string? baseUrl = null, string? storageStatePath = null)
        {
            storageStatePath ??= DEFAULT_STORAGE_PATH;
            baseUrl ??= BASE_URL;

            // Get valid token
            var bearerToken = await GetValidTokenAsync(storageStatePath);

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

        /// <summary>
        /// Creates an authenticated browser context using the storage state
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <returns>Authenticated browser context</returns>
        public static async Task<IBrowserContext> CreateAuthenticatedContextAsync(string? storageStatePath = null)
        {
            storageStatePath ??= DEFAULT_STORAGE_PATH;

            if (!File.Exists(storageStatePath))
            {
                throw new FileNotFoundException($"Storage state file not found: {storageStatePath}");
            }

            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });

            var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                StorageStatePath = storageStatePath,
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
            });

            return context;
        }

        /// <summary>
        /// Creates an authenticated page using the storage state
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <returns>Authenticated page</returns>
        public static async Task<IPage> CreateAuthenticatedPageAsync(string? storageStatePath = null)
        {
            var context = await CreateAuthenticatedContextAsync(storageStatePath);
            return await context.NewPageAsync();
        }

        /// <summary>
        /// Creates standard headers with bearer token for REST API requests
        /// </summary>
        /// <param name="storageStatePath">Path to the storage state file</param>
        /// <returns>Dictionary of headers with authorization</returns>
        public static async Task<Dictionary<string, string>> CreateBearerHeadersAsync(string? storageStatePath = null)
        {
            var bearerToken = await GetValidTokenAsync(storageStatePath);

            return new Dictionary<string, string>
            {
                ["Authorization"] = $"Bearer {bearerToken}",
                ["Content-Type"] = "application/json",
            };
        }
    }
}
