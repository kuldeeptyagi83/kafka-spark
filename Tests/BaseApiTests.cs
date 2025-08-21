using System;
using System.Threading.Tasks;
using DispatchSoapApiClient.Models;
using DispatchSoapApiClient.Utils;
using MTIDriverAppTestAutomation.API;
using MTIDriverAppTestAutomation.Utils;
using NUnit.Framework;

namespace DispatchSoapApiClient.Tests
{
    public abstract class BaseApiTests
    {
        protected string _baseUrl;
        protected string _username;
        protected string _password;
        protected string? _authToken;
        protected static string _bearerToken;

        [OneTimeSetUp]
        public virtual void OneTimeSetUp()
        {
            // Load configuration from .env file
            ConfigurationHelper.LoadEnvironmentVariables();
            _baseUrl = ConfigurationHelper.GetBaseUrl();
            _username = ConfigurationHelper.GetUsername();
            _password = ConfigurationHelper.GetPassword();
        }

        protected static BookingRequest CreateTestBookingRequest(string customerName = "John Doe", string phone = "+61-123-456-789")
        {
            return SoapApiTestHelper.CreateTestBookingRequest(customerName, phone);
        }


        protected static void LogTestResult(string message)
        {
            TestContext.Out.WriteLine(message);
        }

        protected async Task<string> EnsureBearerTokenAsyncForWebTelOps()
        {
            // Skip if we already have a valid token
            if (!string.IsNullOrEmpty(_bearerToken))
                return _bearerToken;

            TestContext.Out.WriteLine("=== Setting up bearer token ===");

            // First, try to load existing valid token from file
            var existingTokenInfo = await WebTelOpsApiAuthHelper.LoadBearerTokenFromFileAsync(APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH);
            if (existingTokenInfo != null && !string.IsNullOrEmpty(existingTokenInfo.AccessToken))
            {
                _bearerToken = existingTokenInfo.AccessToken;
            }
            else
            {
                // No valid token in file, get new one from Identity API
                var accessToken = await WebTelOpsApiAuthHelper.AuthenticateAndSaveStorageStateAsync(APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH);
                if (accessToken != null)
                {
                    // Get bearer token from Identity API and save to file
                    var tokenInfo = await WebTelOpsApiAuthHelper.GetBearerTokenFromIdentityAPI(accessToken, APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH);
                    if (tokenInfo != null && !string.IsNullOrEmpty(tokenInfo.AccessToken))
                    {
                        _bearerToken = tokenInfo.AccessToken;
                        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(tokenInfo.Timestamp + tokenInfo.ExpiresIn).DateTime;
                        TestContext.Out.WriteLine($"✅ Bearer token obtained and cached: {_bearerToken.Substring(0, Math.Min(50, _bearerToken.Length))}...");
                        TestContext.Out.WriteLine($"Token expires at: {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");
                    }
                    else
                    {
                        TestContext.Out.WriteLine("⚠️ Failed to obtain bearer token from Identity API.");
                        return null;
                    }
                }
                else
                {
                    TestContext.Out.WriteLine("⚠️ Failed to obtain access token from web.");
                    return null;
                }
            }
            TestContext.Out.WriteLine("=== Bearer token setup complete ===");
            return _bearerToken;
        }
    }
}
