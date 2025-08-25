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

        // Static collection to track all booking IDs created during test execution
        private static readonly List<(string TestName, string EnvelopeType, string BookingId, DateTime CreatedAt)> _allBookingIds = new();
        private static readonly object _bookingIdsLock = new object();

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
            LogAllBookingIds();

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
            // Use token from OneTimeSetUp
            Assert.That(_authToken, Is.Not.Null, "Authentication token should be available from OneTimeSetUp");

            // Create booking with assigned vehicle envelope
            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest("Vehicle Test Customer", "+61-123-456-001");
            string bookingEnvelope = await EnvelopeFactory.CreateAssignedVehicleEnvelopeAsync(bookingRequest, _authToken);

            // Create booking
            var response = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            // Assert
            await Expect(response).ToBeOKAsync();

            var responseText = await response.TextAsync();
            responseText.Should().NotBeNullOrEmpty("Response should not be empty");

            // Use SoapResponseHelper to assert booking success and get booking ID
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            // Track the booking ID for summary logging
            TrackBookingId(TestContext.CurrentContext.Test.Name, "AssignedVehicle", bookingResult.BookingId);

            TestContext.Out.WriteLine($"AssignedVehicle booking created successfully. Booking ID: {bookingResult.BookingId}");
        }

        [Test]
        [Category("ConditionBooking")]
        [Category("SpecialConditions")]
        public async Task Test_ConditionBookingEnvelope_Should_Create_Booking_With_Special_Conditions()
        {
            // Use token from OneTimeSetUp
            Assert.That(_authToken, Is.Not.Null, "Authentication token should be available from OneTimeSetUp");

            // Create booking with conditions envelope
            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest("Condition Test Customer", "+61-123-456-002");
            string bookingEnvelope = await EnvelopeFactory.CreateConditionBookingEnvelopeAsync(bookingRequest, _authToken);

            // Create booking
            var response = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            // Assert
            await Expect(response).ToBeOKAsync();

            var responseText = await response.TextAsync();
            responseText.Should().NotBeNullOrEmpty("Response should not be empty");

            // Use SoapResponseHelper to assert booking success and get booking ID
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            // Track the booking ID for summary logging
            TrackBookingId(TestContext.CurrentContext.Test.Name, "ConditionBooking", bookingResult.BookingId);

            TestContext.Out.WriteLine
            ($"ConditionBooking created successfully. Booking ID: {bookingResult.BookingId}");
        }

        [Test]
        [Category("FixedPrice")]
        [Category("PricingBooking")]
        public async Task Test_FixedPriceEnvelope_Should_Create_Booking_With_Fixed_Price()
        {
            // Use token from OneTimeSetUp
            Assert.That(_authToken, Is.Not.Null, "Authentication token should be available from OneTimeSetUp");

            // Create booking with fixed price envelope
            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest("FixedPrice Test Customer", "+61-123-456-003");
            string bookingEnvelope = await EnvelopeFactory.CreateFixedPriceEnvelopeAsync(bookingRequest, _authToken);

            // Create booking
            var response = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            // Assert
            await Expect(response).ToBeOKAsync();

            var responseText = await response.TextAsync();
            responseText.Should().NotBeNullOrEmpty("Response should not be empty");

            // Use SoapResponseHelper to assert booking success and get booking ID
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            // Track the booking ID for summary logging
            TrackBookingId(TestContext.CurrentContext.Test.Name, "FixedPrice", bookingResult.BookingId);

            TestContext.Out.WriteLine
            ($"FixedPrice booking created successfully. Booking ID: {bookingResult.BookingId}");
        }

        [Test]
        [Category("CreateAndCancelBooking")]
        public async Task Test_Create_And_Cancel_Standard_Booking()
        {
            // Use token from OneTimeSetUp
            Assert.That(_authToken, Is.Not.Null, "Authentication token should be available from OneTimeSetUp");

            // Create a standard booking
            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest("Test Customer", "0422090112");
            string bookingEnvelope = await EnvelopeFactory.CreateStandardBookingAsync(bookingRequest, _authToken);

            // Create booking
            var response = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            // Assert booking creation
            await Expect(response).ToBeOKAsync();

            var responseText = await response.TextAsync();
            responseText.Should().NotBeNullOrEmpty("Response should not be empty");

            // Use SoapResponseHelper to assert booking success and get booking ID
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            // Track the booking ID for summary logging
            TrackBookingId(TestContext.CurrentContext.Test.Name, "Booking", bookingResult.BookingId);

            TestContext.Out.WriteLine
            ($"Standard booking created successfully. Booking ID: {bookingResult.BookingId}");

            // Cancel the booking
            await CancelBookingAsync(bookingResult.BookingId);
        }


        [Test]
        [Category("RequestedDriver")]
        [Category("DriverBooking")]
        public async Task Test_RequestedDriverEnvelope_Should_Create_Booking_With_Specific_Driver()
        {
            // Use token from OneTimeSetUp
            Assert.That(_authToken, Is.Not.Null, "Authentication token should be available from OneTimeSetUp");

            // Create booking with requested driver envelope
            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest("RequestedDriver Test Customer", "+61-123-456-004");
            string bookingEnvelope = await EnvelopeFactory.CreateRequestedDriverEnvelopeAsync(bookingRequest, _authToken);

            // Create booking
            var response = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            // Assert
            await Expect(response).ToBeOKAsync();

            var responseText = await response.TextAsync();
            responseText.Should().NotBeNullOrEmpty("Response should not be empty");

            // Use SoapResponseHelper to assert booking success and get booking ID
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            // Track the booking ID for summary logging
            TrackBookingId(TestContext.CurrentContext.Test.Name, "RequestedDriver", bookingResult.BookingId);

            TestContext.Out.WriteLine
            ($"RequestedDriver booking created successfully. Booking ID: {bookingResult.BookingId}");
        }

        [Test]
        [Category("CoverJob")]
        [Category("JobConfiguration")]
        public async Task Test_CoverJobEnvelope_Should_Create_Booking_With_CoverJob_Configuration()
        {
            // Use token from OneTimeSetUp
            Assert.That(_authToken, Is.Not.Null, "Authentication token should be available from OneTimeSetUp");

            // Create booking with cover job envelope
            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest("CoverJob Test Customer", "+61-123-456-005");
            string bookingEnvelope = await EnvelopeFactory.CreateCoverJobEnvelopeAsync(bookingRequest, _authToken);

            // Create booking
            var response = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            // Assert
            await Expect(response).ToBeOKAsync();

            var responseText = await response.TextAsync();
            responseText.Should().NotBeNullOrEmpty("Response should not be empty");

            // Use SoapResponseHelper to assert booking success and get booking ID
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            // Track the booking ID for summary logging
            TrackBookingId(TestContext.CurrentContext.Test.Name, "CoverJob", bookingResult.BookingId);

            TestContext.Out.WriteLine
            ($"CoverJob booking created successfully. Booking ID: {bookingResult.BookingId}");
        }

        [Test]
        [Category("AdvancedBooking")]
        [Category("AdvancedConfiguration")]
        public async Task Test_AdvancedBookingEnvelope_Should_Create_Booking_With_Advanced_Booking()
        {
            // Use token from OneTimeSetUp
            Assert.That(_authToken, Is.Not.Null, "Authentication token should be available from OneTimeSetUp");

            // Create booking with advanced booking envelope
            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest("AdvancedBooking Test Customer", "+61-123-456-006");
            string bookingEnvelope = await EnvelopeFactory.CreateAdvancedBookingEnvelopeAsync(bookingRequest, _authToken);

            // Create booking
            var response = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            // Assert
            await Expect(response).ToBeOKAsync();

            var responseText = await response.TextAsync();
            responseText.Should().NotBeNullOrEmpty("Response should not be empty");

            // Use SoapResponseHelper to assert booking success and get booking ID
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            // Track the booking ID for summary logging
            TrackBookingId(TestContext.CurrentContext.Test.Name, "AdvancedBooking", bookingResult.BookingId);

            TestContext.Out.WriteLine
            ($"AdvancedBooking created successfully. Booking ID: {bookingResult.BookingId}");
        }

        [Test]
        [Category("Booking")]
        [Category("Conditions")]
        [Category("Standard Conditions")]
        [Category("Extended Conditions")]
        public async Task Test_Create_Booking_Standard_Extended_Condition()
        {
            Assert.That(_authToken, Is.Not.Null);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest("Test Customer", "0422090112");

            // Get both envelope and sent conditions
            var conditionalBookingResult = await EnvelopeFactory.CreateConditionalBookingWithConditionsAsync(bookingRequest, _authToken);

            // Extract the entire Conditions element from BookingRequest XML
            var sentConditionsElement = SoapResponseHelper.ExtractConditionsElementFromBookingRequest(conditionalBookingResult.Envelope);

            var response = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = conditionalBookingResult.Envelope
            });

            await Expect(response).ToBeOKAsync();
            var responseText = await response.TextAsync();
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            TrackBookingId(TestContext.CurrentContext.Test.Name, "Booking", bookingResult.BookingId);

            TestContext.Out.WriteLine($"Booking created successfully with Standard+Extended conditions. Booking ID: {bookingResult.BookingId}");

            // Get the booking and compare conditions elements
            await GetBookingAndCompareConditionsElementsAsync(bookingResult.BookingId, sentConditionsElement);

            // Cancel the booking
            await CancelBookingAsync(bookingResult.BookingId);
        }
        [Test]
        [Category("Integration")]
        [Category("Workflow")]
        [Category("AllEnvelopes")]
        public async Task Test_All_Envelopes_Sequential_Workflow()
        {
            var startTime = DateTime.Now;

            // Use token from OneTimeSetUp
            Assert.That(_authToken, Is.Not.Null, "Authentication token should be available from OneTimeSetUp");

            var bookingIds = new List<string>();
            var envelopeTypes = new List<string>();

            // Test all envelope types using the factory
            var envelopeTestData = new[]
            {
            ("AssignedVehicle", "Sequential AssignedVehicle", "+61-123-456-101"),
            ("ConditionBooking", "Sequential Condition", "+61-123-456-102"),
            ("FixedPrice", "Sequential FixedPrice", "+61-123-456-103"),
            ("RequestedDriver", "Sequential RequestedDriver", "+61-123-456-104"),
            ("CoverJob", "Sequential CoverJob", "+61-123-456-105"),
            ("AdvancedBooking", "Sequential AdvancedBooking", "+61-123-456-106")
        };

            foreach (var (envelopeType, customerName, phone) in envelopeTestData)
            {
                var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phone);
                string envelope = await EnvelopeFactory.CreateEnvelopeByTypeAsync(envelopeType, bookingRequest, _authToken);
                var bookingId = await ExecuteBookingRequest(envelope, envelopeType);
                bookingIds.Add(bookingId);
                envelopeTypes.Add(envelopeType);

                // Track each booking ID for summary logging
                TrackBookingId(TestContext.CurrentContext.Test.Name, envelopeType, bookingId);
            }

            // Assert all bookings were created successfully
            Assert.That(bookingIds, Has.Count.EqualTo(6), "All 6 envelope types should create bookings successfully");
            Assert.That(bookingIds, Is.Unique, "All booking IDs should be unique");

            var endTime = DateTime.Now;
            var duration = endTime - startTime;

            TestContext.Out.WriteLine
            ($"All envelope types tested successfully in {duration.TotalMilliseconds}ms:");
            for (int i = 0; i < bookingIds.Count; i++)
            {
                TestContext.Out.WriteLine
                ($"  {envelopeTypes[i]}: {bookingIds[i]}");
            }
        }



        private async Task<string> ExecuteBookingRequest(string bookingEnvelope, string envelopeType)
        {
            return await SoapApiTestHelper.ExecuteBookingRequestAsync(_apiContext!, bookingEnvelope, envelopeType);
        }

        /// <summary>
        /// Helper method to track booking IDs created during test execution
        /// </summary>
        /// <param name="testName">Name of the test that created the booking</param>
        /// <param name="envelopeType">Type of envelope used</param>
        /// <param name="bookingId">The booking ID that was created</param>
        private static void TrackBookingId(string testName, string envelopeType, string bookingId)
        {
            lock (_bookingIdsLock)
            {
                _allBookingIds.Add((testName, envelopeType, bookingId, DateTime.Now));
            }
        }

        /// <summary>
        /// Log all booking IDs created during test execution
        /// </summary>
        private static void LogAllBookingIds()
        {
            lock (_bookingIdsLock)
            {
                if (_allBookingIds.Count == 0)
                {
                    TestContext.Out.WriteLine("=== BOOKING IDS SUMMARY ===");
                    TestContext.Out.WriteLine("No booking IDs were created during this test run.");
                    TestContext.Out.WriteLine("============================");
                    return;
                }

                TestContext.Out.WriteLine("=== BOOKING IDS SUMMARY ===");
                TestContext.Out.WriteLine($"Total bookings created: {_allBookingIds.Count}");
                TestContext.Out.WriteLine("============================");

                // Group by test name for better organization
                var groupedBookings = _allBookingIds.GroupBy(b => b.TestName).OrderBy(g => g.Key);

                foreach (var testGroup in groupedBookings)
                {
                    TestContext.Out.WriteLine($"\n[{testGroup.Key}]");
                    foreach (var booking in testGroup.OrderBy(b => b.CreatedAt))
                    {
                        TestContext.Out.WriteLine($"  {booking.EnvelopeType}: {booking.BookingId} (Created: {booking.CreatedAt:yyyy-MM-dd HH:mm:ss})");
                    }
                }

                TestContext.Out.WriteLine("\n=== ALL BOOKING IDS (Chronological) ===");
                foreach (var booking in _allBookingIds.OrderBy(b => b.CreatedAt))
                {
                    TestContext.Out.WriteLine($"{booking.CreatedAt:yyyy-MM-dd HH:mm:ss} | {booking.TestName} | {booking.EnvelopeType} | {booking.BookingId}");
                }

                TestContext.Out.WriteLine("\n=== BOOKING IDS ONLY (for easy copy/paste) ===");
                var bookingIdsOnly = _allBookingIds.Select(b => b.BookingId).ToList();
                TestContext.Out.WriteLine(string.Join(", ", bookingIdsOnly));
                TestContext.Out.WriteLine("===============================================");
            }
        }

        /// <summary>
        /// Cancels a booking using the provided booking ID
        /// </summary>
        /// <param name="bookingId">The ID of the booking to cancel</param>
        private async Task CancelBookingAsync(string bookingId)
        {
            Assert.That(bookingId, Is.Not.Null.And.Not.Empty, "Booking ID should not be null or empty");

            // Create cancellation envelope using the same auth token
            string cancelEnvelope = await EnvelopeFactory.CreateCancelBookingEnvelopeAsync(bookingId, _authToken);

            // Send cancellation request
            var cancelResponse = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CancelBooking"
                },
                Data = cancelEnvelope
            });

            // Assert cancellation response
            await Expect(cancelResponse).ToBeOKAsync();

            var cancelResponseText = await cancelResponse.TextAsync();
            cancelResponseText.Should().NotBeNullOrEmpty("Cancel response should not be empty");

            // Verify cancellation was successful
            SoapResponseHelper.AssertCancellationSuccess(cancelResponseText);

            TestContext.Out.WriteLine($"Booking {bookingId} cancelled successfully");
        }
        /// <summary>
        /// Get a booking details using the provided booking ID
        /// </summary>
        /// <param name="bookingId">The ID of the booking to retrieve</param>
        private async Task GetBookingAsync(string bookingId)
        {
            Assert.That(bookingId, Is.Not.Null.And.Not.Empty, "Booking ID should not be null or empty");

            // Create getBooking envelope using the same auth token
            string getBookingEnvelope = await EnvelopeFactory.CreateGetBookingAsync(bookingId, _authToken);

            // Send cancellation request
            var getBookingResponse = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/GetBooking"
                },
                Data = getBookingEnvelope
            });

            // Assert getBooking response
            await Expect(getBookingResponse).ToBeOKAsync();

            var getBookingResponseText = await getBookingResponse.TextAsync();
            getBookingResponseText.Should().NotBeNullOrEmpty("Get booking response should not be empty");

            // Verify booking retrieval was successful
            SoapResponseHelper.AssertGetBookingSuccess(getBookingResponseText);

            // Print all conditions returned in GetBookingResponse
            SoapResponseHelper.PrintBookingConditions(getBookingResponseText);

            TestContext.Out.WriteLine($"Booking {bookingId} returns the correct conditions");
        }

      

        /// <summary>
        /// Get a booking and compare sent conditions elements with received conditions elements
        /// </summary>
        /// <param name="bookingId">The ID of the booking to retrieve</param>
        /// <param name="sentConditionsElement">The conditions element that was sent in the booking request</param>
        private async Task GetBookingAndCompareConditionsElementsAsync(string bookingId, string sentConditionsElement)
        {
            Assert.That(bookingId, Is.Not.Null.And.Not.Empty, "Booking ID should not be null or empty");

            // Create getBooking envelope using the same auth token
            string getBookingEnvelope = await EnvelopeFactory.CreateGetBookingAsync(bookingId, _authToken);

            // Send getBooking request
            var getBookingResponse = await _apiContext!.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/GetBooking"
                },
                Data = getBookingEnvelope
            });

            // Assert getBooking response
            await Expect(getBookingResponse).ToBeOKAsync();

            var getBookingResponseText = await getBookingResponse.TextAsync();
            getBookingResponseText.Should().NotBeNullOrEmpty("Get booking response should not be empty");

            // Verify booking retrieval was successful
            SoapResponseHelper.AssertGetBookingSuccess(getBookingResponseText);

            // Extract the Conditions element from GetBooking response
            var receivedConditionsElement = SoapResponseHelper.ExtractConditionsElementFromGetBookingResponse(getBookingResponseText);

            // Print comparison of sent vs received conditions elements
            SoapResponseHelper.PrintConditionsElementsComparison(sentConditionsElement, receivedConditionsElement);

            // Assert that conditions elements match
            bool conditionsMatch = SoapResponseHelper.CompareConditionsElements(sentConditionsElement, receivedConditionsElement);

            if (conditionsMatch)
            {
                TestContext.Out.WriteLine($"✓ PASS: Conditions elements match for booking {bookingId}");
            }
            else
            {
                TestContext.Out.WriteLine($"✗ FAIL: Conditions elements do not match for booking {bookingId}");
                Assert.Fail($"Conditions elements do not match.\nSent: {sentConditionsElement}\nReceived: {receivedConditionsElement}");
            }
        }
    }
}
