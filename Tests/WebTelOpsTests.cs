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

        [OneTimeSetUp]
        public async Task OneTimeSetUp()
        {
            TestContext.Out.WriteLine("=== OneTimeSetUp: Initializing WebTelOps API Test Suite ===");
            
            // Get bearer token once for all tests in this class
            _bearerToken = await AuthenticationService.GetWebTelOpsBearerTokenAsync();
            
            if (string.IsNullOrEmpty(_bearerToken))
            {
                Assert.Fail("Bearer token is not available. Cannot proceed with WebTelOps API tests.");
            }
            
            TestContext.Out.WriteLine($"✅ Bearer token obtained: {_bearerToken.Substring(0, Math.Min(50, _bearerToken.Length))}...");
            TestContext.Out.WriteLine("=== OneTimeSetUp Complete ===");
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
            TestContext.Out.WriteLine("=== OneTimeTearDown: 13CABS Authentication Test Suite Complete ===");
        }



        [Test]
        [Category("BookingAPI")]
        [Ignore("This test is ignored for now as this is for testing env.")]
        public async Task SaveBooking_In_Testing_Environment()
        {
            // Bearer token is already available from OneTimeSetUp
            // Use the helper method to create test booking
            await WebTelOpsApiTestHelper.CreateTestBookingAsync(Playwright, _bearerToken);
        }


        [Test]
        [Category("BookingAPI")]
        [Order(1)]
        public async Task Create_Booking_In_Staging_Environment()
        {
            // Bearer token is already available from OneTimeSetUp
            // Use the helper method to create booking
            _bookingId = await WebTelOpsApiTestHelper.CreateBookingAsync(Playwright, _bearerToken,EnvironmentConfigManager.GetWebTelOpsTenantId());
        }

        [Test]
        [Category("BookingAPI")]
        [Order(2)]
        public async Task Assign_Booking_To_Driver_In_Staging_Environment()
        {
            // for Driver 701 - SKVIC1
            // { identifier = 49226, name = "701"}
            // for Driver 707 - SKTabVIC7
            // { identifier = 49260, name = "707" }

            // Bearer token is already available from OneTimeSetUp
            if (_bookingId <= 0)
            {
                Assert.Fail("Booking ID is not valid. Cannot proceed with Assign Booking to Driver API test.");
            }

            // Define the requested driver (Driver 701 - SKVIC1)
            var requestedDriver = new { identifier = 49260, name = "707" };

            // Use the helper method to assign booking to driver
            await WebTelOpsApiTestHelper.AssignBookingAsync(Playwright, _bearerToken, _bookingId, EnvironmentConfigManager.GetWebTelOpsTenantId(), requestedDriver);
        }


    }
}
