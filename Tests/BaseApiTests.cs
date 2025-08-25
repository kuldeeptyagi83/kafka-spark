using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DispatchSoapApiClient.Models;
using DispatchSoapApiClient.Utils;
using MTIDriverAppTestAutomation.API;
using MTIDriverAppTestAutomation.Utils;
using NUnit.Framework;

namespace DispatchSoapApiClient.Tests
{
    /// <summary>
    /// Base class for API tests providing shared configuration and authentication
    /// </summary>
    public abstract class BaseApiTests
    {
        #region Static Configuration - Loaded Once for All Tests
        
        /// <summary>
        /// Shared bearer token used across all WebTelOps tests to avoid repeated authentication
        /// </summary>
        protected static string _sharedBearerToken;
        
        /// <summary>
        /// Shared configuration loaded once for all test classes
        /// </summary>
        protected static TestConfiguration _config;
        
        /// <summary>
        /// Lock object for thread-safe token initialization
        /// </summary>
        private static readonly object _tokenLock = new object();
        
        /// <summary>
        /// Flag to ensure configuration is loaded only once
        /// </summary>
        private static bool _configurationLoaded = false;
        
        #endregion

        #region Instance Fields for Individual Test Classes
        
        protected string _baseUrl;
        protected string _username;
        protected string _password;
        protected string? _authToken;
        
        #endregion

        #region Configuration Class
        
        /// <summary>
        /// Comprehensive test configuration container following best practices
        /// Groups related configurations and provides environment-aware settings
        /// </summary>
        public class TestConfiguration
        {
            #region SOAP API Configuration
            public string SoapApiBaseUrl { get; set; }
            public string SoapApiUsername { get; set; }
            public string SoapApiPassword { get; set; }
            #endregion

            #region 13Cabs Configuration
            public string CabsBaseUrl { get; set; }
            public string CabsApiBaseUrl { get; set; }
            public string CabsUsername { get; set; }
            public string CabsPassword { get; set; }
            #endregion

            #region WebTelOps Configuration
            public string WebTelOpsEnvironment { get; set; }
            public string WebTelOpsBaseUrl { get; set; }
            public string WebTelOpsApiBaseUrl { get; set; }
            public string WebTelOpsTenantId { get; set; }
            public string WebTelOpsSubscriptionKey { get; set; }
            public string WebTelOpsUsername { get; set; }
            public string WebTelOpsPassword { get; set; }
            #endregion

            #region Environment Information
            public string CurrentEnvironment => WebTelOpsEnvironment;
            public bool IsTestingEnvironment => WebTelOpsEnvironment?.Equals("TESTING", StringComparison.OrdinalIgnoreCase) == true;
            public bool IsStagingEnvironment => WebTelOpsEnvironment?.Equals("STAGING", StringComparison.OrdinalIgnoreCase) == true;
            #endregion

            #region Configuration Validation
            /// <summary>
            /// Validates that all required configuration values are present
            /// </summary>
            public void Validate()
            {
                var missingConfigs = new List<string>();

                // SOAP API validation
                if (string.IsNullOrWhiteSpace(SoapApiBaseUrl)) missingConfigs.Add("SOAP_API_BASE_URL");
                if (string.IsNullOrWhiteSpace(SoapApiUsername)) missingConfigs.Add("SOAP_API_USERNAME");
                if (string.IsNullOrWhiteSpace(SoapApiPassword)) missingConfigs.Add("SOAP_API_PASSWORD");

                // WebTelOps validation
                if (string.IsNullOrWhiteSpace(WebTelOpsApiBaseUrl)) missingConfigs.Add("WEB_TELOPS_API_BASE_URL");
                if (string.IsNullOrWhiteSpace(WebTelOpsTenantId)) missingConfigs.Add("WEB_TELOPS_TENANT_ID");
                if (string.IsNullOrWhiteSpace(WebTelOpsSubscriptionKey)) missingConfigs.Add("WEB_TELOPS_SUBSCRIPTION_KEY");
                if (string.IsNullOrWhiteSpace(WebTelOpsUsername)) missingConfigs.Add("WEB_TELOPS_USERNAME");
                if (string.IsNullOrWhiteSpace(WebTelOpsPassword)) missingConfigs.Add("WEB_TELOPS_PASSWORD");

                if (missingConfigs.Any())
                {
                    throw new InvalidOperationException($"Missing required configuration: {string.Join(", ", missingConfigs)}");
                }
            }
            #endregion

            #region Factory Method
            public static TestConfiguration Load()
            {
                EnvironmentConfigManager.LoadEnvironmentVariables();
                
                var config = new TestConfiguration
                {
                    // SOAP API Configuration
                    SoapApiBaseUrl = EnvironmentConfigManager.GetSoapApiBaseUrl(),
                    SoapApiUsername = EnvironmentConfigManager.GetSoapApiUsername(),
                    SoapApiPassword = EnvironmentConfigManager.GetSoapApiPassword(),

                    // 13Cabs Configuration
                    CabsBaseUrl = EnvironmentConfigManager.GetBaseUrl13Cabs(),
                    CabsApiBaseUrl = EnvironmentConfigManager.GetApiBaseUrl13Cabs(),
                    CabsUsername = EnvironmentConfigManager.GetUsername13Cabs(),
                    CabsPassword = EnvironmentConfigManager.GetPassword13Cabs(),

                    // WebTelOps Configuration
                    WebTelOpsEnvironment = EnvironmentConfigManager.GetWebTelOpsEnvironment(),
                    WebTelOpsBaseUrl = EnvironmentConfigManager.GetWebTelOpsBaseUrl(),
                    WebTelOpsApiBaseUrl = EnvironmentConfigManager.GetWebTelOpsApiBaseUrl(),
                    WebTelOpsTenantId = EnvironmentConfigManager.GetWebTelOpsTenantId(),
                    WebTelOpsSubscriptionKey = EnvironmentConfigManager.GetWebTelOpsSubscriptionKey(),
                    WebTelOpsUsername = EnvironmentConfigManager.GetWebTelOpsUsername(),
                    WebTelOpsPassword = EnvironmentConfigManager.GetWebTelOpsPassword()
                };

                // Validate configuration after loading
                config.Validate();
                
                return config;
            }
            #endregion

            #region Utility Methods
            /// <summary>
            /// Gets a summary of the current configuration for logging purposes
            /// </summary>
            public string GetConfigurationSummary()
            {
                return $@"Test Configuration Summary:
- Environment: {CurrentEnvironment}
- SOAP API: {SoapApiBaseUrl}
- WebTelOps API: {WebTelOpsApiBaseUrl}
- WebTelOps Tenant: {WebTelOpsTenantId}
- 13Cabs API: {CabsApiBaseUrl}
- Is Testing Environment: {IsTestingEnvironment}
- Is Staging Environment: {IsStagingEnvironment}";
            }

            /// <summary>
            /// Gets configuration specific to the current WebTelOps environment
            /// </summary>
            public (string BaseUrl, string ApiBaseUrl, string TenantId, string SubscriptionKey) GetWebTelOpsConfig()
            {
                return (WebTelOpsBaseUrl, WebTelOpsApiBaseUrl, WebTelOpsTenantId, WebTelOpsSubscriptionKey);
            }
            #endregion
        }
        
        #endregion

        #region Setup Methods
        
        [OneTimeSetUp]
        public virtual void OneTimeSetUp()
        {
            // Load configuration only once for all test classes
            if (!_configurationLoaded)
            {
                lock (_tokenLock)
                {
                    if (!_configurationLoaded)
                    {
                        _config = TestConfiguration.Load();
                        _configurationLoaded = true;
                        TestContext.Out.WriteLine("✅ Configuration loaded for all test classes");
                    }
                }
            }
            
            // Set instance fields from shared configuration
            _baseUrl = _config.SoapApiBaseUrl;
            _username = _config.SoapApiUsername;
            _password = _config.SoapApiPassword;
        }
        
        #endregion

        #region Shared Utility Methods
        
        /// <summary>
        /// Creates a test booking request for SOAP API tests
        /// </summary>
        protected static BookingRequest CreateTestBookingRequest(string customerName = "John Doe", string phone = "+61-123-456-789")
        {
            return SoapApiTestHelper.CreateTestBookingRequest(customerName, phone);
        }

        /// <summary>
        /// Logs test results to the test output
        /// </summary>
        protected static void LogTestResult(string message)
        {
            TestContext.Out.WriteLine(message);
        }
        
        #endregion

        #region WebTelOps Authentication
        
        /// <summary>
        /// Ensures a valid bearer token is available for WebTelOps API calls
        /// Uses the centralized AuthenticationService
        /// </summary>
        protected async Task<string> EnsureBearerTokenAsyncForWebTelOps()
        {
            return await AuthenticationService.GetWebTelOpsBearerTokenAsync();
        }
        
        #endregion

        #region Configuration Access Properties
        
        /// <summary>
        /// Gets the shared configuration instance
        /// </summary>
        protected static TestConfiguration Config => _config;
        
        #endregion
    }
}
