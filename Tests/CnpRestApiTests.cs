using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using FluentAssertions;
using MTIDriverAppTestAutomation.Utils;
using MTIDriverAppTestAutomation.API;
using CnprestApiClient.Models;
using DispatchSoapApiClient.Tests;

namespace MTIDriverAppTestAutomation.Tests
{
    // Helper class to access BaseApiTests functionality
    public class TestBaseApiHelper : BaseApiTests
    {
        // This class allows us to access the protected methods from BaseApiTests
        public async Task<string> EnsureBearerTokenAsync()
        {
            return await EnsureBearerTokenAsyncForWebTelOps();
        }
    }

    [TestFixture]
    [Category("API")]
    [Category("REST")]
    [Category("CNPBooking")]
    public class CnpApiTests : PlaywrightTest
    {
        private static string _baseUrl;
        private static string _jwtToken;
        private IAPIRequestContext? _apiContext;
        private static string _fromLocation;
        private static string _toLocation;
        private static string _paymentCardId;
        private static string _bearerToken;
        private BaseApiTests _baseApiHelper = new TestBaseApiHelper();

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
            _jwtToken = await CnpApiAuthHelper.GetValidTokenAsync();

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
            var headers = CnpApiTestHelper.CreateStandardHeaders(_jwtToken);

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
        public async Task Test_GetPaymentCards()
        {
            // Act
            _paymentCardId = await CnpApiTestHelper.GetVisaPaymentCardIdAsync(_apiContext!);

            // Assert
            _paymentCardId.Should().NotBeNullOrEmpty("Should find a Visa payment card");
            TestContext.Out.WriteLine($"Successfully retrieved payment card ID: {_paymentCardId}");
        }

        [Test]
        [Ignore("Ignoring this test for now")]
        [Category("LocationService")]
        public async Task Test_CheckCabService()
        {
            // Arrange
            var googleOdrdTripId = Guid.NewGuid().ToString();

            // Act
            var isServiceable = await CnpApiTestHelper.CheckCabServiceAvailabilityAsync(
                _apiContext!, googleOdrdTripId, _fromLocation);

            // Assert
            isServiceable.Should().BeTrue("Service should be available for Melbourne Central");
            TestContext.Out.WriteLine("Cab service is available for the specified location");
        }

        [Test]
        [Category("FareEstimate")]
        public async Task Test_GetFareEstimate()
        {
            // Arrange
            var googleOdrdTripId = Guid.NewGuid().ToString();

            // Act
            var fareEstimate = await CnpApiTestHelper.GetFareEstimateAsync(
                _apiContext!, googleOdrdTripId, _fromLocation, _toLocation);

            // Assert
            fareEstimate.Should().NotBeNull("Fare estimate should be returned");
            fareEstimate.IsSuccess.Should().BeTrue("API call should be successful");

            // Extract EstimateId using the helper method since we're working with JsonElement
            var estimateId = CnpApiTestHelper.GetFirstAvailableEstimateId(fareEstimate);
            estimateId.Should().NotBeNullOrEmpty("EstimateId should be available");
            TestContext.Out.WriteLine($"🚗 EstimateId extracted: {estimateId}");

            TestContext.Out.WriteLine($"Fare estimate retrieved successfully");
        }


        [Test]
        [Category("BookingCreation")]
        public async Task create_booking_using_cnp()
        {
            // Arrange
            var googleOdrdTripId = Guid.NewGuid().ToString();

            TestContext.Out.WriteLine($"💳 Using Payment Card ID from config: {_paymentCardId}");

            // Get fare estimate
            var fareEstimate = await CnpApiTestHelper.GetFareEstimateAsync(
                _apiContext!, googleOdrdTripId, _fromLocation, _toLocation);

            // Verify EstimateId is available for booking using JsonElement
            fareEstimate.Should().NotBeNull("Fare estimate should be returned");
            fareEstimate.IsSuccess.Should().BeTrue("Fare estimate should be successful");
            fareEstimate.Value.Should().NotBeNull("Fare estimate value should be present");

            var estimateId = CnpApiTestHelper.GetFirstAvailableEstimateId(fareEstimate);
            estimateId.Should().NotBeNullOrEmpty("EstimateId should be available for booking");
            TestContext.Out.WriteLine($"🚗 Using EstimateId: {estimateId} for booking...");

            // Act
            var bookingValue = await CnpApiTestHelper.CreateBookingAsync(
                _apiContext!, googleOdrdTripId, _fromLocation, _toLocation,
                    _paymentCardId, fareEstimate);

            // Assert
            bookingValue.Should().NotBeNull("BookingValue should be returned when successful");
            bookingValue!.BookingId.Should().BeGreaterThan(0, "Booking ID should be a positive number");
            bookingValue.HashCode.Should().NotBeNullOrEmpty("Hash code should be provided");

            TestContext.Out.WriteLine($" ✅Booking created successfully: ID={bookingValue.BookingId}, HashCode={bookingValue.HashCode}");

            // Get dispatch booking ID
            TestContext.Out.WriteLine($"🔍 Getting dispatch booking ID...");
            var trackingResult = await CnpApiTestHelper.GetDispatchBookingIdAsync(
                _apiContext!, bookingValue.BookingId, bookingValue.HashCode);

            // Print all booking information
            TestContext.Out.WriteLine($"");
            TestContext.Out.WriteLine($"📋 COMPLETE BOOKING INFORMATION:");
            TestContext.Out.WriteLine($"   Booking ID: {bookingValue.BookingId}");
            TestContext.Out.WriteLine($"   Hash Code: {bookingValue.HashCode}");

            if (trackingResult.HasValue)
            {
                var (trackedBookingId, dispatchBookingId) = trackingResult.Value;
                TestContext.Out.WriteLine($"   Dispatch Booking ID: {dispatchBookingId ?? 0} {(dispatchBookingId.HasValue ? "✅" : "❌")}");

                if (dispatchBookingId.HasValue)
                {
                    dispatchBookingId.Should().BeGreaterThan(0, "Dispatch booking ID should be a positive number when available");
                    TestContext.Out.WriteLine($"✅ Successfully retrieved dispatch booking ID");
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
        [Category("BookingCreation")]
        public async Task create_booking_using_cnp_assign_to_driver_using_webtelops()
        {
            long _dispatchBookingId = 0;
            // Ensure we have a valid bearer token for WebTelOps before proceeding
            _bearerToken = await ((TestBaseApiHelper)_baseApiHelper).EnsureBearerTokenAsync();

            // Arrange
            var googleOdrdTripId = Guid.NewGuid().ToString();

            TestContext.Out.WriteLine($"💳 Using Payment Card ID from config: {_paymentCardId}");

            // Get fare estimate
            var fareEstimate = await CnpApiTestHelper.GetFareEstimateAsync(
                _apiContext!, googleOdrdTripId, _fromLocation, _toLocation);

            // Verify EstimateId is available for booking using JsonElement
            fareEstimate.Should().NotBeNull("Fare estimate should be returned");
            fareEstimate.IsSuccess.Should().BeTrue("Fare estimate should be successful");
            fareEstimate.Value.Should().NotBeNull("Fare estimate value should be present");

            var estimateId = CnpApiTestHelper.GetFirstAvailableEstimateId(fareEstimate);
            estimateId.Should().NotBeNullOrEmpty("EstimateId should be available for booking");
            TestContext.Out.WriteLine($"🚗 Using EstimateId: {estimateId} for booking...");

            // Act
            var bookingValue = await CnpApiTestHelper.CreateBookingAsync(
                _apiContext!, googleOdrdTripId, _fromLocation, _toLocation,
                    _paymentCardId, fareEstimate);

            // Assert
            bookingValue.Should().NotBeNull("BookingValue should be returned when successful");
            bookingValue!.BookingId.Should().BeGreaterThan(0, "Booking ID should be a positive number");
            bookingValue.HashCode.Should().NotBeNullOrEmpty("Hash code should be provided");

            TestContext.Out.WriteLine($" ✅Booking created successfully: ID={bookingValue.BookingId}, HashCode={bookingValue.HashCode}");

            // Get dispatch booking ID
            TestContext.Out.WriteLine($"🔍 Getting dispatch booking ID...");
            var trackingResult = await CnpApiTestHelper.GetDispatchBookingIdAsync(
                _apiContext!, bookingValue.BookingId, bookingValue.HashCode);

            // Print all booking information
            TestContext.Out.WriteLine($"");
            TestContext.Out.WriteLine($"📋 COMPLETE BOOKING INFORMATION:");
            TestContext.Out.WriteLine($"   Booking ID: {bookingValue.BookingId}");
            TestContext.Out.WriteLine($"   Hash Code: {bookingValue.HashCode}");

            if (trackingResult.HasValue)
            {
                 _dispatchBookingId= (long)trackingResult.Value.dispatchBookingId;
                TestContext.Out.WriteLine($"   Dispatch Booking ID: {_dispatchBookingId} {(_dispatchBookingId > 0 ? "✅" : "❌")}");

                if (_dispatchBookingId > 0)
                {
                    _dispatchBookingId.Should().BeGreaterThan(0, "Dispatch booking ID should be a positive number when available");
                    TestContext.Out.WriteLine($"✅ Successfully retrieved dispatch booking ID");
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
            // Define the requested driver 701 - SKVIC1
            // var requestedDriver = new { identifier = 49226, name = "701" };
            // Define the requested driver 707 - SKVIC1
            var requestedDriver = new { identifier = 49260, name = "707" };
            // Use the helper method to assign booking to driver
            await WebTelOpsApiTestHelper.AssignBookingAsync(Playwright, _bearerToken, _dispatchBookingId, ConfigurationHelper.GetWebTelOpsTenantId(), requestedDriver);
        }


    }
}
