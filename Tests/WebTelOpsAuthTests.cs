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
        private static long _bookingId;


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
        [Ignore("This test is ignored for now as this is for testing env.")]
        public async Task SaveBooking_in_Testing_Environment()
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


        [Test]
        [Category("BookingAPI")]
        [Order(1)]
        public async Task SaveBooking_in_Staging_Environment()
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
                    ["ocp-apim-subscription-key"] = ConfigurationHelper.GetWebTelOpsSubscriptionKey(),
                    ["Content-Type"] = "application/json;charset=UTF-8",
                    ["authorization"] = $"Bearer {_bearerToken}"
                }
            });


            try
            {
                // Step 3: Prepare the booking request body
                var bookingRequestBody = new
                {
                    accessToken = _bearerToken,
                    systemId = "BCC",
                    tenantId = ConfigurationHelper.GetWebTelOpsTenantId(),
                    actionType = 1,
                    operatorName = "Thursday Next",
                    operatorId = "4bdc5050-807e-4408-889e-667cddbffa1b",
                    operatorUserName = "webqueryoperator@hotmail.com",
                    booking = new
                    {
                        id = "",
                        dispatchBookingId = -1,
                        payment = new { price = "0.00" },
                        fleetId = "BCC_1_1",
                        cityId = "BCC_1",
                        jobOptions = new object[0],
                        locations = new object[0],
                        conditions = new object[0],
                        bookingStatus = -1,
                        productId = 1,
                        serviceId = 2,
                        schedule = new
                        {
                            timeNow = true,
                            willCall = false,
                            timeUtcIso = "2025-08-18T01:46:16.040Z",
                            dateUtcIso = "2025-08-18T01:46:16.040Z"
                        },
                        pickup = new
                        {
                            dispatchSystemLocationId = -1,
                            locationType = 1,
                            customer = new
                            {
                                name = "",
                                phone = "",
                                email = "",
                                sendPhoneToDriver = false
                            },
                            address = new
                            {
                                dispatchAddressId = 0,
                                addressType = 2,
                                geoLocation = new
                                {
                                    gpsLat = -37.6699188,
                                    gpsLong = 144.8403449,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                dispatchGeoLocation = new
                                {
                                    gpsLat = -37.6699188,
                                    gpsLong = 144.8403449,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                unit = "",
                                streetNumber = "",
                                street = new { id = 0, name = "" },
                                designation = new { id = -1, name = "" },
                                suburb = new { id = 462, name = "Melbourne Airport" },
                                place = new { id = -1, name = "Melbourne Airport" },
                                subdivision = "VIC",
                                country = "AU",
                                postcode = "3045",
                                fullAddress = "Melbourne Airport VIC 3045, Australia",
                                areaNumber = 179,
                                thirdPartyPlaceId = "ChIJFzmq66lZ1moRkPAvBXZWBA8",
                                dispatchSystemPositionId = 0,
                                dispatchSystemSegmentId = 0,
                                geoSourceType = 2,
                                addressRemarks = new object[0],
                                originalGeoLocation = new { gpsLat = 0, gpsLong = 0, gpsDirection = 0, gpsSpeed = 0 },
                                originalAreaNumber = 0,
                                isPickPointOverride = false,
                                pickupTelopNote = (string?)null,
                                dropoffTelopNote = (string?)null
                            },
                            driverComments = "",
                            notifications = new
                            {
                                callOnApproach = false,
                                messageOnApproach = false,
                                emailOnApproach = false,
                                customerCallOut = false,
                                messageOnCreate = false
                            },
                            passengerCount = 0,
                            sortId = "41"
                        },
                        dropoff = new
                        {
                            dispatchSystemLocationId = -1,
                            locationType = 2,
                            customer = new
                            {
                                name = "",
                                phone = "",
                                email = "",
                                sendPhoneToDriver = false
                            },
                            address = new
                            {
                                dispatchAddressId = 0,
                                addressType = 2,
                                geoLocation = new
                                {
                                    gpsLat = -37.8102361,
                                    gpsLong = 144.9627652,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                dispatchGeoLocation = new
                                {
                                    gpsLat = -37.8102361,
                                    gpsLong = 144.9627652,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                unit = "",
                                streetNumber = "",
                                street = new { id = -1, name = "Cnr LaTrobe and Swanston Streets" },
                                designation = new { id = -1, name = "" },
                                suburb = new { id = 461, name = "Melbourne" },
                                place = new { id = -1, name = "Melbourne Central" },
                                subdivision = "VIC",
                                country = "AU",
                                postcode = "3000",
                                fullAddress = "Cnr LaTrobe and Swanston Streets, Melbourne VIC 3000, Australia",
                                areaNumber = 6,
                                thirdPartyPlaceId = "ChIJybEw5cpC1moRFtDOajNMRFk",
                                dispatchSystemPositionId = 0,
                                dispatchSystemSegmentId = 0,
                                geoSourceType = 2,
                                addressRemarks = new object[0],
                                originalGeoLocation = new { gpsLat = 0, gpsLong = 0, gpsDirection = 0, gpsSpeed = 0 },
                                originalAreaNumber = 0,
                                isPickPointOverride = false,
                                pickupTelopNote = (string?)null,
                                dropoffTelopNote = (string?)null
                            },
                            driverComments = "",
                            notifications = new
                            {
                                messageOnApproach = false,
                                messageOnCreate = false,
                                customerCallOut = false,
                                callOnApproach = false,
                                emailOnApproach = false
                            },
                            passengerCount = 0,
                            sortId = "42"
                        },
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
                        bookingTemplate = new
                        {
                            templateId = -1,
                            templateKey = "",
                            templateType = 0,
                            templateLocked = false,
                            stopService = false,
                            telopInformation = "",
                            bookingHistory = new object[0]
                        },
                        requestedDriver = new { identifier = -1, name = "" },
                        requestedVehicle = new { identifier = -1, name = "" }
                    }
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
                                _bookingId = bookingIdElement.GetInt64();
                                TestContext.Out.WriteLine($"✅ Booking ID:  {_bookingId}");

                                _bookingId.Should().BeGreaterThan(0, "Booking ID should be a positive number");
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

        [Test]
        [Category("BookingAPI")]
        [Order(2)]
        public async Task SaveBooking_and_assign_to_driver_in_Staging_Environment()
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
                    ["ocp-apim-subscription-key"] = ConfigurationHelper.GetWebTelOpsSubscriptionKey(),
                    ["Content-Type"] = "application/json;charset=UTF-8",
                    ["authorization"] = $"Bearer {_bearerToken}"
                }
            });


            try
            {
                // Step 3: Prepare the booking request body
                var bookingRequestBody = new
                {
                    accessToken = _bearerToken,
                    systemId = "BCC",
                    tenantId = "13CABS",
                    actionType = 2,
                    operatorName = "Thursday Next",
                    operatorId = "4bdc5050-807e-4408-889e-667cddbffa1b",
                    operatorUserName = "webqueryoperator@hotmail.com",
                    booking = new
                    {
                        id = $"BCC_{_bookingId}",
                        dispatchBookingId = _bookingId,
                        cityId = "BCC_1",
                        pickup = new
                        {
                            dispatchSystemLocationId = 0,
                            locationType = 1,
                            address = new
                            {
                                dispatchAddressId = -1,
                                addressType = 1,
                                geoLocation = new
                                {
                                    gpsLat = -37.66991540676746,
                                    gpsLong = 144.84034726981952,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                dispatchGeoLocation = new
                                {
                                    gpsLat = -37.66991540676746,
                                    gpsLong = 144.84034726981952,
                                    gpsDirection = 0,
                                    gpsSpeed = 0
                                },
                                unit = "",
                                streetNumber = "",
                                street = new { id = -1, name = "" },
                                designation = new { id = -1, name = "" },
                                suburb = new { id = 462, name = "Melbourne Airport" },
                                place = new { id = -1, name = "Melbourne Airport" },
                                subdivision = "",
                                country = (string?)null,
                                postcode = "3045",
                                fullAddress = "Melbourne Airport 3045",
                                areaNumber = 179,
                                thirdPartyPlaceId = (string?)null,
                                dispatchSystemPositionId = 404,
                                dispatchSystemSegmentId = -1,
                                geoSourceType = 2,
                                addressRemarks = (object?)null,
                                originalGeoLocation = new { gpsLat = 0, gpsLong = 0, gpsDirection = 0, gpsSpeed = 0 },
                                originalAreaNumber = 0,
                                isPickPointOverride = false,
                                pickupTelopNote = (string?)null,
                                dropoffTelopNote = (string?)null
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
                            sortId = "19"
                        },
                        dropoff = new
                        {
                            dispatchSystemLocationId = 0,
                            locationType = 2,
                            address = new
                            {
                                dispatchAddressId = -1,
                                addressType = 1,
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
                                suburb = new { id = 461, name = "Melbourne" },
                                place = new { id = -1, name = "Melbourne Central" },
                                subdivision = "",
                                country = (string?)null,
                                postcode = "3000",
                                fullAddress = "Cnr LaTrobe and Swanston Streets Melbourne 3000",
                                areaNumber = 6,
                                thirdPartyPlaceId = (string?)null,
                                dispatchSystemPositionId = 403,
                                dispatchSystemSegmentId = -1,
                                geoSourceType = 2,
                                addressRemarks = (object?)null,
                                originalGeoLocation = new { gpsLat = 0, gpsLong = 0, gpsDirection = 0, gpsSpeed = 0 },
                                originalAreaNumber = 0,
                                isPickPointOverride = false,
                                pickupTelopNote = (string?)null,
                                dropoffTelopNote = (string?)null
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
                            sortId = "20"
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
                            dateUtcIso = "2025-08-18T06:34:46Z",
                            timeUtcIso = "2025-08-18T06:34:46Z",
                            timeNow = true,
                            willCall = false
                        },
                        payment = new
                        {
                            price = "0.00",
                            chargesTotal = "0.00",
                            tip = "0.00"
                        },
                        productId = 1,
                        serviceId = 2,
                        fleetId = "BCC_1_1",
                        requestedDriver = new { identifier = 49260, name = "707" },
                        requestedVehicle = new { identifier = -1, name = "" },
                        assignedDriver = new { identifier = -1, name = "" },
                        assignedVehicle = new { identifier = -1, name = "" },
                        operatorDetails = new { identifier = "0", name = "webqueryoperator@hotmail.com" },
                        bookingSource = new { identifier = "1", name = "TelOp" },
                        discount = new { identifier = "-1", name = "" },
                        promoCode = new { identifier = "-1", name = "" },
                        customerStatus = new { identifier = "1", name = "Standard" },
                        bookingStatus = 2,
                        ringbackCount = 0,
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
                            coverJobDisplayPriority = 1,
                            lastRingbackTimeUtc = "0001-01-01T00:00:00Z",
                            firstSentToSupervisorTimeUtc = "0001-01-01T00:00:00Z",
                            lastDispatchActionTimeUtc = "2025-08-18T06:34:53Z",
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
                        isSupervisorBooking = true
                    }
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
                            message.Should().Contain("modified successfully", "Message should indicate successful modification");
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
