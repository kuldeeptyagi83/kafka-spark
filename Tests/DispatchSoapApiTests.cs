using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using DispatchSoapApiClient.Models;
using DispatchSoapApiClient.Tests;
using DispatchSoapApiClient.Utils;
using NUnit.Framework;
using FluentAssertions;
using MTIDriverAppTestAutomation.Utils;
using MTIDriverAppTestAutomation.API;

namespace MTIDriverAppTestAutomation.Tests
{
    [TestFixture]
    [Category("API")]
    [Category("SOAP")]
    [Category("DispatchBooking")]
    public class DispatchSoapApiTests : PlaywrightTest
    {
        private string _baseUrl;
        private string _username;
        private string _password;
        private string? _authToken;
        private IAPIRequestContext? _apiContext;
        private static IAPIRequestContext? _staticApiContext;
        private static string? _staticAuthToken;
        private static bool _isAuthenticated = false;
        private BookingServiceDispatch? _bookingService;

        [OneTimeSetUp]
        public async Task OneTimeSetUp()
        {
            TestContext.Out.WriteLine("=== OneTimeSetUp: Initializing Dispatch SOAP API Test Suite ===");
            
            // Load configuration from .env file
            EnvironmentConfigManager.LoadEnvironmentVariables();
            _baseUrl = EnvironmentConfigManager.GetSoapApiBaseUrl();
            _username = EnvironmentConfigManager.GetSoapApiUsername();
            _password = EnvironmentConfigManager.GetSoapApiPassword();
            
            TestContext.Out.WriteLine($"✅ Base URL: {_baseUrl}");
            TestContext.Out.WriteLine($"✅ Username configured: {_username}");
            TestContext.Out.WriteLine("=== OneTimeSetUp Complete ===");
        }

        [SetUp]
        public async Task SetUp()
        {
            TestContext.Out.WriteLine($"🔧 Setting up test: {TestContext.CurrentContext.Test.Name}");
            
            // Initialize Playwright API request context for each test
            _apiContext = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = _baseUrl,
                IgnoreHTTPSErrors = true
            });

            // Authenticate once for all tests (after Playwright is initialized)
            if (!_isAuthenticated)
            {
                await AuthenticateOnce();
                _isAuthenticated = true;
            }

            // Use the static token for all tests
            _authToken = _staticAuthToken;

            // Initialize BookingServiceDispatch with authenticated context
            if (_authToken != null && _apiContext != null)
            {
                _bookingService = new BookingServiceDispatch(_apiContext, _authToken);
            }
            
            TestContext.Out.WriteLine($"✅ Test setup complete for: {TestContext.CurrentContext.Test.Name}");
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
        public async Task OneTimeTearDown()
        {
            TestContext.Out.WriteLine("=== OneTimeTearDown: Dispatch SOAP API Test Suite Complete ===");
            
            // Log all booking IDs created during test execution
            BookingTracker.LogAllBookingIds();

            if (_staticApiContext != null)
            {
                await _staticApiContext.DisposeAsync();
                _staticApiContext = null;
            }
            
            TestContext.Out.WriteLine("=== OneTimeTearDown Complete ===");
        }

        private async Task AuthenticateOnce()
        {
            if (_staticApiContext == null)
            {
                // Initialize static API context for authentication
                _staticApiContext = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
                {
                    BaseURL = _baseUrl,
                    IgnoreHTTPSErrors = true
                });
            }

            _staticAuthToken = await SoapApiTestHelper.AuthenticateAsync(_staticApiContext, _baseUrl, _username, _password);
            TestContext.Out.WriteLine($"✅ Authentication token obtained: {_staticAuthToken?.Substring(0, Math.Min(50, _staticAuthToken?.Length ?? 0))}...");
        }


        [Test]
        [Category("AssignedVehicle")]
        [Category("VehicleBooking")]
        public async Task Test_AssignedVehicleEnvelope_Should_Create_Booking_With_Specific_Vehicle()
        {
            // Use BookingServiceDispatch to create booking
            Assert.That(_bookingService, Is.Not.Null, "BookingServiceDispatch should be initialized");

            string bookingId = await _bookingService!.CreateAssignedVehicleBooking("Vehicle Test Customer", "+61-123-456-001");

            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "AssignedVehicle", bookingId);

            TestContext.Out.WriteLine($"✅ AssignedVehicle booking created successfully. Booking ID: {bookingId}");
        }

        [Test]
        [Category("ConditionBooking")]
        [Category("SpecialConditions")]
        public async Task Test_ConditionBookingEnvelope_Should_Create_Booking_With_Special_Conditions()
        {
            // Use BookingServiceDispatch to create booking
            Assert.That(_bookingService, Is.Not.Null, "BookingServiceDispatch should be initialized");

            string bookingId = await _bookingService!.CreateConditionBooking("Condition Test Customer", "+61-123-456-002");

            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "ConditionBooking", bookingId);

            TestContext.Out.WriteLine($"✅ ConditionBooking created successfully. Booking ID: {bookingId}");
        }

        [Test]
        [Category("FixedPrice")]
        [Category("PricingBooking")]
        public async Task Test_FixedPriceEnvelope_Should_Create_Booking_With_Fixed_Price()
        {
            // Use BookingServiceDispatch to create booking
            Assert.That(_bookingService, Is.Not.Null, "BookingServiceDispatch should be initialized");

            string bookingId = await _bookingService!.CreateFixedPriceBooking("FixedPrice Test Customer", "+61-123-456-003");

            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "FixedPrice", bookingId);

            TestContext.Out.WriteLine($"✅ FixedPrice booking created successfully. Booking ID: {bookingId}");
        }

        [Test]
        [Category("CreateAndCancelBooking")]
        public async Task Test_Create_And_Cancel_Standard_Booking()
        {
            // Use BookingServiceDispatch to create and cancel booking
            Assert.That(_bookingService, Is.Not.Null, "BookingServiceDispatch should be initialized");

            // Create a standard booking
            string bookingId = await _bookingService!.CreateStandardBooking("Test Customer", "0422090112");

            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "Booking", bookingId);

            TestContext.Out.WriteLine($"✅ Standard booking created successfully. Booking ID: {bookingId}");

            // Cancel the booking
            await _bookingService.CancelBooking(bookingId);
            TestContext.Out.WriteLine($"✅ Booking {bookingId} cancelled successfully");
        }

        [Test]
        [Category("RequestedDriver")]
        [Category("DriverBooking")]
        public async Task Test_RequestedDriverEnvelope_Should_Create_Booking_With_Specific_Driver()
        {
            // Use BookingServiceDispatch to create booking
            Assert.That(_bookingService, Is.Not.Null, "BookingServiceDispatch should be initialized");

            string bookingId = await _bookingService!.CreateRequestedDriverBooking("RequestedDriver Test Customer", "+61-123-456-004");

            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "RequestedDriver", bookingId);

            TestContext.Out.WriteLine($"✅ RequestedDriver booking created successfully. Booking ID: {bookingId}");
        }

        [Test]
        [Category("CoverJob")]
        [Category("JobConfiguration")]
        public async Task Test_CoverJobEnvelope_Should_Create_Booking_With_CoverJob_Configuration()
        {
            // Use BookingServiceDispatch to create booking
            Assert.That(_bookingService, Is.Not.Null, "BookingServiceDispatch should be initialized");

            string bookingId = await _bookingService!.CreateCoverJobBooking("CoverJob Test Customer", "+61-123-456-005");

            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "CoverJob", bookingId);

            TestContext.Out.WriteLine($"✅ CoverJob booking created successfully. Booking ID: {bookingId}");
        }

        [Test]
        [Category("AdvancedBooking")]
        [Category("AdvancedConfiguration")]
        public async Task Test_AdvancedBookingEnvelope_Should_Create_Booking_With_Advanced_Booking()
        {
            // Use BookingServiceDispatch to create booking
            Assert.That(_bookingService, Is.Not.Null, "BookingServiceDispatch should be initialized");

            string bookingId = await _bookingService!.CreateAdvancedBooking("AdvancedBooking Test Customer", "+61-123-456-006");

            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "AdvancedBooking", bookingId);

            TestContext.Out.WriteLine($"✅ AdvancedBooking created successfully. Booking ID: {bookingId}");
        }

        [Test]
        [Category("Booking")]
        [Category("Conditions")]
        [Category("Standard Conditions")]
        [Category("Extended Conditions")]
        public async Task Test_Create_Booking_Standard_Extended_Condition()
        {
            // Use BookingServiceDispatch to create conditional booking with conditions
            Assert.That(_bookingService, Is.Not.Null, "BookingServiceDispatch should be initialized");

            // Create a conditional booking with conditions
            var (bookingId, sentConditionsElement) = await _bookingService!.CreateConditionalBookingWithConditions("Test Customer", "0422090112");

            // Track the booking ID for summary logging
            BookingTracker.TrackBookingId(TestContext.CurrentContext.Test.Name, "Booking", bookingId);

            TestContext.Out.WriteLine($"✅ Booking created successfully with Standard+Extended conditions. Booking ID: {bookingId}");

            // Get the booking and compare conditions elements
            bool conditionsMatch = await _bookingService.GetBookingAndCompareConditionsElements(bookingId, sentConditionsElement);

            if (conditionsMatch)
            {
                TestContext.Out.WriteLine($"✓ PASS: Conditions elements match for booking {bookingId}");
            }
            else
            {
                TestContext.Out.WriteLine($"✗ FAIL: Conditions elements do not match for booking {bookingId}");
                Assert.Fail($"Conditions elements do not match for booking {bookingId}");
            }

            // Cancel the booking
            await _bookingService.CancelBooking(bookingId);
            TestContext.Out.WriteLine($"✅ Booking {bookingId} cancelled successfully");
        }
        
    }
}
