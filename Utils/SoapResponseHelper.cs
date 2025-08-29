using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using FluentAssertions;

namespace DispatchSoapApiClient.Utils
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
        public static SoapCancellationResult ParseCancellationResponse(string xmlResponse)
        {
            var xmlDoc = XDocument.Parse(xmlResponse);
            var cancellationResult = xmlDoc.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "CancelBookingResult");

            cancellationResult.Should().NotBeNull("CancelBookingResult should be present in response");

            var succeeded = cancellationResult!.Elements().FirstOrDefault(x => x.Name.LocalName == "Succeeded")?.Value;
            var error = cancellationResult.Elements().FirstOrDefault(x => x.Name.LocalName == "Error")?.Value;
            var errorMessage = cancellationResult.Elements().FirstOrDefault(x => x.Name.LocalName == "ErrorMessage")?.Value;

            return new SoapCancellationResult
            {
                Succeeded = string.Equals(succeeded, "true", StringComparison.OrdinalIgnoreCase),
                Error = error,
                ErrorMessage = errorMessage
            };
        }

        public static SoapGetBookingResult ParseGetBookingResponse(string xmlResponse)
        {
            var xmlDoc = XDocument.Parse(xmlResponse);
            var GetBookingResult = xmlDoc.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "GetBookingResult");

            GetBookingResult.Should().NotBeNull("GetBookingResult should be present in response");

            var succeeded = GetBookingResult!.Elements().FirstOrDefault(x => x.Name.LocalName == "Succeeded")?.Value;
            var error = GetBookingResult.Elements().FirstOrDefault(x => x.Name.LocalName == "Error")?.Value;
            var errorMessage = GetBookingResult.Elements().FirstOrDefault(x => x.Name.LocalName == "ErrorMessage")?.Value;

            // Extract conditions only if they are present in the GetBookingResult
            var conditions = new List<string>();
            
            // Look for Conditions element anywhere in the GetBookingResult
            var conditionsElement = xmlDoc.Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "Conditions");
            
            if (conditionsElement != null)
            {
                // Look for BookingCondition elements and extract the Name attribute
                var conditionElements = conditionsElement.Elements().Where(x => x.Name.LocalName == "BookingCondition");
                foreach (var condition in conditionElements)
                {
                    var nameAttribute = condition.Attribute("Name")?.Value?.Trim();
                    if (!string.IsNullOrEmpty(nameAttribute))
                    {
                        conditions.Add(nameAttribute);
                    }
                }
            }

            return new SoapGetBookingResult
            {
                Succeeded = string.Equals(succeeded, "true", StringComparison.OrdinalIgnoreCase),
                Error = error,
                ErrorMessage = errorMessage,
                Conditions = conditions
            };
        }

        public static void PrintBookingConditions(string xmlResponse)
        {
            var result = ParseGetBookingResponse(xmlResponse);
            
            if (result.Conditions != null && result.Conditions.Count > 0)
            {
                Console.WriteLine("=== BOOKING CONDITIONS ===");
                Console.WriteLine($"Total conditions found: {result.Conditions.Count}");
                Console.WriteLine("===========================");
                
                for (int i = 0; i < result.Conditions.Count; i++)
                {
                    Console.WriteLine($"Condition {i + 1}: {result.Conditions[i]}");
                }
                
                Console.WriteLine("===========================");
            }
            else
            {
                Console.WriteLine("No conditions found in the booking response.");
            }
        }

        public static string ExtractConditionsElementFromBookingRequest(string bookingRequestXml)
        {
            try
            {
                var xmlDoc = XDocument.Parse(bookingRequestXml);
                
                // Find the Conditions element that contains BookingCondition elements
                var conditionsElement = xmlDoc.Descendants()
                    .FirstOrDefault(x => x.Name.LocalName == "Conditions" &&
                                    x.Elements().Any(e => e.Name.LocalName == "BookingCondition"));
                
                if (conditionsElement != null)
                {
                    return conditionsElement.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting conditions element from booking request: {ex.Message}");
            }
            
            return string.Empty;
        }

        public static string ExtractConditionsElementFromGetBookingResponse(string getBookingResponseXml)
        {
            try
            {
                var xmlDoc = XDocument.Parse(getBookingResponseXml);
                
                // Look for Conditions element anywhere in the GetBooking response
                var conditionsElement = xmlDoc.Descendants()
                    .FirstOrDefault(x => x.Name.LocalName == "Conditions");

                if (conditionsElement != null)
                {
                    return conditionsElement.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting conditions element from GetBooking response: {ex.Message}");
            }
            
            return string.Empty;
        }

        public static List<string> ExtractConditionsFromBookingRequest(string bookingRequestXml)
        {
            var conditions = new List<string>();
            
            try
            {
                var xmlDoc = XDocument.Parse(bookingRequestXml);
                
                // Find the Conditions element in the booking request
                var conditionsElements = xmlDoc.Descendants()
                    .Where(x => x.Name.LocalName == "Conditions");
                
                foreach (var conditionsElement in conditionsElements)
                {
                    // Look for BookingCondition elements and extract the Name attribute
                    var conditionElements = conditionsElement.Elements()
                        .Where(x => x.Name.LocalName == "BookingCondition");
                    
                    foreach (var condition in conditionElements)
                    {
                        var nameAttribute = condition.Attribute("Name")?.Value?.Trim();
                        if (!string.IsNullOrEmpty(nameAttribute))
                        {
                            conditions.Add(nameAttribute);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting conditions from booking request: {ex.Message}");
            }
            
            return conditions;
        }

        public static bool CompareConditionsElements(string sentConditionsXml, string receivedConditionsXml)
        {
            try
            {
                // If both are empty, they match
                if (string.IsNullOrWhiteSpace(sentConditionsXml) && string.IsNullOrWhiteSpace(receivedConditionsXml))
                    return true;
                
                // If one is empty and the other isn't, they don't match
                if (string.IsNullOrWhiteSpace(sentConditionsXml) || string.IsNullOrWhiteSpace(receivedConditionsXml))
                    return false;

                // Parse both XML elements
                var sentElement = XElement.Parse(sentConditionsXml);
                var receivedElement = XElement.Parse(receivedConditionsXml);

                // Get all BookingCondition elements from both
                var sentConditions = sentElement.Elements()
                    .Where(x => x.Name.LocalName == "BookingCondition")
                    .Select(x => new { ID = x.Attribute("ID")?.Value, Name = x.Attribute("Name")?.Value })
                    .OrderBy(x => x.ID)
                    .ToList();

                var receivedConditions = receivedElement.Elements()
                    .Where(x => x.Name.LocalName == "BookingCondition")
                    .Select(x => new { ID = x.Attribute("ID")?.Value, Name = x.Attribute("Name")?.Value })
                    .OrderBy(x => x.ID)
                    .ToList();

                // Compare counts
                if (sentConditions.Count != receivedConditions.Count)
                    return false;

                // Compare each condition (ID and Name)
                for (int i = 0; i < sentConditions.Count; i++)
                {
                    if (sentConditions[i].ID != receivedConditions[i].ID ||
                        sentConditions[i].Name != receivedConditions[i].Name)
                        return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error comparing conditions elements: {ex.Message}");
                return false;
            }
        }

        public static void PrintConditionsElementsComparison(string sentConditionsXml, string receivedConditionsXml)
        {
            Console.WriteLine("=== CONDITIONS COMPARISON ===");
            
            // Extract and print sent conditions (ID and Name only)
            Console.WriteLine("Sent Conditions:");
            if (!string.IsNullOrWhiteSpace(sentConditionsXml))
            {
                try
                {
                    var sentElement = XElement.Parse(sentConditionsXml);
                    var sentConditions = sentElement.Elements()
                        .Where(x => x.Name.LocalName == "BookingCondition")
                        .Select(x => new { ID = x.Attribute("ID")?.Value, Name = x.Attribute("Name")?.Value })
                        .ToList();
                    
                    if (sentConditions.Count > 0)
                    {
                        foreach (var condition in sentConditions)
                        {
                            Console.WriteLine($"  ID={condition.ID}, Name={condition.Name}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("  No conditions found");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Error parsing sent conditions: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("  No conditions element found in BookingRequest");
            }
            
            // Extract and print received conditions (ID and Name only)
            Console.WriteLine("Received Conditions:");
            if (!string.IsNullOrWhiteSpace(receivedConditionsXml))
            {
                try
                {
                    var receivedElement = XElement.Parse(receivedConditionsXml);
                    var receivedConditions = receivedElement.Elements()
                        .Where(x => x.Name.LocalName == "BookingCondition")
                        .Select(x => new { ID = x.Attribute("ID")?.Value, Name = x.Attribute("Name")?.Value })
                        .ToList();
                    
                    if (receivedConditions.Count > 0)
                    {
                        foreach (var condition in receivedConditions)
                        {
                            Console.WriteLine($"  ID={condition.ID}, Name={condition.Name}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("  No conditions found");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Error parsing received conditions: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("  No conditions element found in GetBooking response");
            }
            
            bool match = CompareConditionsElements(sentConditionsXml, receivedConditionsXml);
            Console.WriteLine($"Conditions Match: {(match ? "✓ PASS" : "✗ FAIL")}");
            Console.WriteLine("==============================");
        }

        public static bool CompareConditions(List<string> sentConditions, List<string> receivedConditions)
        {
            if (sentConditions == null && receivedConditions == null)
                return true;
            
            if (sentConditions == null || receivedConditions == null)
                return false;
            
            if (sentConditions.Count != receivedConditions.Count)
                return false;
            
            // Sort both lists to ensure order doesn't matter
            var sortedSent = sentConditions.OrderBy(c => c).ToList();
            var sortedReceived = receivedConditions.OrderBy(c => c).ToList();
            
            for (int i = 0; i < sortedSent.Count; i++)
            {
                if (!string.Equals(sortedSent[i], sortedReceived[i], StringComparison.OrdinalIgnoreCase))
                    return false;
            }
            
            return true;
        }

        public static void PrintConditionsComparison(List<string> sentConditions, List<string> receivedConditions)
        {
            Console.WriteLine("=== CONDITIONS COMPARISON ===");
            
            Console.WriteLine($"Sent Conditions ({sentConditions?.Count ?? 0}):");
            if (sentConditions != null && sentConditions.Count > 0)
            {
                for (int i = 0; i < sentConditions.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {sentConditions[i]}");
                }
            }
            else
            {
                Console.WriteLine("  No conditions sent");
            }
            
            Console.WriteLine($"Received Conditions ({receivedConditions?.Count ?? 0}):");
            if (receivedConditions != null && receivedConditions.Count > 0)
            {
                for (int i = 0; i < receivedConditions.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {receivedConditions[i]}");
                }
            }
            else
            {
                Console.WriteLine("  No conditions received");
            }
            
            bool match = CompareConditions(sentConditions, receivedConditions);
            Console.WriteLine($"Conditions Match: {(match ? "✓ PASS" : "✗ FAIL")}");
            Console.WriteLine("=============================");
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
        public static void AssertCancellationSuccess(string xmlResponse)
        {
            var result = ParseCancellationResponse(xmlResponse);

            result.Succeeded.Should().BeTrue("Booking cancellation should succeed");
            result.Error.Should().Be("None", "Error should be None for successful cancellation");
        }

        public static void AssertCancellationFailure(string xmlResponse)
        {
            var result = ParseCancellationResponse(xmlResponse);

            result.Succeeded.Should().BeFalse("Booking cancellation should fail");
            result.Error.Should().NotBe("None", "Error should not be None for failed cancellation");
            result.ErrorMessage.Should().NotBeNullOrEmpty("Error message should be present for failed cancellation");
        }
        public static void AssertGetBookingSuccess(string xmlResponse)
        {
            var result = ParseGetBookingResponse(xmlResponse);

        result.Succeeded.Should().BeTrue("Booking retrieval should succeed");
        result.Error.Should().Be("None", "Error should be None for successful retrieval");
        }

        public static void AssertGetBookingFailure(string xmlResponse)
        {
            var result = ParseGetBookingResponse(xmlResponse);

            result.Succeeded.Should().BeFalse("Booking retrieval should fail");
            result.Error.Should().NotBe("None", "Error should not be None for failed retrieval");
            result.ErrorMessage.Should().NotBeNullOrEmpty("Error message should be present for failed retrieval");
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
public class SoapCancellationResult
{
    public bool Succeeded { get; set; }
    public string? Error { get; set; }
    public string? ErrorMessage { get; set; }
}
public class SoapGetBookingResult
{
    public bool Succeeded { get; set; }
    public string? Error { get; set; }
    public string? ErrorMessage { get; set; }
    public List<string>? Conditions { get; set; }
}
}
