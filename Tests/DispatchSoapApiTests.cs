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
        public void OneTimeSetUp()
        {
            // Load configuration from .env file
            EnvironmentConfigManager.LoadEnvironmentVariables();
            _baseUrl = EnvironmentConfigManager.GetSoapApiBaseUrl();
            _username = EnvironmentConfigManager.GetSoapApiUsername();
            _password = EnvironmentConfigManager.GetSoapApiPassword();
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            // Log all booking IDs created during test execution
            BookingTracker.LogAllBookingIds();

            if (_staticApiContext != null)
            {
                await _staticApiContext.DisposeAsync();
                _staticApiContext = null;
            }
        }

        [SetUp]
        public async Task SetUp()
        {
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
        }

        [TearDown]
        public async Task TearDown()
        {
            // Clean up after each test
            if (_apiContext != null)
            {
                await _apiContext.DisposeAsync();
                _apiContext = null;
            }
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

            TestContext.Out.WriteLine($"AssignedVehicle booking created successfully. Booking ID: {bookingId}");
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

            TestContext.Out.WriteLine($"ConditionBooking created successfully. Booking ID: {bookingId}");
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

            TestContext.Out.WriteLine($"FixedPrice booking created successfully. Booking ID: {bookingId}");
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

            TestContext.Out.WriteLine($"RequestedDriver booking created successfully. Booking ID: {bookingId}");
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

            TestContext.Out.WriteLine($"CoverJob booking created successfully. Booking ID: {bookingId}");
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

            TestContext.Out.WriteLine($"AdvancedBooking created successfully. Booking ID: {bookingId}");
        }


    }
}
