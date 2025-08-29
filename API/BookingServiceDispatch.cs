using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;
using DispatchSoapApiClient.Models;
using DispatchSoapApiClient.Tests;
using DispatchSoapApiClient.Utils;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.API
{
    /// <summary>
    /// Shared service for creating different types of bookings via SOAP API
    /// This eliminates code duplication between DispatchSoapApiTests and IntegratedDispatchBookingTests
    /// </summary>
    public class BookingServiceDispatch
    {
        private static readonly ILogger<BookingServiceDispatch> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<BookingServiceDispatch>();

        private readonly IAPIRequestContext _apiContext;
        private readonly string _authToken;

        public BookingServiceDispatch(IAPIRequestContext apiContext, string authToken)
        {
            _apiContext = apiContext ?? throw new ArgumentNullException(nameof(apiContext));
            _authToken = authToken ?? throw new ArgumentNullException(nameof(authToken));
        }

        /// <summary>
        /// Creates an assigned vehicle booking via API
        /// </summary>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        public async Task<string> CreateAssignedVehicleBooking(string customerName = "Assigned Vehicle Test Customer", string phoneNumber = "+61-123-456-001")
        {
            Logger.LogInformation("Creating assigned vehicle booking via API for customer: {CustomerName}", customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);
            string bookingEnvelope = await EnvelopeFactory.CreateAssignedVehicleEnvelopeAsync(bookingRequest, _authToken);

            var bookingResult = await ExecuteBookingRequest(bookingEnvelope, "AssignedVehicle");

            Logger.LogInformation("AssignedVehicle booking created successfully. Booking ID: {BookingId}", bookingResult.BookingId);
            return bookingResult.BookingId;
        }

        /// <summary>
        /// Creates a condition booking via API
        /// </summary>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        public async Task<string> CreateConditionBooking(string customerName = "Condition Test Customer", string phoneNumber = "+61-123-456-002")
        {
            Logger.LogInformation("Creating condition booking via API for customer: {CustomerName}", customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);
            string bookingEnvelope = await EnvelopeFactory.CreateConditionBookingEnvelopeAsync(bookingRequest, _authToken);

            var bookingResult = await ExecuteBookingRequest(bookingEnvelope, "ConditionBooking");

            Logger.LogInformation("ConditionBooking created successfully. Booking ID: {BookingId}", bookingResult.BookingId);
            return bookingResult.BookingId;
        }

        /// <summary>
        /// Creates a fixed price booking via API
        /// </summary>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        public async Task<string> CreateFixedPriceBooking(string customerName = "FixedPrice Test Customer", string phoneNumber = "+61-123-456-003")
        {
            Logger.LogInformation("Creating fixed price booking via API for customer: {CustomerName}", customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);
            string bookingEnvelope = await EnvelopeFactory.CreateFixedPriceEnvelopeAsync(bookingRequest, _authToken);

            var bookingResult = await ExecuteBookingRequest(bookingEnvelope, "FixedPrice");

            Logger.LogInformation("FixedPrice booking created successfully. Booking ID: {BookingId}", bookingResult.BookingId);
            return bookingResult.BookingId;
        }

        /// <summary>
        /// Creates a requested driver booking via API
        /// </summary>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        public async Task<string> CreateRequestedDriverBooking(string customerName = "RequestedDriver Test Customer", string phoneNumber = "+61-123-456-004")
        {
            Logger.LogInformation("Creating requested driver booking via API for customer: {CustomerName}", customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);
            string bookingEnvelope = await EnvelopeFactory.CreateRequestedDriverEnvelopeAsync(bookingRequest, _authToken);

            var bookingResult = await ExecuteBookingRequest(bookingEnvelope, "RequestedDriver");

            Logger.LogInformation("RequestedDriver booking created successfully. Booking ID: {BookingId}", bookingResult.BookingId);
            return bookingResult.BookingId;
        }

        /// <summary>
        /// Creates a cover job booking via API
        /// </summary>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        public async Task<string> CreateCoverJobBooking(string customerName = "CoverJob Test Customer", string phoneNumber = "+61-123-456-005")
        {
            Logger.LogInformation("Creating cover job booking via API for customer: {CustomerName}", customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);
            string bookingEnvelope = await EnvelopeFactory.CreateCoverJobEnvelopeAsync(bookingRequest, _authToken);

            var bookingResult = await ExecuteBookingRequest(bookingEnvelope, "CoverJob");

            Logger.LogInformation("CoverJob booking created successfully. Booking ID: {BookingId}", bookingResult.BookingId);
            return bookingResult.BookingId;
        }

        /// <summary>
        /// Creates an advanced booking via API
        /// </summary>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        public async Task<string> CreateAdvancedBooking(string customerName = "AdvancedBooking Test Customer", string phoneNumber = "+61-123-456-006")
        {
            Logger.LogInformation("Creating advanced booking via API for customer: {CustomerName}", customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);
            string bookingEnvelope = await EnvelopeFactory.CreateAdvancedBookingEnvelopeAsync(bookingRequest, _authToken);

            var bookingResult = await ExecuteBookingRequest(bookingEnvelope, "AdvancedBooking");

            Logger.LogInformation("AdvancedBooking created successfully. Booking ID: {BookingId}", bookingResult.BookingId);
            return bookingResult.BookingId;
        }

        /// <summary>
        /// Generic method to create any type of booking via API
        /// </summary>
        /// <param name="bookingType">Type of booking to create (AssignedVehicle, ConditionBooking, FixedPrice, RequestedDriver, CoverJob, AdvancedBooking)</param>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        public async Task<string> CreateBookingByType(string bookingType, string customerName, string phoneNumber)
        {
            Logger.LogInformation("Creating {BookingType} booking via API for customer: {CustomerName}", bookingType, customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);
            string bookingEnvelope = await EnvelopeFactory.CreateEnvelopeByTypeAsync(bookingType, bookingRequest, _authToken);

            var bookingResult = await ExecuteBookingRequest(bookingEnvelope, bookingType);

            Logger.LogInformation("{BookingType} booking created successfully. Booking ID: {BookingId}", bookingType, bookingResult.BookingId);
            return bookingResult.BookingId;
        }

        /// <summary>
        /// Creates a standard booking via API
        /// </summary>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>The booking ID of the created booking</returns>
        public async Task<string> CreateStandardBooking(string customerName = "Standard Test Customer", string phoneNumber = "0422090112")
        {
            Logger.LogInformation("Creating standard booking via API for customer: {CustomerName}", customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);
            string bookingEnvelope = await EnvelopeFactory.CreateStandardBookingAsync(bookingRequest, _authToken);

            var bookingResult = await ExecuteBookingRequest(bookingEnvelope, "Standard");

            Logger.LogInformation("Standard booking created successfully. Booking ID: {BookingId}", bookingResult.BookingId);
            return bookingResult.BookingId;
        }

        /// <summary>
        /// Creates a conditional booking with standard and extended conditions via API
        /// </summary>
        /// <param name="customerName">Customer name for the booking</param>
        /// <param name="phoneNumber">Phone number for the booking</param>
        /// <returns>A tuple containing the booking ID and the sent conditions element for comparison</returns>
        public async Task<(string BookingId, string SentConditionsElement)> CreateConditionalBookingWithConditions(string customerName = "Conditional Test Customer", string phoneNumber = "0422090112")
        {
            Logger.LogInformation("Creating conditional booking with conditions via API for customer: {CustomerName}", customerName);

            var bookingRequest = SoapApiTestHelper.CreateTestBookingRequest(customerName, phoneNumber);

            // Get both envelope and sent conditions
            var conditionalBookingResult = await EnvelopeFactory.CreateConditionalBookingWithConditionsAsync(bookingRequest, _authToken);

            // Extract the entire Conditions element from BookingRequest XML
            var sentConditionsElement = SoapResponseHelper.ExtractConditionsElementFromBookingRequest(conditionalBookingResult.Envelope);

            var bookingResult = await ExecuteBookingRequest(conditionalBookingResult.Envelope, "ConditionalWithConditions");

            Logger.LogInformation("Conditional booking with conditions created successfully. Booking ID: {BookingId}", bookingResult.BookingId);
            return (bookingResult.BookingId, sentConditionsElement);
        }

        /// <summary>
        /// Cancels a booking using the provided booking ID
        /// </summary>
        /// <param name="bookingId">The ID of the booking to cancel</param>
        /// <returns>Task representing the async operation</returns>
        public async Task CancelBooking(string bookingId)
        {
            Logger.LogInformation("Cancelling booking via API. Booking ID: {BookingId}", bookingId);

            if (string.IsNullOrEmpty(bookingId))
            {
                throw new ArgumentException("Booking ID should not be null or empty", nameof(bookingId));
            }

            // Create cancellation envelope using the same auth token
            string cancelEnvelope = await EnvelopeFactory.CreateCancelBookingEnvelopeAsync(bookingId, _authToken);

            // Send cancellation request
            var cancelResponse = await _apiContext.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CancelBooking"
                },
                Data = cancelEnvelope
            });

            // Assert cancellation response
            cancelResponse.Status.Should().Be(200, "Cancellation API response should be successful");

            var cancelResponseText = await cancelResponse.TextAsync();
            cancelResponseText.Should().NotBeNullOrEmpty("Cancel response should not be empty");

            // Verify cancellation was successful
            SoapResponseHelper.AssertCancellationSuccess(cancelResponseText);

            Logger.LogInformation("Booking {BookingId} cancelled successfully", bookingId);
        }

        /// <summary>
        /// Gets booking details and compares sent conditions elements with received conditions elements
        /// </summary>
        /// <param name="bookingId">The ID of the booking to retrieve</param>
        /// <param name="sentConditionsElement">The conditions element that was sent in the booking request</param>
        /// <returns>True if conditions match, false otherwise</returns>
        public async Task<bool> GetBookingAndCompareConditionsElements(string bookingId, string sentConditionsElement)
        {
            Logger.LogInformation("Getting booking and comparing conditions elements. Booking ID: {BookingId}", bookingId);

            if (string.IsNullOrEmpty(bookingId))
            {
                throw new ArgumentException("Booking ID should not be null or empty", nameof(bookingId));
            }

            // Create getBooking envelope using the same auth token
            string getBookingEnvelope = await EnvelopeFactory.CreateGetBookingAsync(bookingId, _authToken);

            // Send getBooking request
            var getBookingResponse = await _apiContext.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/GetBooking"
                },
                Data = getBookingEnvelope
            });

            // Assert getBooking response
            getBookingResponse.Status.Should().Be(200, "GetBooking API response should be successful");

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

            Logger.LogInformation("Conditions comparison result for booking {BookingId}: {Match}", bookingId, conditionsMatch ? "MATCH" : "NO MATCH");
            return conditionsMatch;
        }

        /// <summary>
        /// Creates multiple bookings of different types in sequence
        /// </summary>
        /// <param name="bookingTypes">Array of booking types to create</param>
        /// <param name="baseCustomerName">Base customer name (will be appended with booking type)</param>
        /// <param name="basePhoneNumber">Base phone number (will be modified for each booking)</param>
        /// <returns>Dictionary mapping booking type to booking ID</returns>
        public async Task<Dictionary<string, string>> CreateMultipleBookings(string[] bookingTypes, string baseCustomerName = "Multi Test Customer", string basePhoneNumber = "+61-123-456-")
        {
            Logger.LogInformation("Creating {Count} bookings of different types", bookingTypes.Length);

            var bookingIds = new Dictionary<string, string>();

            for (int i = 0; i < bookingTypes.Length; i++)
            {
                string bookingType = bookingTypes[i];
                string customerName = $"{baseCustomerName} {bookingType}";
                string phoneNumber = $"{basePhoneNumber}{(100 + i):D3}";

                string bookingId = await CreateBookingByType(bookingType, customerName, phoneNumber);
                bookingIds[bookingType] = bookingId;

                // Small delay between bookings
                await Task.Delay(500);
            }

            Logger.LogInformation("Created {Count} bookings successfully", bookingIds.Count);
            return bookingIds;
        }

        /// <summary>
        /// Private helper method to execute the booking request and handle the response
        /// </summary>
        /// <param name="bookingEnvelope">The SOAP envelope for the booking</param>
        /// <param name="bookingType">The type of booking being created</param>
        /// <returns>The parsed booking result</returns>
        private async Task<SoapBookingResult> ExecuteBookingRequest(string bookingEnvelope, string bookingType)
        {
            var response = await _apiContext.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            // Assert response is successful
            response.Status.Should().Be(200, $"API response should be successful for {bookingType} booking");

            var responseText = await response.TextAsync();
            responseText.Should().NotBeNullOrEmpty($"Response should not be empty for {bookingType} booking");

            // Use SoapResponseHelper to assert booking success and get booking ID
            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            return bookingResult;
        }
    }
}
