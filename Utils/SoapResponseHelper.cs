using System;
using System.Xml.Linq;
using System.Linq;
using FluentAssertions;

namespace SoapApiClient.Utils
{
    public static class SoapResponseHelper
    {
        public static SoapAuthenticationResult ParseAuthenticationResponse(string xmlResponse)
        {
            var xmlDoc = XDocument.Parse(xmlResponse);
            var authResult = xmlDoc.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "AuthenticateResult");

            authResult.Should().NotBeNull("AuthenticateResult should be present in response");

            var succeeded = authResult!.Elements().FirstOrDefault(x => x.Name.LocalName == "Succeeded")?.Value;
            var token = authResult.Elements().FirstOrDefault(x => x.Name.LocalName == "Token")?.Value;
            var error = authResult.Elements().FirstOrDefault(x => x.Name.LocalName == "Error")?.Value;
            var errorMessage = authResult.Elements().FirstOrDefault(x => x.Name.LocalName == "ErrorMessage")?.Value;

            return new SoapAuthenticationResult
            {
                Succeeded = string.Equals(succeeded, "true", StringComparison.OrdinalIgnoreCase),
                Token = token,
                Error = error,
                ErrorMessage = errorMessage
            };
        }

        public static SoapBookingResult ParseBookingResponse(string xmlResponse)
        {
            var xmlDoc = XDocument.Parse(xmlResponse);
            var bookingResult = xmlDoc.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "CreateBookingResult");

            bookingResult.Should().NotBeNull("CreateBookingResult should be present in response");

            var succeeded = bookingResult!.Elements().FirstOrDefault(x => x.Name.LocalName == "Succeeded")?.Value;
            var bookingId = bookingResult.Elements().FirstOrDefault(x => x.Name.LocalName == "BookingID")?.Value;
            var error = bookingResult.Elements().FirstOrDefault(x => x.Name.LocalName == "Error")?.Value;
            var errorMessage = bookingResult.Elements().FirstOrDefault(x => x.Name.LocalName == "ErrorMessage")?.Value;

            return new SoapBookingResult
            {
                Succeeded = string.Equals(succeeded, "true", StringComparison.OrdinalIgnoreCase),
                BookingId = bookingId,
                Error = error,
                ErrorMessage = errorMessage
            };
        }

        public static void AssertAuthenticationSuccess(string xmlResponse)
        {
            var result = ParseAuthenticationResponse(xmlResponse);
            
            result.Succeeded.Should().BeTrue("Authentication should succeed");
            result.Token.Should().NotBeNullOrEmpty("Authentication token should not be null or empty");
            result.Token!.Length.Should().BeGreaterThan(10, "Authentication token should be a reasonable length");
        }

        public static void AssertAuthenticationFailure(string xmlResponse)
        {
            var result = ParseAuthenticationResponse(xmlResponse);
            
            result.Succeeded.Should().BeFalse("Authentication should fail");
            result.Error.Should().NotBeNullOrEmpty("Error should be present");
            result.ErrorMessage.Should().NotBeNullOrEmpty("Error message should be present");
        }

        public static void AssertBookingSuccess(string xmlResponse)
        {
            var result = ParseBookingResponse(xmlResponse);
            
            result.Succeeded.Should().BeTrue("Booking should succeed");
            result.Error.Should().Be("None", "Error should be None for successful booking");
            result.BookingId.Should().NotBeNullOrEmpty("Booking ID should not be null or empty");
            result.BookingId.Should().MatchRegex(@"^\d+$", "Booking ID should be numeric");
        }

        public static void AssertBookingFailure(string xmlResponse)
        {
            var result = ParseBookingResponse(xmlResponse);
            
            result.Succeeded.Should().BeFalse("Booking should fail");
            result.Error.Should().NotBe("None", "Error should not be None for failed booking");
        }
    }

    public class SoapAuthenticationResult
    {
        public bool Succeeded { get; set; }
        public string? Token { get; set; }
        public string? Error { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class SoapBookingResult
    {
        public bool Succeeded { get; set; }
        public string? BookingId { get; set; }
        public string? Error { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
