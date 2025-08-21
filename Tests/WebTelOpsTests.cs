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
    [TestFixture]
    [Category("API")]
    [Category("Authentication")]
    [Category("WEBTELOPS")]
    public class WebTelOpsApiAuthTests : PlaywrightTest
    {
        private IAPIRequestContext? _apiContext;
        private static string _bearerToken;
        private static long _bookingId;
        private TestBaseApiHelper _baseApiHelper = new TestBaseApiHelper();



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
            TestContext.Out.WriteLine("=== OneTimeTearDown: 13CABS Authentication Test Suite Complete ===");
        }



        [Test]
        [Category("BookingAPI")]
        [Ignore("This test is ignored for now as this is for testing env.")]
        public async Task SaveBooking_in_Testing_Environment()
        {
            // Ensure we have a valid bearer token before proceeding
            _bearerToken = await _baseApiHelper.EnsureBearerTokenAsync();

            if (string.IsNullOrEmpty(_bearerToken))
            {
                Assert.Fail("Bearer token is not available. Cannot proceed with Save Booking API test.");
            }

            // Use the helper method to create test booking
            await WebTelOpsApiTestHelper.CreateTestBookingAsync(Playwright, _bearerToken);
        }


        [Test]
        [Category("BookingAPI")]
        [Order(1)]
        public async Task Create_booking_in_staging_environment()
        {
            // Ensure we have a valid bearer token before proceeding
            _bearerToken = await _baseApiHelper.EnsureBearerTokenAsync();

            if (string.IsNullOrEmpty(_bearerToken))
            {
                Assert.Fail("Bearer token is not available. Cannot proceed with Create Booking API test.");
            }

            // Use the helper method to create booking
            _bookingId = await WebTelOpsApiTestHelper.CreateBookingAsync(Playwright, _bearerToken,ConfigurationHelper.GetWebTelOpsTenantId());
        }

        [Test]
        [Category("BookingAPI")]
        [Order(2)]
        public async Task Assign_booking_to_driver_in_staging_environment()
        {
            // for Driver 701 - SKVIC1
            // { identifier = 49226, name = "701"}
            // for Driver 707 - SKTabVIC7
            // { identifier = 49260, name = "707" }

            // Ensure we have a valid bearer token before proceeding
            _bearerToken = await _baseApiHelper.EnsureBearerTokenAsync();

            if (string.IsNullOrEmpty(_bearerToken))
            {
                Assert.Fail("Bearer token is not available. Cannot proceed with Assign Booking to Driver API test.");
            }

            if (_bookingId <= 0)
            {
                Assert.Fail("Booking ID is not valid. Cannot proceed with Assign Booking to Driver API test.");
            }

            // Define the requested driver (Driver 701 - SKVIC1)
            var requestedDriver = new { identifier = 49260, name = "707" };

            // Use the helper method to assign booking to driver
            await WebTelOpsApiTestHelper.AssignBookingAsync(Playwright, _bearerToken, _bookingId, ConfigurationHelper.GetWebTelOpsTenantId(), requestedDriver);
        }


    }
}
