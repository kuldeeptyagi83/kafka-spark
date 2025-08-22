using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using DispatchSoapApiClient.Models;
using DispatchSoapApiClient.Utils;

namespace DispatchSoapApiClient.Utils
{
    public static class EnvelopeFactory
    {

        public static async Task<string> CreateAssignedVehicleEnvelopeAsync(BookingRequest bookingRequest, string? authToken)
        {
            if (string.IsNullOrEmpty(authToken))
            {
                throw new Exception("Authentication required. Please authenticate first.");
            }

            string envelopeTemplate = await File.ReadAllTextAsync("TestData/AssignedVehicleEnvelope.xml");
            return ReplaceBookingTokens(envelopeTemplate, bookingRequest, authToken);
        }

        public static async Task<string> CreateConditionBookingEnvelopeAsync(BookingRequest bookingRequest, string? authToken)
        {
            if (string.IsNullOrEmpty(authToken))
            {
                throw new Exception("Authentication required. Please authenticate first.");
            }

            string envelopeTemplate = await File.ReadAllTextAsync("TestData/ConditionBookingEnvelope.xml");
            return ReplaceBookingTokens(envelopeTemplate, bookingRequest, authToken);
        }
        /// Creates a SOAP envelope for canceling a booking using the CancelBooking.xml template
        /// </summary>
        /// <param name="bookingId">The ID of the booking to cancel</param>
        /// <param name="authToken">Authentication token for the API request</param>
        /// <returns>A populated SOAP envelope string ready for the cancel booking request</returns>
        public static async Task<string> CreateCancelBookingEnvelopeAsync(string bookingId, string authToken)
        {
            // Validate input parameters
            if (string.IsNullOrWhiteSpace(bookingId))
                throw new ArgumentException("Booking ID cannot be null or empty", nameof(bookingId));

            if (string.IsNullOrWhiteSpace(authToken))
                throw new ArgumentException("Authentication token cannot be null or empty", nameof(authToken));

            try
            {
                // Load the CancelBooking.xml template from TestData folder
                string templatePath = Path.Combine("TestData", "CancelBooking.xml");
                string template = await File.ReadAllTextAsync(templatePath);

                // Replace placeholders with actual values
                string populatedEnvelope = template
                    .Replace("{authenticationToken}", authToken)
                    .Replace("{bookingID}", bookingId);

                return populatedEnvelope;
            }
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"CancelBooking.xml template not found at TestData/CancelBooking.xml");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to create cancel booking envelope: {ex.Message}", ex);
            }
        }
        public static async Task<string> CreateFixedPriceEnvelopeAsync(BookingRequest bookingRequest, string? authToken)
        {
            if (string.IsNullOrEmpty(authToken))
            {
                throw new Exception("Authentication required. Please authenticate first.");
            }

            string envelopeTemplate = await File.ReadAllTextAsync("TestData/FixedPriceEnvelope.xml");
            return ReplaceBookingTokens(envelopeTemplate, bookingRequest, authToken);
        }
        public static async Task<string> CreateStandardBookingAsync(BookingRequest bookingRequest, string? authToken)
        {
            if (string.IsNullOrEmpty(authToken))
            {
                throw new Exception("Authentication required. Please authenticate first.");
            }

            string envelopeTemplate = await File.ReadAllTextAsync("TestData/StandardBooking.xml");
            return ReplaceBookingTokens(envelopeTemplate, bookingRequest, authToken);
        }

        public static async Task<string> CreateRequestedDriverEnvelopeAsync(BookingRequest bookingRequest, string? authToken)
        {
            if (string.IsNullOrEmpty(authToken))
            {
                throw new Exception("Authentication required. Please authenticate first.");
            }

            string envelopeTemplate = await File.ReadAllTextAsync("TestData/RequestedDriverEnvelope.xml");
            return ReplaceBookingTokens(envelopeTemplate, bookingRequest, authToken);
        }

        public static async Task<string> CreateCoverJobEnvelopeAsync(BookingRequest bookingRequest, string? authToken)
        {
            if (string.IsNullOrEmpty(authToken))
            {
                throw new Exception("Authentication required. Please authenticate first.");
            }

            string envelopeTemplate = await File.ReadAllTextAsync("TestData/CoverJobBookingEnvelope.xml");
            return ReplaceBookingTokens(envelopeTemplate, bookingRequest, authToken);
        }

        public static async Task<string> CreateAdvancedBookingEnvelopeAsync(BookingRequest bookingRequest, string? authToken)
        {
            if (string.IsNullOrEmpty(authToken))
            {
                throw new Exception("Authentication required. Please authenticate first.");
            }

            string envelopeTemplate = await File.ReadAllTextAsync("TestData/AdvancedBookingEnvelope.xml");
            return ReplaceAdvancedBookingTokens(envelopeTemplate, bookingRequest, authToken);
        }

        public static async Task<string> CreateEnvelopeByTypeAsync(string envelopeType, BookingRequest bookingRequest, string? authToken)
        {
            return envelopeType switch
            {
                "AssignedVehicle" => await CreateAssignedVehicleEnvelopeAsync(bookingRequest, authToken),
                "ConditionBooking" => await CreateConditionBookingEnvelopeAsync(bookingRequest, authToken),
                "FixedPrice" => await CreateFixedPriceEnvelopeAsync(bookingRequest, authToken),
                "Booking" => await CreateStandardBookingAsync(bookingRequest, authToken),
                "RequestedDriver" => await CreateRequestedDriverEnvelopeAsync(bookingRequest, authToken),
                "CoverJob" => await CreateCoverJobEnvelopeAsync(bookingRequest, authToken),
                "AdvancedBooking" => await CreateAdvancedBookingEnvelopeAsync(bookingRequest, authToken),
                _ => throw new ArgumentException($"Unknown envelope type: {envelopeType}")
            };
        }

        private static string ReplaceBookingTokens(string template, BookingRequest bookingRequest, string authToken)
        {
            return template
                .Replace("{authenticationToken}", authToken)
                .Replace("{ContactName}", bookingRequest.CustomerName)
                .Replace("{ContactPhoneNumber}", bookingRequest.CustomerPhone)
                .Replace("{ContactEmail}", bookingRequest.CustomerEmail)
                .Replace("{PickupCustomerName}", bookingRequest.CustomerName)
                .Replace("{PickupCustomerPhoneNumber}", bookingRequest.CustomerPhone)
                .Replace("{PickupCustomerEmail}", bookingRequest.CustomerEmail);
        }

        private static string ReplaceAdvancedBookingTokens(string template, BookingRequest bookingRequest, string authToken)
        {
            // For AdvancedBooking, we need to handle the specific time format
            var futureTime = DateTime.Now.AddHours(1).ToString("yyyy-MM-ddTHH:mm:ss");

            return template
                .Replace("{authenticationToken}", authToken)
                .Replace("{add1HToCurrentTime}", futureTime)
                .Replace("{ContactName}", bookingRequest.CustomerName)
                .Replace("{ContactPhoneNumber}", bookingRequest.CustomerPhone)
                .Replace("{ContactEmail}", bookingRequest.CustomerEmail)
                .Replace("{PickupCustomerName}", bookingRequest.CustomerName)
                .Replace("{PickupCustomerPhoneNumber}", bookingRequest.CustomerPhone)
                .Replace("{PickupCustomerEmail}", bookingRequest.CustomerEmail);
        }
        public static async Task<string> CreateConditionalBookingAsync(BookingRequest bookingRequest, string authToken)
        {
            var result = await CreateConditionalBookingWithConditionsAsync(bookingRequest, authToken);
            return result.Envelope;
        }

        public static async Task<ConditionalBookingResult> CreateConditionalBookingWithConditionsAsync(BookingRequest bookingRequest, string authToken)
        {
            // Load the XML template from file
            string xmlTemplate = await File.ReadAllTextAsync("TestData/ConditionalBooking.xml");
            
            // Determine full path to config.yaml relative to project root
            string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..\\..\\..\\"));
            string configPath = Path.Combine(projectRoot, "TestData", "config.yaml");

            // Load connection string and fleetID from config
            string connStr = ConfigurationHelper.GetConnectionString(configPath, "testDatabaseDotNet");
            int fleetId = ConfigurationHelper.GetFleetID(configPath);

            // Fetch conditions from DB
            var standardConditions = DatabaseHelper.GetActiveConditions(connStr);
            var extendedConditions = DatabaseHelper.GetActiveExtendedConditions(connStr);

            // Use first condition or empty
            var standardCondition = standardConditions.FirstOrDefault();
            var extendedCondition = extendedConditions.FirstOrDefault();

            // Track sent conditions
            var sentConditions = new List<string>();
            if (standardCondition != null)
            {
                sentConditions.Add(standardCondition.Name);
            }
            if (extendedCondition != null)
            {
                sentConditions.Add(extendedCondition.Name);
            }

            // Fill XML template
            var filledXml = xmlTemplate
                .Replace("{authenticationToken}", authToken)
                .Replace("{ContactName}", bookingRequest.CustomerName)
                .Replace("{ContactPhoneNumber}", bookingRequest.CustomerPhone)
                .Replace("{ContactEmail}", bookingRequest.CustomerEmail)
                .Replace("{PickupCustomerName}", bookingRequest.CustomerName)
                .Replace("{PickupCustomerPhoneNumber}", bookingRequest.CustomerPhone)
                .Replace("{PickupCustomerEmail}", bookingRequest.CustomerEmail)
                .Replace("{StandardCondition}",
                    standardCondition != null
                        ? $"<book:BookingCondition ID=\"{standardCondition.ID}\" Name=\"{standardCondition.Name}\"/>"
                        : string.Empty)
                .Replace("{ExtendedCondition}",
                    extendedCondition != null
                        ? $"<book:BookingCondition ID=\"{extendedCondition.ID}\" Name=\"{extendedCondition.Name}\"/>"
                        : string.Empty);

            return new ConditionalBookingResult
            {
                Envelope = filledXml,
                SentConditions = sentConditions
            };
        }
     /// Creates a SOAP envelope for retrieving a booking using the getBooking.xml template
        /// </summary>
        /// <param name="bookingId">The ID of the booking to retrieve</param>
        /// <param name="authToken">Authentication token for the API request</param>
        /// <returns>A populated SOAP envelope string ready for the retrieve booking request</returns>
        public static async Task<string> CreateGetBookingAsync(string bookingId, string authToken)
        {
            // Validate input parameters
            if (string.IsNullOrWhiteSpace(bookingId))
                throw new ArgumentException("Booking ID cannot be null or empty", nameof(bookingId));

            if (string.IsNullOrWhiteSpace(authToken))
                throw new ArgumentException("Authentication token cannot be null or empty", nameof(authToken));

            try
            {
                // Load the GetBooking.xml template from TestData folder
                string templatePath = Path.Combine("TestData", "GetBooking.xml");
                string template = await File.ReadAllTextAsync(templatePath);

                // Replace placeholders with actual values
                string populatedEnvelope = template
                    .Replace("{authenticationToken}", authToken)
                    .Replace("{bookingID}", bookingId);

                return populatedEnvelope;
            }
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"GetBooking.xml template not found at TestData/GetBooking.xml");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to create getBooking envelope: {ex.Message}", ex);
            }
        }
    
        public class ConditionalBookingResult
        {
            public string Envelope { get; set; }
            public List<string> SentConditions { get; set; }
            
            public ConditionalBookingResult()
            {
                SentConditions = new List<string>();
            }
        }
    }
}
