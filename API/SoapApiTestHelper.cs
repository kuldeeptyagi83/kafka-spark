using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Linq;
using System.Linq;
using Microsoft.Playwright;
using DispatchSoapApiClient.Models;
using DispatchSoapApiClient.Utils;
using NUnit.Framework;

namespace DispatchSoapApiClient.Tests
{
    public static class SoapApiTestHelper
    {
        public static async Task<string> AuthenticateAsync(IAPIRequestContext apiContext, string baseUrl, string username, string password)
        {
            string authEnvelopeTemplate = await File.ReadAllTextAsync("TestData/AuthenticationEnvelope.xml");
            string formattedAuthEnvelope = authEnvelopeTemplate
                .Replace("{username}", username)
                .Replace("{password}", password);

            var response = await apiContext.PostAsync("/dispatch/authenticationwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml;charset=UTF-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/authentication/Authenticate",
                },
                Data = formattedAuthEnvelope
            });

            if (!response.Ok)
            {
                throw new Exception($"Authentication failed: HTTP {response.Status}");
            }

            var responseText = await response.TextAsync();
            var xmlDoc = XDocument.Parse(responseText);
            var authResult = xmlDoc.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "AuthenticateResult");

            if (authResult != null)
            {
                var succeeded = authResult.Elements().FirstOrDefault(x => x.Name.LocalName == "Succeeded")?.Value;
                if (string.Equals(succeeded, "true", StringComparison.OrdinalIgnoreCase))
                {
                    var token = authResult.Elements().FirstOrDefault(x => x.Name.LocalName == "Token")?.Value;
                    TestContext.Out.WriteLine($"Authentication completed. Token: {token}");
                    return token!;
                }
                else
                {
                    var error = authResult.Elements().FirstOrDefault(x => x.Name.LocalName == "Error")?.Value;
                    var errorMessage = authResult.Elements().FirstOrDefault(x => x.Name.LocalName == "ErrorMessage")?.Value;
                    throw new Exception($"Authentication failed: {error} --> {errorMessage}");
                }
            }
            throw new Exception("Authentication failed: No AuthenticateResult found in response.");
        }

        public static BookingRequest CreateTestBookingRequest(string customerName = "TestAutomationUser", string phone = "+61-123-456-789")
        {
            return new BookingRequest
            {
                CustomerName = customerName,
                CustomerPhone = phone,
                CustomerEmail = "autoCar3@example.com",
                PickupAddress = "123 Collins Street, Melbourne VIC 3000",
                DropoffAddress = "456 Bourke Street, Melbourne VIC 3000",
                BookingDate = DateTime.Now.AddHours(2),
                VehicleType = "Sedan",
                SpecialInstructions = "Please call upon arrival"
            };
        }

        public static async Task<string> ExecuteBookingRequestAsync(IAPIRequestContext apiContext, string bookingEnvelope, string envelopeType)
        {
            var response = await apiContext.PostAsync("/dispatch/bookingwebservice.asmx", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "text/xml; charset=utf-8",
                    ["SOAPAction"] = "http://schemas.mtdata.com.au/dispatch/2.20.0/booking/CreateBooking"
                },
                Data = bookingEnvelope
            });

            if (!response.Ok)
            {
                throw new Exception($"Booking request failed: HTTP {response.Status}");
            }

            var responseText = await response.TextAsync();
            if (string.IsNullOrEmpty(responseText))
            {
                throw new Exception("Response should not be empty");
            }

            SoapResponseHelper.AssertBookingSuccess(responseText);
            var bookingResult = SoapResponseHelper.ParseBookingResponse(responseText);

            TestContext.Out.WriteLine($"{envelopeType} booking created successfully. Booking ID: {bookingResult.BookingId}");
            return bookingResult.BookingId!;
        }
    }
}
