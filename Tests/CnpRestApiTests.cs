using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using FluentAssertions;
using DispatchSoapApiClient.Utils;
using MTIDriverAppTestAutomation.Utils;
using CnprestApiClient.Models;

namespace MTIDriverAppTestAutomation.Tests
{
    [TestFixture]
    [Category("API")]
    [Category("REST")]
    [Category("CNPBooking")]
    public class RestApiPlaywrightTestsSimplified : PlaywrightTest
    {
        private static string _baseUrl;
        private static string _jwtToken;
        private IAPIRequestContext? _apiContext;
        private static string _fromLocation;
        private static string _toLocation;
        private static string _paymentCardId;

        [OneTimeSetUp]
        public async Task OneTimeSetUp()
        {
            TestContext.Out.WriteLine("=== OneTimeSetUp: Initializing REST API Test Suite ===");

            // Load configuration
            ConfigurationHelper.LoadEnvironmentVariables();
            _baseUrl = ConfigurationHelper.GetApiBaseUrl13Cabs();

            // Load test data from config.yaml
            var configManager = ConfigManager.Instance;
            _fromLocation = configManager.GetProperty("FromLocation", "ChIJybEw5cpC1moRFtDOajNMRFk");
            _toLocation = configManager.GetProperty("ToLocation", "ChIJl4pG29Bc1moRisNvMITeH7Y");
            _paymentCardId = configManager.GetProperty("PaymentCardId", "68099cedf653220ffe65ccbe");

            // Get valid token using smart token management
            _jwtToken = await AuthenticationHelper.GetValidTokenAsync();

            TestContext.Out.WriteLine($"✅ Base URL: {_baseUrl}");
            TestContext.Out.WriteLine($"✅ JWT Token obtained: {_jwtToken?.Substring(0, Math.Min(50, _jwtToken?.Length ?? 0))}...");
            TestContext.Out.WriteLine($"✅ Test locations configured from config.yaml:");
            TestContext.Out.WriteLine($"   From Location (Melbourne Central): {_fromLocation}");
            TestContext.Out.WriteLine($"   To Location (Melbourne Zoo): {_toLocation}");
            TestContext.Out.WriteLine($"   Payment Card ID: {_paymentCardId}");
            TestContext.Out.WriteLine("=== OneTimeSetUp Complete ===");
        }

        [SetUp]
        public async Task SetUp()
        {
            // Create API context with authentication headers for each test
            var headers = RestApiTestHelper.CreateStandardHeaders(_jwtToken);

            _apiContext = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = _baseUrl,
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = headers
            });

            TestContext.Out.WriteLine($"🔧 API context created for test: {TestContext.CurrentContext.Test.Name}");
        }

        [TearDown]
        public async Task TearDown()
        {
            if (_apiContext != null)
            {
                await _apiContext.DisposeAsync();
                _apiContext = null;
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            TestContext.Out.WriteLine("=== OneTimeTearDown: REST API Test Suite Complete ===");
        }

        [Test]
        [Ignore("Ignoring this test for now")]
        [Category("PaymentCards")]
        public async Task Test_GetPaymentCards_Using_Helper()
        {
            // Act
            _paymentCardId = await RestApiTestHelper.GetVisaPaymentCardIdAsync(_apiContext!);

            // Assert
            _paymentCardId.Should().NotBeNullOrEmpty("Should find a Visa payment card");
            TestContext.Out.WriteLine($"Successfully retrieved payment card ID: {_paymentCardId}");
        }

        [Test]
        [Ignore("Ignoring this test for now")]
        [Category("LocationService")]
        public async Task Test_CheckCabService_Using_Helper()
        {
            // Arrange
            var googleOdrdTripId = Guid.NewGuid().ToString();

            // Act
            var isServiceable = await RestApiTestHelper.CheckCabServiceAvailabilityAsync(
                _apiContext!, googleOdrdTripId, _fromLocation);

            // Assert
            isServiceable.Should().BeTrue("Service should be available for Melbourne Central");
            TestContext.Out.WriteLine("Cab service is available for the specified location");
        }

        [Test]
        [Category("FareEstimate")]
        public async Task Test_GetFareEstimate_Using_Helper()
        {
            // Arrange
            var googleOdrdTripId = Guid.NewGuid().ToString();

            // Act
            var fareEstimate = await RestApiTestHelper.GetFareEstimateAsync(
                _apiContext!, googleOdrdTripId, _fromLocation, _toLocation);

            // Assert
            fareEstimate.Should().NotBeNull("Fare estimate should be returned");
            fareEstimate.IsSuccess.Should().BeTrue("API call should be successful");

            // Extract EstimateId using the helper method since we're working with JsonElement
            var estimateId = RestApiTestHelper.GetFirstAvailableEstimateId(fareEstimate);
            estimateId.Should().NotBeNullOrEmpty("EstimateId should be available");
            TestContext.Out.WriteLine($"🚗 EstimateId extracted: {estimateId}");

            TestContext.Out.WriteLine($"Fare estimate retrieved successfully");
        }


        [Test]
        [Category("BookingCreation")]
        public async Task Test_CreateBooking_Using_CNP()
        {
            // Arrange
            var googleOdrdTripId = Guid.NewGuid().ToString();


            TestContext.Out.WriteLine($"💳 Using Payment Card ID from config: {_paymentCardId}");

            // Get fare estimate
            var fareEstimate = await RestApiTestHelper.GetFareEstimateAsync(
                _apiContext!, googleOdrdTripId, _fromLocation, _toLocation);

            // Verify EstimateId is available for booking using JsonElement
            fareEstimate.Should().NotBeNull("Fare estimate should be returned");
            fareEstimate.IsSuccess.Should().BeTrue("Fare estimate should be successful");
            fareEstimate.Value.Should().NotBeNull("Fare estimate value should be present");

            var estimateId = RestApiTestHelper.GetFirstAvailableEstimateId(fareEstimate);
            estimateId.Should().NotBeNullOrEmpty("EstimateId should be available for booking");
            TestContext.Out.WriteLine($"🚗 Using EstimateId for booking: {estimateId}");

            // Act
            var bookingValue = await RestApiTestHelper.CreateBookingAsync(
                _apiContext!, googleOdrdTripId, _fromLocation, _toLocation,
                    _paymentCardId, fareEstimate);

            // Assert
            bookingValue.Should().NotBeNull("BookingValue should be returned when successful");
            bookingValue!.BookingId.Should().BeGreaterThan(0, "Booking ID should be a positive number");
            bookingValue.HashCode.Should().NotBeNullOrEmpty("Hash code should be provided");

            TestContext.Out.WriteLine($"Booking created successfully: ID={bookingValue.BookingId}, HashCode={bookingValue.HashCode}");
            TestContext.Out.WriteLine($"✅ Booking used EstimateId: {estimateId}");

            // Get dispatch booking ID
            TestContext.Out.WriteLine($"🔍 Getting dispatch booking ID...");
            var trackingResult = await RestApiTestHelper.GetDispatchBookingIdAsync(
                _apiContext!, bookingValue.BookingId, bookingValue.HashCode);

            // Print all booking information
            TestContext.Out.WriteLine($"");
            TestContext.Out.WriteLine($"📋 COMPLETE BOOKING INFORMATION:");
            TestContext.Out.WriteLine($"   Booking ID: {bookingValue.BookingId}");
            TestContext.Out.WriteLine($"   Hash Code: {bookingValue.HashCode}");

            if (trackingResult.HasValue)
            {
                var (trackedBookingId, dispatchBookingId) = trackingResult.Value;
                TestContext.Out.WriteLine($"   Booking ID: {trackedBookingId}");
                TestContext.Out.WriteLine($"   Dispatch Booking ID: {dispatchBookingId ?? 0} {(dispatchBookingId.HasValue ? "✅" : "❌")}");

                if (dispatchBookingId.HasValue)
                {
                    dispatchBookingId.Should().BeGreaterThan(0, "Dispatch booking ID should be a positive number when available");
                    TestContext.Out.WriteLine($"✅ Successfully retrieved dispatch booking ID: {dispatchBookingId}");
                }
                else
                {
                    TestContext.Out.WriteLine($"⚠️ Dispatch booking ID not available - this may be normal for newly created bookings");
                }
            }
            else
            {
                TestContext.Out.WriteLine($"   Dispatch Booking ID: Not Available ❌");
                TestContext.Out.WriteLine($"⚠️ Could not retrieve tracking information");
            }
            TestContext.Out.WriteLine($"");
        }

        [Test]
        [Category("Configuration")]
        public void Test_ConfigurationLoading()
        {
            Console.WriteLine("=== Configuration Test Started ===");
            TestContext.Out.WriteLine("=== Configuration Test Started ===");

            // Assert
            _fromLocation.Should().NotBeNullOrEmpty("FromLocation should be loaded from config.yaml");
            _toLocation.Should().NotBeNullOrEmpty("ToLocation should be loaded from config.yaml");
            _paymentCardId.Should().NotBeNullOrEmpty("PaymentCardId should be loaded from config.yaml");

            // Log the values
            Console.WriteLine($"Configuration values - From: {_fromLocation}, To: {_toLocation}, PaymentCard: {_paymentCardId}");
            TestContext.Out.WriteLine($"✅ Configuration loaded successfully:");
            TestContext.Out.WriteLine($"   FromLocation: {_fromLocation}");
            TestContext.Out.WriteLine($"   ToLocation: {_toLocation}");
            TestContext.Out.WriteLine($"   PaymentCardId: {_paymentCardId}");

            // Verify the expected values
            _fromLocation.Should().Be("ChIJybEw5cpC1moRFtDOajNMRFk", "FromLocation should match Melbourne Central Place ID");
            _toLocation.Should().Be("ChIJl4pG29Bc1moRisNvMITeH7Y", "ToLocation should match Melbourne Zoo Place ID");
            _paymentCardId.Should().Be("68099cedf653220ffe65ccbe", "PaymentCardId should match the configured value");

            Console.WriteLine("=== Configuration Test Complete ===");
            TestContext.Out.WriteLine("=== Configuration Test Complete ===");
        }

    }
}
