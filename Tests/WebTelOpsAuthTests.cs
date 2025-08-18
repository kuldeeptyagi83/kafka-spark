using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using FluentAssertions;
using MTIDriverAppTestAutomation.Utils;
using CnprestApiClient.Models;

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


        private async Task EnsureBearerTokenAsync()
        {
            // Skip if we already have a valid token
            if (!string.IsNullOrEmpty(_bearerToken))
                return;

            TestContext.Out.WriteLine("=== Setting up bearer token ===");

            // First, try to load existing valid token from file
            var existingTokenInfo = await WebTelOpsApiAuthHelper.LoadBearerTokenFromFileAsync(APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH);
            if (existingTokenInfo != null && !string.IsNullOrEmpty(existingTokenInfo.AccessToken))
            {
                _bearerToken = existingTokenInfo.AccessToken;
                // var expiresAt = DateTimeOffset.FromUnixTimeSeconds(existingTokenInfo.Timestamp + existingTokenInfo.ExpiresIn).DateTime;
                // TestContext.Out.WriteLine($"✅ Valid bearer token loaded from file: {_bearerToken.Substring(0, Math.Min(50, _bearerToken.Length))}...");
                // TestContext.Out.WriteLine($"Token expires at: {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");
            }
            else
            {
                // No valid token in file, get new one from Identity API
                // var accessToken = await WebTelOpsApiAuthHelper.ExtractAccessTokenFromStorageStateAsync(APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH);
                var accessToken = await WebTelOpsApiAuthHelper.AuthenticateAndSaveStorageStateAsync(APIConstants.AUTH_STORAGE_STATE_WEBTELOPS_FILE_PATH);
                if (accessToken != null)
                {
                    // Get bearer token from Identity API and save to file
                    var tokenInfo = await WebTelOpsApiAuthHelper.GetBearerTokenFromIdentityAPI(accessToken, APIConstants.BEARER_TOKEN_WEBTELOPS_FILE_PATH);
                    if (tokenInfo != null && !string.IsNullOrEmpty(tokenInfo.AccessToken))
                    {
                        _bearerToken = tokenInfo.AccessToken;
                        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(tokenInfo.Timestamp + tokenInfo.ExpiresIn).DateTime;
                        TestContext.Out.WriteLine($"✅ Bearer token obtained and cached: {_bearerToken.Substring(0, Math.Min(50, _bearerToken.Length))}...");
                        TestContext.Out.WriteLine($"Token expires at: {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");
                    }
                    else
                    {
                        TestContext.Out.WriteLine("⚠️ Failed to obtain bearer token from Identity API.");
                        return;
                    }
                }
                else
                {
                    TestContext.Out.WriteLine("⚠️ Failed to obtain access token from web.");
                    return;
                }
            }
            TestContext.Out.WriteLine("=== Bearer token setup complete ===");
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
        public async Task Test_SaveBooking_API()
        {
            TestContext.Out.WriteLine("=== Testing Save Booking API Call ===");

            // Ensure we have a valid bearer token before proceeding
            await EnsureBearerTokenAsync();

            if (string.IsNullOrEmpty(_bearerToken))
            {
                Assert.Fail("Bearer token is not available. Cannot proceed with Save Booking API test.");
            }

            var bookingApiContext = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = ConfigurationHelper.GetWebTelOpsApiBaseUrl(),
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    ["ocp-apim-subscription-key"] = "36762fa6fc644bc1a0ee73f9c6cb255b",
                    ["Content-Type"] = "application/json;charset=UTF-8",
                    ["authorization"] = $"Bearer {_bearerToken}"
                }
            });


            try
            {
                // Step 3: Prepare the booking request body
                var bookingRequestBody = new
                {
                    systemId = "TST1",
                    actionType = 1,
                    operatorName = "Thursday Next",
                    operatorId = "09e4e4f9-0b37-4352-b365-b1d19751dc44",
                    operatorUserName = "webqueryoperator@hotmail.com",
                    booking = new
                    {
                        id = "TST1_2158592",
                        dispatchBookingId = 2158592,
                        cityId = "TST1_1",
                        pickup = new
                        {
                            dispatchSystemLocationId = 2107857,
                            locationType = 1,
                            address = new
                            {
                                dispatchAddressId = -1,
                                addressType = 2,
                                geoLocation = new
                                {
                                    gpsLat = -37.810232181425484,
                                    gpsLong = 144.96275988119717,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                dispatchGeoLocation = new
                                {
                                    gpsLat = -37.810232181425484,
                                    gpsLong = 144.96275988119717,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                unit = "",
                                streetNumber = "",
                                street = new { id = -1, name = "Cnr LaTrobe and Swanston Streets" },
                                designation = new { id = -1, name = "" },
                                suburb = new { id = 366, name = "Melbourne" },
                                place = new { id = -1, name = "Melbourne Central" },
                                subdivision = "",
                                country = "",
                                postcode = "3000",
                                fullAddress = "Cnr LaTrobe and Swanston Streets Melbourne 3000",
                                areaNumber = 1,
                                thirdPartyPlaceId = "",
                                dispatchSystemPositionId = 0,
                                dispatchSystemSegmentId = -1,
                                geoSourceType = 2,
                                addressRemarks = new object[0],
                                originalGeoLocation = new { gpsLat = -38, gpsLong = 145, gpsDirection = 0, gpsSpeed = 0 },
                                originalAreaNumber = 0,
                                isPickPointOverride = false,
                                pickupTelopNote = "",
                                dropoffTelopNote = ""
                            },
                            driverComments = "",
                            customer = new
                            {
                                name = "",
                                phone = "",
                                email = "",
                                sendPhoneToDriver = false
                            },
                            notifications = new
                            {
                                messageOnApproach = false,
                                emailOnApproach = false,
                                callOnApproach = false,
                                customerCallOut = false,
                                messageOnCreate = false
                            },
                            isNoJobLeg = false,
                            passengerCount = 0,
                            sortId = "11"
                        },
                        dropoff = new
                        {
                            dispatchSystemLocationId = 2107858,
                            locationType = 2,
                            address = new
                            {
                                dispatchAddressId = -1,
                                addressType = 2,
                                geoLocation = new
                                {
                                    gpsLat = -37.78413426925846,
                                    gpsLong = 144.95154215215902,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                dispatchGeoLocation = new
                                {
                                    gpsLat = -37.78413426925846,
                                    gpsLong = 144.95154215215902,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                unit = "",
                                streetNumber = "",
                                street = new { id = 5972, name = "Elliott" },
                                designation = new { id = 5, name = "av" },
                                suburb = new { id = 456, name = "Parkville" },
                                place = new { id = -1, name = "Melbourne Zoo" },
                                subdivision = "",
                                country = "",
                                postcode = "",
                                fullAddress = "Elliott av Parkville",
                                areaNumber = 13,
                                thirdPartyPlaceId = "",
                                dispatchSystemPositionId = 21236,
                                dispatchSystemSegmentId = -1,
                                geoSourceType = 2,
                                addressRemarks = new object[0],
                                originalGeoLocation = new { gpsLat = -38, gpsLong = 145, gpsDirection = 0, gpsSpeed = 0 },
                                originalAreaNumber = 0,
                                isPickPointOverride = false,
                                pickupTelopNote = "",
                                dropoffTelopNote = ""
                            },
                            driverComments = "",
                            customer = new
                            {
                                name = "",
                                phone = "",
                                email = "",
                                sendPhoneToDriver = false
                            },
                            notifications = new
                            {
                                messageOnApproach = false,
                                emailOnApproach = false,
                                callOnApproach = false,
                                customerCallOut = false,
                                messageOnCreate = false
                            },
                            isNoJobLeg = false,
                            passengerCount = 0,
                            sortId = "12"
                        },
                        locations = new object[0],
                        bookingContact = new
                        {
                            name = "",
                            phone = "",
                            email = "",
                            bookingInfo = "",
                            emailOnCreate = false,
                            emailOnAccept = false,
                            emailOnPickup = false,
                            emailOnComplete = false
                        },
                        conditions = new object[0],
                        jobOptions = new object[0],
                        schedule = new
                        {
                            dateUtcIso = "2025-08-14T03:09:21.334Z",
                            timeUtcIso = "2025-08-14T03:09:21.334Z",
                            timeNow = true,
                            willCall = false
                        },
                        payment = new { price = "0.00" },
                        productId = 2050,
                        serviceId = 3027,
                        fleetId = "TST1_1_2008",
                        requestedDriver = new { identifier = -1, name = "" },
                        requestedVehicle = new { identifier = -1, name = "" },
                        operatorDetails = new { identifier = "0", name = "webqueryoperator@hotmail.com" },
                        bookingSource = new { identifier = "18", name = "WebTelop" },
                        discount = new { identifier = "-1", name = "" },
                        promoCode = new { identifier = "-1", name = "" },
                        customerStatus = new { identifier = "-1", name = "" },
                        bookingStatus = -1,
                        fromHistory = false,
                        canCancel = true,
                        jobLimitRemarkText = "",
                        grading = 0,
                        bookingAccount = new
                        {
                            accountId = -1,
                            accountNumber = "",
                            orderNumber = "",
                            accountUserId = -1,
                            costCentreId = -1,
                            costCentreName = "",
                            fixedRunId = -1
                        },
                        bookingTemplate = new
                        {
                            templateId = -1,
                            templateKey = "",
                            templateType = 0,
                            isActive = true,
                            templateLocked = false,
                            stopService = false,
                            telopInformation = "",
                            bookingHistory = new object[0]
                        },
                        supervisorData = new
                        {
                            showCoverMultiplier = 0,
                            ringMultiplier = 0,
                            showCoverSizeMeters = 0,
                            autoCoverRingSizeMeters = 0,
                            ringSizeMeters = 0,
                            ringNumber = 0,
                            isAssigned = false,
                            isPrescribed = false,
                            manualOutloadAvailable = false,
                            coverJobDisplayPriority = 0,
                            lastRingbackTimeUtc = "0001-01-01T00:00:00Z",
                            firstSentToSupervisorTimeUtc = "0001-01-01T00:00:00Z",
                            lastDispatchActionTimeUtc = "0001-01-01T00:00:00Z",
                            lastActionTimeUtc = "0001-01-01T00:00:00Z",
                            lastActionDescription = "",
                            lastActionId = -1,
                            supervisorReason = 0,
                            paybackLevel = 0,
                            lastDispatchRemark = "",
                            ignored = false
                        },
                        extensionNumber = "",
                        pickupDateTimeUtcIso = "0001-01-01T00:00:00Z",
                        completeDateTimeUtcIso = "0001-01-01T00:00:00Z",
                        isSupervisorBooking = false
                    },
                    tenantId = "AUV_TCS"
                };

                // TestContext.Out.WriteLine($"Save Booking Request Body: {System.Text.Json.JsonSerializer.Serialize(bookingRequestBody, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })}");

                // Step 4: Make the POST request to save booking API
                var response = await bookingApiContext.PostAsync("bookingapi/api/booking/AUV_TCS/savebooking", new APIRequestContextOptions
                {
                    Data = System.Text.Json.JsonSerializer.Serialize(bookingRequestBody)
                });

                // Step 5: Log response details
                TestContext.Out.WriteLine($"Save Booking Response Status: {response.Status}");
                TestContext.Out.WriteLine($"Save Booking Response Status Text: {response.StatusText}");
                TestContext.Out.WriteLine($"Save Booking Response URL: {response.Url}");
                // Assert that the response status is 200 (OK)
                if (response.Status != 200)
                {
                    Assert.Fail($"Save Booking API did not return 200 OK. Actual status: {response.Status}");
                }
                // Step 6: Get and parse response
                var responseText = await response.TextAsync();
                TestContext.Out.WriteLine($"Save Booking Response : {responseText}");

                // Step 7: Extract bookingId and message from response
                if (response.Ok && !string.IsNullOrEmpty(responseText))
                {
                    try
                    {
                        var responseJson = System.Text.Json.JsonDocument.Parse(responseText);

                        // Extract message
                        if (responseJson.RootElement.TryGetProperty("message", out var messageElement))
                        {
                            var message = messageElement.GetString();
                            TestContext.Out.WriteLine($"✅ Booking Message: {message}");

                            message.Should().NotBeNullOrEmpty("Message should be returned");
                            message.Should().Contain("created successfully", "Message should indicate successful creation");
                        }

                        // Extract bookingId from payload
                        if (responseJson.RootElement.TryGetProperty("payload", out var payloadElement))
                        {
                            if (payloadElement.TryGetProperty("bookingId", out var bookingIdElement))
                            {
                                var bookingId = bookingIdElement.GetInt64();
                                TestContext.Out.WriteLine($"✅ Booking ID: {bookingId}");

                                bookingId.Should().BeGreaterThan(0, "Booking ID should be a positive number");
                            }

                        }

                        TestContext.Out.WriteLine("✅ Save Booking API call completed successfully");
                    }
                    catch (System.Text.Json.JsonException ex)
                    {
                        TestContext.Out.WriteLine($"❌ Failed to parse save booking response as JSON: {ex.Message}");
                        throw;
                    }
                }
                else
                {
                    TestContext.Out.WriteLine($"❌ Save Booking API call failed");
                    TestContext.Out.WriteLine($"Status: {response.Status}, Body: {responseText}");

                    if (!response.Ok)
                    {
                        TestContext.Out.WriteLine($"⚠️ Save Booking API returned error status: {response.Status}");
                    }
                }
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"❌ Save Booking API call failed: {ex.Message}");
                TestContext.Out.WriteLine($"Exception Type: {ex.GetType().Name}");
                TestContext.Out.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }
            finally
            {
                await bookingApiContext.DisposeAsync();
            }

        }

    }
}
