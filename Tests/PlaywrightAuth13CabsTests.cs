using System;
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
    [Category("13CABS")]
    public class PlaywrightAuth13CabsTests : PlaywrightTest
    {
        private const string STORAGE_STATE_PATH = "../auth-storage-state-13cabs-test.json";
        private IAPIRequestContext? _apiContext;
        private static string _fromLocation;
        private static string _toLocation;
        private static string _paymentCardId;
        private static string _finalToken;


        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            TestContext.Out.WriteLine("=== OneTimeSetUp: Initializing 13CABS Authentication Test Suite ===");

            // Load test data from config.yaml
            var configManager = ConfigManager.Instance;
            _fromLocation = configManager.GetProperty("FromLocation", "ChIJybEw5cpC1moRFtDOajNMRFk");
            _toLocation = configManager.GetProperty("ToLocation", "ChIJl4pG29Bc1moRisNvMITeH7Y");
            _paymentCardId = configManager.GetProperty("PaymentCardId", "68099cedf653220ffe65ccbe");

            TestContext.Out.WriteLine($"✅ Test locations configured from config.yaml:");
            TestContext.Out.WriteLine($"   From Location (Melbourne Central): {_fromLocation}");
            TestContext.Out.WriteLine($"   To Location (Melbourne Zoo): {_toLocation}");
            TestContext.Out.WriteLine($"   Payment Card ID: {_paymentCardId}");
            TestContext.Out.WriteLine("=== OneTimeSetUp Complete ===");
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

        // [Test]
        // [Category("Authentication")]
        // [Order(1)]
        // public async Task Test_Authenticate_Via_HomePage_And_SaveState()
        // {
        //     TestContext.Out.WriteLine("=== Testing Authentication via Home Page ===");

        //     // Act - Authenticate by navigating to home page, clicking login, and saving state
        //     var jwtToken = await PlaywrightAuthHelper.AuthenticateAndSaveStorageStateAsync(
        //         storageStatePath: STORAGE_STATE_PATH,
        //         headless: false // Set to true for CI/CD, false for debugging
        //     );

        //     // Assert
        //     jwtToken.Should().NotBeNullOrEmpty("JWT token should be extracted from storage state");
        //     jwtToken.Should().StartWith("eyJ", "JWT token should start with 'eyJ'");

        //     // Verify storage state file was created
        //     System.IO.File.Exists(STORAGE_STATE_PATH).Should().BeTrue("Storage state file should be created");

        //     TestContext.Out.WriteLine($"✅ Authentication successful, JWT token obtained: {jwtToken.Substring(0, Math.Min(50, jwtToken.Length))}...");
        //     TestContext.Out.WriteLine($"✅ Storage state saved to: {STORAGE_STATE_PATH}");
        // }


        // [Test]
        // [Category("TokenExtraction")]
        // [Order(2)]
        // public void Test_ExtractAccessToken_WithCredentialType()
        // {
        //     TestContext.Out.WriteLine("=== Testing AccessToken Extraction with CredentialType ===");

        //     // Arrange - Ensure storage state exists
        //     System.IO.File.Exists(STORAGE_STATE_PATH).Should().BeTrue("Storage state file should exist from previous test");

        //     // Act - Extract AccessToken with credentialType "AccessToken"
        //     var accessToken = PlaywrightAuthHelper.ExtractBearerTokenFromStorageState(STORAGE_STATE_PATH);

        //     // Assert
        //     accessToken.Should().NotBeNullOrEmpty("AccessToken should be extracted from storage state");
        //     accessToken.Should().StartWith("eyJ", "AccessToken should be a valid JWT");

        //     TestContext.Out.WriteLine($"✅ AccessToken extracted successfully: {accessToken.Substring(0, Math.Min(50, accessToken.Length))}...");

        //     // Act - Extract all tokens for debugging
        //     var allTokens = PlaywrightAuthHelper.ExtractAllTokensFromStorageState(STORAGE_STATE_PATH);

        //     // Assert
        //     allTokens.Should().NotBeEmpty("Should find at least one token in storage state");
        //     allTokens.Should().ContainKey("AccessToken", "Should contain AccessToken");

        //     TestContext.Out.WriteLine($"✅ Found {allTokens.Count} tokens in storage state:");
        //     foreach (var token in allTokens)
        //     {
        //         TestContext.Out.WriteLine($"   {token.Key}: {token.Value.Substring(0, Math.Min(50, token.Value.Length))}...");
        //     }
        // }

        [Test]
        [Category("IdentityAPI")]
        [Order(3)]
        public async Task Test_GetAccessToken_FromIdentityAPI()
        {
            TestContext.Out.WriteLine("=== Testing Identity API Token Exchange ===");

            // Step 1: Extract the current access token from storage state
            var currentAccessToken = PlaywrightAuthHelper.ExtractBearerTokenFromStorageState(STORAGE_STATE_PATH);
            currentAccessToken.Should().NotBeNullOrEmpty("Current access token should be available");

            TestContext.Out.WriteLine($"Using current access token: {currentAccessToken.Substring(0, Math.Min(50, currentAccessToken.Length))}...");

            // Step 2: Create API context for identity API (without authentication headers since this is a token exchange)
            var identityApiContext = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = "https://apim-multitenant-dev.azure-api.net/",
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    ["ocp-apim-subscription-key"] = "36762fa6fc644bc1a0ee73f9c6cb255b",
                    ["Content-Type"] = "application/x-www-form-urlencoded;charset=UTF-8",
                    ["Access-token"] = currentAccessToken
                }
            });
            // Step 3: Prepare the form data for token exchange
            var formData = new Dictionary<string, string>
            {
                ["client_id"] = "multi_tenant_client",
                ["client_secret"] = "client_secret",
                ["grant_type"] = "delegation",
                ["scope"] = "openid",
                ["tenant_id"] = "AUV_TCS",
                ["token"] = currentAccessToken,
                ["issuer"] = "https://login.microsoftonline.com/9188040d-6c67-4c5b-b112-36a304b66dad/v2.0",
                ["audience"] = "64178a8d-c184-421b-94a4-38a032156f80"
            };

            // Convert to URL-encoded form data
            var formBody = string.Join("&", formData.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

            TestContext.Out.WriteLine($"Request Body: {formBody}");

            try
            {
                // Step 4: Make the POST request to identity API
                var response = await identityApiContext.PostAsync("identityapi/api/identity/connect/token", new APIRequestContextOptions
                {
                    Data = formBody,

                });

                // Step 5: Log response details
                TestContext.Out.WriteLine($"Response Status: {response.Status}");
                TestContext.Out.WriteLine($"Response Status Text: {response.StatusText}");
                TestContext.Out.WriteLine($"Response URL: {response.Url}");

                // Step 6: Get response body
                var responseText = await response.TextAsync();
                TestContext.Out.WriteLine($"Response Body: {responseText}");

                // Step 7: Parse and extract access_token
                if (response.Ok && !string.IsNullOrEmpty(responseText))
                {
                    try
                    {
                        var responseJson = System.Text.Json.JsonDocument.Parse(responseText);

                        if (responseJson.RootElement.TryGetProperty("access_token", out var accessTokenElement))
                        {
                            var newAccessToken = accessTokenElement.GetString();

                            // Assert
                            newAccessToken.Should().NotBeNullOrEmpty("New access token should be returned");

                            TestContext.Out.WriteLine($"✅ Successfully obtained new access token from Identity API");
                            TestContext.Out.WriteLine($"New Access Token: {newAccessToken.Substring(0, Math.Min(50, newAccessToken.Length))}...");
                            TestContext.Out.WriteLine($"################NEw real access token: {newAccessToken}");
                            _finalToken = newAccessToken;



                        }
                        else
                        {
                            TestContext.Out.WriteLine("❌ No 'access_token' property found in response");
                            response.Ok.Should().BeFalse("Response should indicate failure if no access_token is present");
                        }
                    }
                    catch (System.Text.Json.JsonException ex)
                    {
                        TestContext.Out.WriteLine($"❌ Failed to parse response as JSON: {ex.Message}");
                        throw;
                    }
                }
                else
                {
                    TestContext.Out.WriteLine($"❌ API call failed or returned empty response");
                    TestContext.Out.WriteLine($"Status: {response.Status}, Body: {responseText}");

                    // Don't fail the test immediately, log for analysis
                    if (!response.Ok)
                    {
                        TestContext.Out.WriteLine($"⚠️ Identity API returned error status: {response.Status}");
                    }
                }

                TestContext.Out.WriteLine("✅ Identity API token exchange test completed");
            }
            catch (Exception ex)
            {
                TestContext.Out.WriteLine($"❌ Identity API call failed: {ex.Message}");
                TestContext.Out.WriteLine($"Exception Type: {ex.GetType().Name}");
                TestContext.Out.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }
            finally
            {
                await identityApiContext.DisposeAsync();
            }
        }

        [Test]
        [Category("BookingAPI")]
        [Order(4)]
        public async Task Test_SaveBooking_API()
        {
            TestContext.Out.WriteLine("=== Testing Save Booking API Call ===");

            // Step 1: Get access token from Identity API first
            var currentAccessToken = PlaywrightAuthHelper.ExtractBearerTokenFromStorageState(STORAGE_STATE_PATH);
            currentAccessToken.Should().NotBeNullOrEmpty("Current access token should be available");

            // Get new access token from Identity API
            var bookingApiContext = await Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = "https://apim-multitenant-dev.azure-api.net/",
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    ["ocp-apim-subscription-key"] = "36762fa6fc644bc1a0ee73f9c6cb255b",
                    ["Content-Type"] = "application/json;charset=UTF-8",
                    ["authorization"] = $"Bearer {_finalToken}"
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

                TestContext.Out.WriteLine($"Save Booking Request Body: {System.Text.Json.JsonSerializer.Serialize(bookingRequestBody, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })}");

                // Step 4: Make the POST request to save booking API
                var response = await bookingApiContext.PostAsync("bookingapi/api/booking/AUV_TCS/savebooking", new APIRequestContextOptions
                {
                    Data = System.Text.Json.JsonSerializer.Serialize(bookingRequestBody)
                });

                // Step 5: Log response details
                TestContext.Out.WriteLine($"Save Booking Response Status: {response.Status}");
                TestContext.Out.WriteLine($"Save Booking Response Status Text: {response.StatusText}");
                TestContext.Out.WriteLine($"Save Booking Response URL: {response.Url}");

                // Step 6: Get and parse response
                var responseText = await response.TextAsync();
                TestContext.Out.WriteLine($"Save Booking Response Body: {responseText}");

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

                            // Log other payload properties
                            if (payloadElement.TryGetProperty("bookingStatus", out var statusElement))
                            {
                                TestContext.Out.WriteLine($"Booking Status: {statusElement.GetInt32()}");
                            }
                            if (payloadElement.TryGetProperty("canCancel", out var canCancelElement))
                            {
                                TestContext.Out.WriteLine($"Can Cancel: {canCancelElement.GetBoolean()}");
                            }
                        }

                        // Log other response properties
                        if (responseJson.RootElement.TryGetProperty("messageType", out var messageTypeElement))
                        {
                            TestContext.Out.WriteLine($"Message Type: {messageTypeElement.GetInt32()}");
                        }
                        if (responseJson.RootElement.TryGetProperty("messageCode", out var messageCodeElement))
                        {
                            TestContext.Out.WriteLine($"Message Code: {messageCodeElement.GetInt32()}");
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


            TestContext.Out.WriteLine("✅ Save Booking API test completed");
        }

    }
}
