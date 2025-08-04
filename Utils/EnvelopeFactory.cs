using System;
using System.Threading.Tasks;
using System.IO;
using DispatchSoapApiClient.Models;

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

        public static async Task<string> CreateFixedPriceEnvelopeAsync(BookingRequest bookingRequest, string? authToken)
        {
            if (string.IsNullOrEmpty(authToken))
            {
                throw new Exception("Authentication required. Please authenticate first.");
            }

            string envelopeTemplate = await File.ReadAllTextAsync("TestData/FixedPriceEnvelope.xml");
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
    }
}
