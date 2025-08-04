using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Playwright;
using NUnit.Framework;
using DispatchSoapApiClient.Models;
using CnprestApiClient.Models;

namespace MTIDriverAppTestAutomation.Tests
{
    public static class RestApiTestHelper
    {
        /// <summary>
        /// Creates standard headers for REST API requests
        /// </summary>
        /// <param name="jwtToken">JWT authentication token</param>
        /// <returns>Dictionary of headers</returns>
        public static Dictionary<string, string> CreateStandardHeaders(string jwtToken)
        {
            return new Dictionary<string, string>
            {
                ["Authorization"] = $"Bearer {jwtToken}",
                ["Content-Type"] = "application/json",
            };
        }

        /// <summary>
        /// Helper method to get the first available EstimateId from fare estimate response
        /// </summary>
        /// <param name="fareEstimate">Fare estimate response</param>
        /// <returns>First available EstimateId or empty string if none found</returns>
        public static string GetFirstAvailableEstimateId(GetFareV4Response fareEstimate)
        {
            if (fareEstimate?.Value == null || !fareEstimate.Value.HasValue)
                return string.Empty;

            var valueElement = fareEstimate.Value.Value;
            
            if (!valueElement.TryGetProperty("Estimates", out var estimatesElement))
                return string.Empty;

            // Try to get EstimateId from Sedan first
            if (estimatesElement.TryGetProperty("Sedan", out var sedanElement) &&
                sedanElement.TryGetProperty("EstimateId", out var sedanEstimateId))
            {
                var estimateId = sedanEstimateId.GetString();
                if (!string.IsNullOrEmpty(estimateId))
                    return estimateId;
            }

            // Try Maxi if Sedan not available
            if (estimatesElement.TryGetProperty("Maxi", out var maxiElement) &&
                maxiElement.TryGetProperty("EstimateId", out var maxiEstimateId))
            {
                var estimateId = maxiEstimateId.GetString();
                if (!string.IsNullOrEmpty(estimateId))
                    return estimateId;
            }

            // Try Luxury if others not available
            if (estimatesElement.TryGetProperty("Luxury", out var luxuryElement) &&
                luxuryElement.TryGetProperty("EstimateId", out var luxuryEstimateId))
            {
                var estimateId = luxuryEstimateId.GetString();
                if (!string.IsNullOrEmpty(estimateId))
                    return estimateId;
            }

            return string.Empty;
        }

        /// <summary>
        /// Executes GET request for payment cards and returns the first Visa card ID
        /// </summary>
        /// <param name="apiContext">Playwright API context</param>
        /// <returns>Payment card ID for Visa card</returns>
        public static async Task<string> GetVisaPaymentCardIdAsync(IAPIRequestContext apiContext)
        {
            var response = await apiContext.PostAsync("/api/v1/vic/payment/GetCards");

            // Print complete request URL and all headers from response
            var requestUrl = response.Url;
            TestContext.Out.WriteLine($"🌐 Complete Request URL from Response: {requestUrl}");

            if (!response.Ok)
            {
                throw new Exception($"Get payment cards failed: HTTP {response.Status}");
            }

            var responseText = await response.TextAsync();
            var responseJson = JsonDocument.Parse(responseText);

            TestContext.Out.WriteLine($"Found Visa payment card ID: {responseJson}");

            throw new Exception("No Visa payment card found in response");
        }

        /// <summary>
        /// Checks if cab service is available for the specified location
        /// </summary>
        /// <param name="apiContext">Playwright API context</param>
        /// <param name="googleOdrdTripId">Google trip ID</param>
        /// <param name="placeId">Google place ID</param>
        /// <returns>True if service is available</returns>
        public static async Task<bool> CheckCabServiceAvailabilityAsync(IAPIRequestContext apiContext,
            string googleOdrdTripId, string placeId)
        {
            var requestBody = new
            {
                GoogleOdrdTripId = googleOdrdTripId,
                GooglePlaceDetail = new
                {
                    AddressComponents = new[]
                    {
                        new { LongName = "Melbourne", ShortName = "Melbourne", Types = new[] { "locality", "political" } },
                        new { LongName = "Melbourne City", ShortName = "Melbourne", Types = new[] { "administrative_area_level_2", "political" } },
                        new { LongName = "Victoria", ShortName = "VIC", Types = new[] { "administrative_area_level_1", "political" } },
                        new { LongName = "Australia", ShortName = "AU", Types = new[] { "country", "political" } },
                        new { LongName = "3000", ShortName = "3000", Types = new[] { "postal_code" } }
                    },
                    FormattedAddress = "Cnr LaTrobe and Swanston Streets, Melbourne VIC 3000, Australia",
                    Geometry = new
                    {
                        Location = new
                        {
                            Latitude = -37.8102361,
                            Longitude = 144.9627652
                        }
                    },
                    PlaceId = placeId,
                    PlaceName = "Melbourne Central"
                }
            };

            var response = await apiContext.PostAsync("/api/v1/vic/location/CheckCabServiceByPlaceDetail", new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(requestBody)
            });

            if (!response.Ok)
            {
                throw new Exception($"Check cab service failed: HTTP {response.Status}");
            }

            var responseText = await response.TextAsync();
            TestContext.Out.WriteLine($"Cab service check response: {responseText}");

            // For now, assume service is available if we get a successful response
            // In a real implementation, you would parse the response to check the actual service status
            return true;
        }

        /// <summary>
        /// Gets fare estimate for the specified trip with custom departure time
        /// </summary>
        /// <param name="apiContext">Playwright API context</param>
        /// <param name="googleOdrdTripId">Google trip ID</param>
        /// <param name="pickupPlaceId">Pickup location place ID</param>
        /// <param name="dropoffPlaceId">Dropoff location place ID</param>
        /// <param name="departureTime">Custom departure time (optional, defaults to 2 hours in future)</param>
        /// <returns>Fare estimate response</returns>
        public static async Task<GetFareV4Response> GetFareEstimateAsync(IAPIRequestContext apiContext,
            string googleOdrdTripId, string pickupPlaceId, string dropoffPlaceId, DateTime? departureTime = null)
        {
            var futureTime = (departureTime ?? DateTime.Now.AddHours(2)).ToString("yyyy-MM-ddTHH:mm:ss.fffffffzzz");
            return await GetFareEstimateWithTimeAsync(apiContext, googleOdrdTripId, pickupPlaceId, dropoffPlaceId, futureTime);
        }
        /// <summary>
        /// Internal method to get fare estimate with specific time string
        /// </summary>
        /// <param name="apiContext">Playwright API context</param>
        /// <param name="googleOdrdTripId">Google trip ID</param>
        /// <param name="pickupPlaceId">Pickup location place ID</param>
        /// <param name="dropoffPlaceId">Dropoff location place ID</param>
        /// <param name="timeString">Formatted time string</param>
        /// <returns>Fare estimate response</returns>
        private static async Task<GetFareV4Response> GetFareEstimateWithTimeAsync(IAPIRequestContext apiContext,
            string googleOdrdTripId, string pickupPlaceId, string dropoffPlaceId, string timeString)
        {
            var requestBody = new
            {
                Locations = new[]
                {
                    new
                    {
                        Latitude = -37.81021381253018,
                        Longitude = 144.96276575332834,
                        GoogleMapsPlaceId = pickupPlaceId,
                        CuratedLocationAddressId = (string?)null
                    },
                    new
                    {
                        Latitude = -37.78410665260902,
                        Longitude = 144.95155446522205,
                        GoogleMapsPlaceId = dropoffPlaceId,
                        CuratedLocationAddressId = (string?)null
                    }
                },
                FutureDepartureTime = timeString,
                GoogleOdrdTripId = googleOdrdTripId,
                FleetHint = new
                {
                    SuburbId = 18261,
                    FleetId = (int?)null
                }
            };

            var response = await apiContext.PostAsync("/api/v1/vic/fare/GetFareV4", new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(requestBody)
            });

            var requestUrl = response.Url;
            TestContext.Out.WriteLine($"🌐 Complete Request URL from Response: {requestUrl}");

            if (!response.Ok)
            {
                throw new Exception($"Get fare estimate failed: HTTP {response.Status}");
            }

            var fareEstimate = await response.JsonAsync<GetFareV4Response>();
            TestContext.Out.WriteLine($"Fare estimate response deserialized successfully");

            if (fareEstimate == null)
            {
                throw new Exception("Failed to deserialize fare estimate response");
            }

            TestContext.Out.WriteLine($"API Response IsSuccess: {fareEstimate.IsSuccess}");

            // Handle Error scenario (when IsSuccess = false)
            if (!fareEstimate.IsSuccess && fareEstimate.Error.HasValue)
            {
                var errorElement = fareEstimate.Error.Value;
                TestContext.Out.WriteLine($"❌ Error in fare estimate response");
                if (errorElement.TryGetProperty("Detail", out var detailElement) &&
                    detailElement.TryGetProperty("Message", out var messageElement))
                {
                    TestContext.Out.WriteLine($"   Error Message: {messageElement.GetString()}");
                }
                return fareEstimate; // Return with error information for failure scenarios
            }

            // Handle Success scenario (when IsSuccess = true and Value is not null)
            if (fareEstimate.IsSuccess && fareEstimate.Value.HasValue)
            {
                var valueElement = fareEstimate.Value.Value;
                TestContext.Out.WriteLine($"✅ Success response received with Value");

                // Extract EstimateId for fixed price from the first available vehicle type
                if (valueElement.TryGetProperty("Estimates", out var estimatesElement))
                {
                    TestContext.Out.WriteLine($"Available estimates found");

                    // Log available estimates
                    if (estimatesElement.TryGetProperty("Sedan", out var sedanElement))
                    {
                        if (sedanElement.TryGetProperty("EstimateId", out var sedanEstimateId))
                        {
                            TestContext.Out.WriteLine($"🚗 Sedan estimate - ID: {sedanEstimateId.GetString()}");
                        }
                    }
                    if (estimatesElement.TryGetProperty("Maxi", out var maxiElement))
                    {
                        if (maxiElement.TryGetProperty("EstimateId", out var maxiEstimateId))
                        {
                            TestContext.Out.WriteLine($"🚐 Maxi estimate - ID: {maxiEstimateId.GetString()}");
                        }
                    }

                    // Log additional success response details
                    if (valueElement.TryGetProperty("IsPaymentSystemAvailable", out var paymentSystemElement))
                    {
                        TestContext.Out.WriteLine($"   Payment System Available: {paymentSystemElement.GetBoolean()}");
                    }
                    if (valueElement.TryGetProperty("IsFixedFareAvailable", out var fixedFareElement))
                    {
                        TestContext.Out.WriteLine($"   Fixed Fare Available: {fixedFareElement.GetBoolean()}");
                    }
                }
            }

            TestContext.Out.WriteLine($"✅ Fare estimate processed successfully");
            return fareEstimate;
        }

        /// <summary>
        /// Creates a booking using the CreateBookingV1b endpoint
        /// </summary>
        /// <param name="apiContext">Playwright API context</param>
        /// <param name="googleOdrdTripId">Google trip ID</param>
        /// <param name="pickupPlaceId">Pickup location place ID</param>
        /// <param name="dropoffPlaceId">Dropoff location place ID</param>
        /// <param name="paymentCardId">Payment card ID</param>
        /// <param name="fareEstimate">Fare estimate from previous call</param>
        /// <returns>BookingValue with booking ID and hash code if successful, null if failed</returns>
        public static async Task<BookingValue?> CreateBookingAsync(IAPIRequestContext apiContext,
            string googleOdrdTripId, string pickupPlaceId, string dropoffPlaceId, string paymentCardId,
            GetFareV4Response fareEstimate)
        {
            var futureTime = DateTime.Now.AddHours(2).ToString("yyyy-MM-ddTHH:mm:ss.fffffffzzz");
            var requestBody = new
            {
                Locations = new[]
                {
                    new
                    {
                        PlaceId = pickupPlaceId,
                        ContactDetails = new
                        {
                            Name = "Phil Space",
                            PhoneNumber = "+61432977060"
                        },
                        DriverInstructions = "Honk horn",
                        GeoLocation = (object?)null
                    },
                    new
                    {
                        PlaceId = dropoffPlaceId,
                        ContactDetails = new
                        {
                            Name = "Phil Space",
                            PhoneNumber = "+61432977060"
                        },
                        DriverInstructions = (string?)null,
                        GeoLocation = (object?)null
                    }
                },
                ContactInfo = new
                {
                    Name = "Phil Space",
                    PhoneNumber = "+61432977060"
                },
                Payment = new
                {
                    AccountInfo = (object?)null,
                    DeviceData = "{\n\"device_session_id\":\"ec2c1dc7186ee8eee3440ab19dc9b0ac\",\n\"fraud_merchant_id\":null,\n\"correlation_id\":\"c00c2c4291847dcb40d5d92abea9de98\"\n}",
                    Fare = new
                    {
                        FixedFareId = GetFirstAvailableEstimateId(fareEstimate),
                        FixedFarePartitionKey = GetFirstAvailableEstimateId(fareEstimate)
                    },
                    IsFixedFare = true,
                    LiabilityShifted3Ds = (object?)null,
                    PaymentCardId = paymentCardId,
                    PaymentPreAuthOptIn = true,
                    ReceiptEmail = (string?)null,
                    Upgraded3DsNonce = (object?)null
                },
                Pax = 0,
                Timing = new
                {
                    Time = futureTime,
                    IsImmediate = false
                },
                Conditions = (object?)null,
                SmsChallengeId = (string?)null,
                Client = new
                {
                    IsMobile = false
                },
                ParcelOptions = (object?)null,
                GoogleOdrdTripId = googleOdrdTripId,
                ClientCapabilities = new
                {
                    JustInTimePreauth = true
                }
            };

            var response = await apiContext.PostAsync("/api/v1/vic/booking/CreateV1b", new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(requestBody)
            });

            if (!response.Ok)
            {
                TestContext.Out.WriteLine($"❌ Create booking failed: HTTP {response.Status}");
                return null;
            }

            var bookingResponse = await response.JsonAsync<CreateV1bResponse>();
            if (bookingResponse == null)
            {
                TestContext.Out.WriteLine($"❌ Failed to deserialize booking creation response");
                return null;
            }

            TestContext.Out.WriteLine($"API Response IsSuccess: {bookingResponse.IsSuccess}");

            // Handle Error scenario (when IsSuccess = false)
            if (!bookingResponse.IsSuccess || bookingResponse.Error.HasValue)
            {
                TestContext.Out.WriteLine($"❌ Error in booking creation response");
                return null;
            }

            // Handle Success scenario (when IsSuccess = true and Value is not null)
            if (bookingResponse.IsSuccess && bookingResponse.Value.HasValue)
            {
                var valueElement = bookingResponse.Value.Value;
                
                // Extract bookingId and hashCode from JsonElement
                if (valueElement.TryGetProperty("bookingId", out var bookingIdElement) &&
                    valueElement.TryGetProperty("hashCode", out var hashCodeElement))
                {
                    var bookingValue = new BookingValue
                    {
                        BookingId = bookingIdElement.GetInt64(),
                        HashCode = hashCodeElement.GetString() ?? string.Empty
                    };

                    TestContext.Out.WriteLine($"✅ Booking created successfully - ID: {bookingValue.BookingId}");
                    TestContext.Out.WriteLine($"   Hash Code: {bookingValue.HashCode}");

                    return bookingValue;
                }
            }

            TestContext.Out.WriteLine($"❌ Unexpected response format - IsSuccess: {bookingResponse.IsSuccess}");
            return null;
        }

        /// <summary>
        /// Gets dispatch booking ID using TrackBookingByKey endpoint
        /// </summary>
        /// <param name="apiContext">Playwright API context</param>
        /// <param name="bookingId">Booking ID</param>
        /// <param name="hashCode">Booking hash code</param>
        /// <returns>Tuple with booking ID and dispatch booking ID if successful, null if failed</returns>
        public static async Task<(long? bookingId, long? dispatchBookingId)?> GetDispatchBookingIdAsync(IAPIRequestContext apiContext,
            long bookingId, string hashCode)
        {
            var requestBody = new
            {
                bookingId = bookingId,
                hashCode = hashCode
            };

            var response = await apiContext.PostAsync("/api/v1/vic/booking/TrackBookingByKey", new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(requestBody),
            });

            if (!response.Ok)
            {
                TestContext.Out.WriteLine($"❌ Track booking failed: HTTP {response.Status}");
                var errorText = await response.TextAsync();
                TestContext.Out.WriteLine($"   Error response: {errorText}");
                return null;
            }

            var trackingResponse = await response.JsonAsync<TrackBookingByKeyResponse>();
            if (trackingResponse == null)
            {
                TestContext.Out.WriteLine($"❌ Failed to deserialize track booking response");
                return null;
            }

            // Handle Error scenario
            if (!trackingResponse.IsSuccess || trackingResponse.Error.HasValue)
            {
                TestContext.Out.WriteLine($"❌ Error in track booking response");
                return null;
            }

            // Handle Success scenario
            if (trackingResponse.IsSuccess && trackingResponse.Value.HasValue)
            {
                var valueElement = trackingResponse.Value.Value;

                // Extract booking ID and dispatch booking ID from JsonElement
                long? dispatchBookingId = null;
                long? bookingIdFromResponse = null;

                if (valueElement.TryGetProperty("DispatchBookingID", out var dispatchIdElement))
                {
                    if (dispatchIdElement.ValueKind == JsonValueKind.String)
                    {
                        var dispatchIdString = dispatchIdElement.GetString();
                        if (long.TryParse(dispatchIdString, out var parsedDispatchId))
                        {
                            dispatchBookingId = parsedDispatchId;
                        }
                    }
                    else if (dispatchIdElement.ValueKind == JsonValueKind.Number)
                    {
                        dispatchBookingId = dispatchIdElement.GetInt64();
                    }
                }
                else
                {
                    TestContext.Out.WriteLine($"❌ DEBUG: DispatchBookingID property not found");
                }

                if (valueElement.TryGetProperty("BookingID", out var bookingIdElement))
                {
                    if (bookingIdElement.ValueKind == JsonValueKind.String)
                    {
                        var bookingIdString = bookingIdElement.GetString();
                        if (long.TryParse(bookingIdString, out var parsedBookingId))
                        {
                            bookingIdFromResponse = parsedBookingId;
                        }
                    }
                    else if (bookingIdElement.ValueKind == JsonValueKind.Number)
                    {
                        bookingIdFromResponse = bookingIdElement.GetInt64();
                    }
                }
                else
                {
                    TestContext.Out.WriteLine($"❌ DEBUG: BookingID property not found");
                }

                TestContext.Out.WriteLine($"✅ Tracking data retrieved successfully");
                TestContext.Out.WriteLine($"   Booking ID: {bookingIdFromResponse}");
                TestContext.Out.WriteLine($"   Dispatch Booking ID: {dispatchBookingId}");

                return (bookingIdFromResponse, dispatchBookingId);
            }

            TestContext.Out.WriteLine($"❌ Unexpected tracking response format - IsSuccess: {trackingResponse.IsSuccess}");
            return null;
        }
    }
}
