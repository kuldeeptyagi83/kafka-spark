using System;
using MTIDriverAppTestAutomation.Models;
using MTIDriverAppTestAutomation.Utils;

namespace MTIDriverAppTestAutomation.Utils
{
    public static class WebTelOpsBookingRequestHelper
    {
        /// <summary>
        /// Creates a booking request body for creating a new booking in staging environment
        /// </summary>
        /// <param name="bearerToken">The bearer token for authentication</param>
        /// <returns>Anonymous object representing the create booking request</returns>
        public static object CreateBookingRequestBody(string bearerToken)
        {
            return new
            {
                accessToken = bearerToken,
                systemId = "BCC",
                tenantId = EnvironmentConfigManager.GetWebTelOpsTenantId(),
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
                        timeUtcIso = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                        dateUtcIso = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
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
        }

        /// <summary>
        /// Creates a booking request body for assigning a booking to a driver in staging environment
        /// </summary>
        /// <param name="bearerToken">The bearer token for authentication</param>
        /// <param name="bookingId">The booking ID to assign</param>
        /// <param name="tenantIdString">The tenant ID string</param>
        /// <param name="requestedDriver">The requested driver (optional, defaults to driver 707)</param>
        /// <returns>Anonymous object representing the assign booking request</returns>
        public static object AssignBookingRequestBody(string bearerToken, long bookingId, string tenantIdString, object requestedDriver = null)
        {
            return new
            {
                accessToken = bearerToken,
                systemId = "BCC",
                tenantId = tenantIdString,
                actionType = 2,
                operatorName = "Thursday Next",
                operatorId = "4bdc5050-807e-4408-889e-667cddbffa1b",
                operatorUserName = "webqueryoperator@hotmail.com",
                booking = new
                {
                    id = $"BCC_{bookingId}",
                    dispatchBookingId = bookingId,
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
                        dateUtcIso = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                        timeUtcIso = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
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
                    requestedDriver = requestedDriver ?? new { identifier = 49260, name = "707" },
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
                        lastDispatchActionTimeUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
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
        }

        /// <summary>
        /// Creates a booking request body for testing environment (TST1)
        /// </summary>
        /// <param name="bearerToken">The bearer token for authentication</param>
        /// <returns>Anonymous object representing the test booking request</returns>
        public static object CreateTestBookingRequestBody(string bearerToken)
        {
            return new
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
                        dateUtcIso = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                        timeUtcIso = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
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
        }
    }
}
