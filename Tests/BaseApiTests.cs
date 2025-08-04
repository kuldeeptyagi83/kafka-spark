using System;
using System.Threading.Tasks;
using DispatchSoapApiClient.Models;
using DispatchSoapApiClient.Utils;
using NUnit.Framework;

namespace DispatchSoapApiClient.Tests
{
    public abstract class BaseApiTests
    {
        protected string _baseUrl;
        protected string _username;
        protected string _password;
        protected string? _authToken;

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
    }
}
