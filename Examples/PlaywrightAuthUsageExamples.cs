using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Examples
{
    /// <summary>
    /// Examples showing how to use the updated PlaywrightAuthHelper for 13CABS authentication
    /// </summary>
    public static class PlaywrightAuthUsageExamples
    {
        /// <summary>
        /// Example 1: Basic authentication - Navigate to home page, click login, save state
        /// </summary>
        public static async Task Example1_BasicAuthentication()
        {
            Console.WriteLine("=== Example 1: Basic Authentication ===");

            // Authenticate and save storage state
            var jwtToken = await PlaywrightAuthHelper.AuthenticateAndSaveStorageStateAsync(
                storageStatePath: "../my-auth-state.json",
                headless: false // Set to true for production/CI
            );

            Console.WriteLine($"Authentication successful! JWT Token: {jwtToken?.Substring(0, 50)}...");
        }

        /// <summary>
        /// Example 2: Smart token management - Get valid token (reuse existing or create new)
        /// </summary>
        public static async Task Example2_SmartTokenManagement()
        {
            Console.WriteLine("=== Example 2: Smart Token Management ===");

            // This will check if existing token is valid, if not it will authenticate automatically
            var validToken = await PlaywrightAuthHelper.GetValidTokenAsync(
                storageStatePath: "../my-auth-state.json",
                headless: true
            );

            Console.WriteLine($"Valid token obtained: {validToken.Substring(0, 50)}...");
        }

        /// <summary>
        /// Example 3: Create authenticated API context for making API calls
        /// </summary>
        public static async Task Example3_AuthenticatedApiCalls()
        {
            Console.WriteLine("=== Example 3: Authenticated API Calls ===");

            using var playwright = await Playwright.CreateAsync();

            // Create authenticated API context
            var apiContext = await PlaywrightAuthHelper.CreateAuthenticatedApiContextAsync(
                playwright,
                baseUrl: "https://app-ui-container-staging-estau.azurewebsites.net/13CABS",
                storageStatePath: "../my-auth-state.json"
            );

            // Now you can make authenticated API calls
            var response = await apiContext.GetAsync("/api/v1/vic/some-endpoint");
            Console.WriteLine($"API call response status: {response.Status}");

            await apiContext.DisposeAsync();
        }

        /// <summary>
        /// Example 4: Create authenticated browser context for UI automation
        /// </summary>
        public static async Task Example4_AuthenticatedBrowserAutomation()
        {
            Console.WriteLine("=== Example 4: Authenticated Browser Automation ===");

            // Create authenticated browser context
            var browserContext = await PlaywrightAuthHelper.CreateAuthenticatedContextAsync(
                storageStatePath: "../my-auth-state.json"
            );

            // Create page and navigate to authenticated area
            var page = await browserContext.NewPageAsync();
            await page.GotoAsync("https://app-ui-container-staging-estau.azurewebsites.net/13CABS/dashboard");

            // Perform authenticated actions
            await page.ClickAsync("button:has-text('My Bookings')");

            // Take screenshot
            await page.ScreenshotAsync(new PageScreenshotOptions { Path = "authenticated-page.png" });

            await browserContext.CloseAsync();
            Console.WriteLine("Browser automation completed with authentication");
        }

        /// <summary>
        /// Example 5: Extract token from existing storage state
        /// </summary>
        public static void Example5_ExtractTokenFromStorageState()
        {
            Console.WriteLine("=== Example 5: Extract Token from Storage State ===");

            // Extract token from existing storage state file
            var token = PlaywrightAuthHelper.ExtractBearerTokenFromStorageState("../my-auth-state.json");

            if (!string.IsNullOrEmpty(token))
            {
                Console.WriteLine($"Token extracted: {token.Substring(0, 50)}...");
            }
            else
            {
                Console.WriteLine("No token found in storage state");
            }
        }

        /// <summary>
        /// Example 6: Check if storage state is valid
        /// </summary>
        public static void Example6_ValidateStorageState()
        {
            Console.WriteLine("=== Example 6: Validate Storage State ===");

            var isValid = PlaywrightAuthHelper.IsStorageStateValid("../my-auth-state.json");
            Console.WriteLine($"Storage state is valid: {isValid}");
        }

        /// <summary>
        /// Example 7: Complete workflow - Authentication + API calls + Booking
        /// </summary>
        public static async Task Example7_CompleteWorkflow()
        {
            Console.WriteLine("=== Example 7: Complete Workflow ===");

            using var playwright = await Playwright.CreateAsync();

            // Step 1: Get valid token (smart management)
            var token = await PlaywrightAuthHelper.GetValidTokenAsync(
                storageStatePath: "../workflow-auth-state.json",
                headless: true
            );

            // Step 2: Create authenticated API context
            var apiContext = await PlaywrightAuthHelper.CreateAuthenticatedApiContextAsync(
                playwright,
                baseUrl: "https://app-ui-container-staging-estau.azurewebsites.net/13CABS",
                storageStatePath: "../workflow-auth-state.json"
            );

            // Step 3: Make API calls (example with fare estimate)
            // var googleTripId = Guid.NewGuid().ToString();
            // var fromLocation = "ChIJybEw5cpC1moRFtDOajNMRFk"; // Melbourne Central
            // var toLocation = "ChIJl4pG29Bc1moRisNvMITeH7Y";   // Melbourne Zoo

            try
            {
                // var fareEstimate = await RestApiTestHelper.GetFareEstimateAsync(
                //     apiContext, googleTripId, fromLocation, toLocation);

                // if (fareEstimate?.IsSuccess == true)
                // {
                //     var estimateId = RestApiTestHelper.GetFirstAvailableEstimateId(fareEstimate);
                //     Console.WriteLine($"Fare estimate successful, EstimateId: {estimateId}");

                //     // Step 4: Create booking (if needed)
                //     var paymentCardId = "68099cedf653220ffe65ccbe"; // From config
                //     var booking = await RestApiTestHelper.CreateBookingAsync(
                //         apiContext, googleTripId, fromLocation, toLocation, paymentCardId, fareEstimate);

                //     if (booking != null)
                //     {
                //         Console.WriteLine($"Booking created successfully: ID={booking.BookingId}, Hash={booking.HashCode}");
                //     }
                // }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API call failed: {ex.Message}");
            }
            finally
            {
                await apiContext.DisposeAsync();
            }

            Console.WriteLine("Complete workflow finished");
        }

        /// <summary>
        /// Example 8: Custom authentication with specific credentials
        /// </summary>
        public static async Task Example8_CustomCredentials()
        {
            Console.WriteLine("=== Example 8: Custom Credentials ===");

            // Authenticate with specific credentials (instead of using .env file)
            var token = await PlaywrightAuthHelper.AuthenticateAndSaveStorageStateAsync(
                storageStatePath: "../custom-auth-state.json",
                headless: true,
                username: "your-username@example.com",
                password: "your-password"
            );

            Console.WriteLine($"Custom authentication successful: {token?.Substring(0, 50)}...");
        }

        /// <summary>
        /// Run all examples
        /// </summary>
        public static async Task RunAllExamples()
        {
            Console.WriteLine("Running all PlaywrightAuthHelper examples...\n");

            try
            {
                await Example1_BasicAuthentication();
                Console.WriteLine();

                await Example2_SmartTokenManagement();
                Console.WriteLine();

                await Example3_AuthenticatedApiCalls();
                Console.WriteLine();

                await Example4_AuthenticatedBrowserAutomation();
                Console.WriteLine();

                Example5_ExtractTokenFromStorageState();
                Console.WriteLine();

                Example6_ValidateStorageState();
                Console.WriteLine();

                await Example7_CompleteWorkflow();
                Console.WriteLine();

                // Skip Example8 as it requires specific credentials
                // await Example8_CustomCredentials();

                Console.WriteLine("All examples completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Example failed: {ex.Message}");
            }
        }
    }
    
    
}
