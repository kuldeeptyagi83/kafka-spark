using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using FluentAssertions;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.API
{
    /// <summary>
    /// Helper class for WebTelOps API testing operations
    /// </summary>
    public static class WebTelOpsApiTestHelper
    {
        /// <summary>
        /// Creates an API request context for WebTelOps booking API calls
        /// </summary>
        /// <param name="playwright">The Playwright instance</param>
        /// <param name="bearerToken">The bearer token for authentication</param>
        /// <param name="useTestEnvironment">Whether to use test environment subscription key</param>
        /// <returns>Configured API request context</returns>
        public static async Task<IAPIRequestContext> CreateBookingApiContextAsync(IPlaywright playwright, string bearerToken, bool useTestEnvironment = false)
        {
            var headers = new Dictionary<string, string>
            {
                ["Content-Type"] = "application/json;charset=UTF-8",
                ["authorization"] = $"Bearer {bearerToken}"
            };

            if (useTestEnvironment)
            {
                headers["ocp-apim-subscription-key"] = "36762fa6fc644bc1a0ee73f9c6cb255b";
            }
            else
            {
                headers["ocp-apim-subscription-key"] = EnvironmentConfigManager.GetWebTelOpsSubscriptionKey();
            }

            return await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = EnvironmentConfigManager.GetWebTelOpsApiBaseUrl(),
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = headers
            });
        }

        /// <summary>
        /// Makes a POST request to the WebTelOps save booking API
        /// </summary>
        /// <param name="apiContext">The API request context</param>
        /// <param name="requestBody">The booking request body</param>
        /// <returns>The API response</returns>
        public static async Task<IAPIResponse> PostSaveBookingAsync(IAPIRequestContext apiContext, object requestBody , string tenantId)
        {
            return await apiContext.PostAsync($"bookingapi/api/booking/{tenantId}/savebooking", new APIRequestContextOptions
            {
                Data = System.Text.Json.JsonSerializer.Serialize(requestBody)
            });
        }

        /// <summary>
        /// Logs response details to the test output
        /// </summary>
        /// <param name="response">The API response</param>
        /// <param name="operationType">The type of operation (e.g., "Save Booking", "Create Booking")</param>
        public static void LogResponseDetails(IAPIResponse response, string operationType = "API")
        {
            TestContext.Out.WriteLine($"{operationType} Response Status: {response.Status}");
            TestContext.Out.WriteLine($"{operationType} Response Status Text: {response.StatusText}");
            TestContext.Out.WriteLine($"{operationType} Response URL: {response.Url}");
        }

        /// <summary>
        /// Validates that the API response has a successful status code (200)
        /// </summary>
        /// <param name="response">The API response</param>
        /// <param name="operationType">The type of operation for error messaging</param>
        public static void ValidateSuccessfulResponse(IAPIResponse response, string operationType = "API")
        {
            if (response.Status != 200)
            {
                Assert.Fail($"{operationType} did not return 200 OK. Actual status: {response.Status}");
            }
        }

        /// <summary>
        /// Processes and validates the booking API response
        /// </summary>
        /// <param name="response">The API response</param>
        /// <param name="expectedMessageContent">Expected content in the response message (e.g., "created successfully", "modified successfully")</param>
        /// <param name="operationType">The type of operation for logging</param>
        /// <returns>The booking ID if found in the response, otherwise null</returns>
        public static async Task<long?> ProcessBookingResponseAsync(IAPIResponse response, string expectedMessageContent, string operationType = "Booking")
        {
            var responseText = await response.TextAsync();
            TestContext.Out.WriteLine($"{operationType} Response: {responseText}");

            long? bookingId = null;

            if (response.Ok && !string.IsNullOrEmpty(responseText))
            {
                try
                {
                    var responseJson = System.Text.Json.JsonDocument.Parse(responseText);

                    // Extract and validate message
                    if (responseJson.RootElement.TryGetProperty("message", out var messageElement))
                    {
                        var message = messageElement.GetString();
                        TestContext.Out.WriteLine($"✅ {operationType} Message: {message}");

                        message.Should().NotBeNullOrEmpty("Message should be returned");
                        message.Should().Contain(expectedMessageContent, $"Message should indicate {expectedMessageContent}");
                    }

                    // Extract bookingId from payload
                    if (responseJson.RootElement.TryGetProperty("payload", out var payloadElement))
                    {
                        if (payloadElement.TryGetProperty("bookingId", out var bookingIdElement))
                        {
                            bookingId = bookingIdElement.GetInt64();
                            TestContext.Out.WriteLine($"✅ {operationType} ID: {bookingId}");

                            bookingId.Should().BeGreaterThan(0, "Booking ID should be a positive number");
                        }
                    }

                    TestContext.Out.WriteLine($"✅ {operationType} API call completed successfully");
                }
                catch (System.Text.Json.JsonException ex)
                {
                    TestContext.Out.WriteLine($"❌ Failed to parse {operationType.ToLower()} response as JSON: {ex.Message}");
                    throw;
                }
            }
            else
            {
                TestContext.Out.WriteLine($"❌ {operationType} API call failed");
                TestContext.Out.WriteLine($"Status: {response.Status}, Body: {responseText}");

                if (!response.Ok)
                {
                    TestContext.Out.WriteLine($"⚠️ {operationType} API returned error status: {response.Status}");
                }
            }

            return bookingId;
        }

        /// <summary>
        /// Executes a complete booking operation (create or assign) with proper error handling
        /// </summary>
        /// <param name="playwright">The Playwright instance</param>
        /// <param name="bearerToken">The bearer token for authentication</param>
        /// <param name="requestBody">The booking request body</param>
        /// <param name="expectedMessageContent">Expected content in the response message</param>
        /// <param name="operationType">The type of operation for logging</param>
        /// <param name="useTestEnvironment">Whether to use test environment configuration</param>
        /// <returns>The booking ID if the operation was successful</returns>
        public static async Task<long?> ExecuteBookingOperationAsync(
            IPlaywright playwright, 
            string bearerToken, 
            object requestBody, 
            string tenantId ,
            string expectedMessageContent, 
            string operationType = "Create Booking",
            bool useTestEnvironment = false)
        {
            TestContext.Out.WriteLine($"=== Testing {operationType} API Call ===");

            var bookingApiContext = await CreateBookingApiContextAsync(playwright, bearerToken, useTestEnvironment);

            try
            {
                // Make the API request
                var response = await PostSaveBookingAsync(bookingApiContext, requestBody, tenantId);

                // Log response details
                LogResponseDetails(response, operationType);

                // Validate successful response
                ValidateSuccessfulResponse(response, operationType);

                // Process and validate the response
                return await ProcessBookingResponseAsync(response, expectedMessageContent, operationType);
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"❌ {operationType} API call failed: {ex.Message}");
                TestContext.Out.WriteLine($"Exception Type: {ex.GetType().Name}");
                TestContext.Out.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }
            finally
            {
                await bookingApiContext.DisposeAsync();
            }
        }

        /// <summary>
        /// Creates a test booking in the testing environment
        /// </summary>
        /// <param name="playwright">The Playwright instance</param>
        /// <param name="bearerToken">The bearer token for authentication</param>
        /// <returns>The created booking ID</returns>
        public static async Task<long> CreateTestBookingAsync(IPlaywright playwright, string bearerToken)
        {
            var requestBody = WebTelOpsBookingRequestHelper.CreateTestBookingRequestBody(bearerToken);
            var bookingId = await ExecuteBookingOperationAsync(
                playwright, 
                bearerToken, 
                requestBody, 
                "created successfully", 
                "Test Booking",
                useTestEnvironment: true);

            return bookingId ?? throw new InvalidOperationException("Failed to create test booking - no booking ID returned");
        }
        /// <summary>
        /// Creates a new booking in the staging environment
        /// </summary>
        /// <param name="playwright">The Playwright instance</param>
        /// <param name="bearerToken">The bearer token for authentication</param>
        /// <returns>The created booking ID</returns>
        public static async Task<long> CreateBookingAsync(IPlaywright playwright, string bearerToken , string tenantId)
        {
            var requestBody = WebTelOpsBookingRequestHelper.CreateBookingRequestBody(bearerToken);
            var bookingId = await ExecuteBookingOperationAsync(
                playwright,
                bearerToken,
                requestBody,
                tenantId,
                "created successfully",
                "Create Booking");

            return bookingId ?? throw new InvalidOperationException("Failed to create booking - no booking ID returned");
        }

        /// <summary>
        /// Assigns a booking to a driver in the staging environment
        /// </summary>
        /// <param name="playwright">The Playwright instance</param>
        /// <param name="bearerToken">The bearer token for authentication</param>
        /// <param name="bookingId">The booking ID to assign</param>
        /// <param name="tenantId">The tenant ID</param>
        /// <param name="requestedDriver">The requested driver (optional)</param>
        /// <returns>The assigned booking ID</returns>
        public static async Task<long> AssignBookingAsync(IPlaywright playwright, string bearerToken, long bookingId, string tenantId, object requestedDriver = null)
        {
            var requestBody = WebTelOpsBookingRequestHelper.AssignBookingRequestBody(bearerToken, bookingId, tenantId, requestedDriver);
            var assignedBookingId = await ExecuteBookingOperationAsync(
                playwright, 
                bearerToken, 
                requestBody, 
                tenantId,
                "modified successfully", 
                "Assign Booking");

            return assignedBookingId ?? throw new InvalidOperationException("Failed to assign booking - no booking ID returned");
        }


    }
}
