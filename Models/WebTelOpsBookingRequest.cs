using System;

namespace MTIDriverAppTestAutomation.Models
{
    public class WebTelOpsBookingRequest
    {
        public string AccessToken { get; set; } = string.Empty;
        public string SystemId { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
        public int ActionType { get; set; }
        public string OperatorName { get; set; } = string.Empty;
        public string OperatorId { get; set; } = string.Empty;
        public string OperatorUserName { get; set; } = string.Empty;
        public BookingDetails Booking { get; set; } = new BookingDetails();
    }

    public class BookingDetails
    {
        public string Id { get; set; } = string.Empty;
        public long DispatchBookingId { get; set; } = -1;
        public string CityId { get; set; } = string.Empty;
        public LocationDetails Pickup { get; set; } = new LocationDetails();
        public LocationDetails Dropoff { get; set; } = new LocationDetails();
        public object[] Locations { get; set; } = new object[0];
        public BookingContactDetails BookingContact { get; set; } = new BookingContactDetails();
        public object[] Conditions { get; set; } = new object[0];
        public object[] JobOptions { get; set; } = new object[0];
        public ScheduleDetails Schedule { get; set; } = new ScheduleDetails();
        public PaymentDetails Payment { get; set; } = new PaymentDetails();
        public int ProductId { get; set; }
        public int ServiceId { get; set; }
        public string FleetId { get; set; } = string.Empty;
        public DriverVehicleDetails RequestedDriver { get; set; } = new DriverVehicleDetails();
        public DriverVehicleDetails RequestedVehicle { get; set; } = new DriverVehicleDetails();
        public DriverVehicleDetails AssignedDriver { get; set; } = new DriverVehicleDetails();
        public DriverVehicleDetails AssignedVehicle { get; set; } = new DriverVehicleDetails();
        public OperatorDetails OperatorDetails { get; set; } = new OperatorDetails();
        public BookingSourceDetails BookingSource { get; set; } = new BookingSourceDetails();
        public DiscountDetails Discount { get; set; } = new DiscountDetails();
        public PromoCodeDetails PromoCode { get; set; } = new PromoCodeDetails();
        public CustomerStatusDetails CustomerStatus { get; set; } = new CustomerStatusDetails();
        public int BookingStatus { get; set; } = -1;
        public int RingbackCount { get; set; } = 0;
        public bool FromHistory { get; set; } = false;
        public bool CanCancel { get; set; } = true;
        public string JobLimitRemarkText { get; set; } = string.Empty;
        public int Grading { get; set; } = 0;
        public BookingAccountDetails BookingAccount { get; set; } = new BookingAccountDetails();
        public BookingTemplateDetails BookingTemplate { get; set; } = new BookingTemplateDetails();
        public SupervisorDataDetails SupervisorData { get; set; } = new SupervisorDataDetails();
        public string ExtensionNumber { get; set; } = string.Empty;
        public string PickupDateTimeUtcIso { get; set; } = "0001-01-01T00:00:00Z";
        public string CompleteDateTimeUtcIso { get; set; } = "0001-01-01T00:00:00Z";
        public bool IsSupervisorBooking { get; set; } = false;
    }

    public class LocationDetails
    {
        public long DispatchSystemLocationId { get; set; } = -1;
        public int LocationType { get; set; }
        public AddressDetails Address { get; set; } = new AddressDetails();
        public string DriverComments { get; set; } = string.Empty;
        public CustomerDetails Customer { get; set; } = new CustomerDetails();
        public NotificationDetails Notifications { get; set; } = new NotificationDetails();
        public bool IsNoJobLeg { get; set; } = false;
        public int PassengerCount { get; set; } = 0;
        public string SortId { get; set; } = string.Empty;
    }

    public class AddressDetails
    {
        public long DispatchAddressId { get; set; } = -1;
        public int AddressType { get; set; }
        public GeoLocationDetails GeoLocation { get; set; } = new GeoLocationDetails();
        public GeoLocationDetails DispatchGeoLocation { get; set; } = new GeoLocationDetails();
        public string Unit { get; set; } = string.Empty;
        public string StreetNumber { get; set; } = string.Empty;
        public NameIdDetails Street { get; set; } = new NameIdDetails();
        public NameIdDetails Designation { get; set; } = new NameIdDetails();
        public NameIdDetails Suburb { get; set; } = new NameIdDetails();
        public NameIdDetails Place { get; set; } = new NameIdDetails();
        public string Subdivision { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Postcode { get; set; } = string.Empty;
        public string FullAddress { get; set; } = string.Empty;
        public int AreaNumber { get; set; }
        public string ThirdPartyPlaceId { get; set; } = string.Empty;
        public long DispatchSystemPositionId { get; set; } = 0;
        public long DispatchSystemSegmentId { get; set; } = -1;
        public int GeoSourceType { get; set; }
        public object[] AddressRemarks { get; set; } = new object[0];
        public GeoLocationDetails OriginalGeoLocation { get; set; } = new GeoLocationDetails();
        public int OriginalAreaNumber { get; set; } = 0;
        public bool IsPickPointOverride { get; set; } = false;
        public string? PickupTelopNote { get; set; }
        public string? DropoffTelopNote { get; set; }
    }

    public class GeoLocationDetails
    {
        public double GpsLat { get; set; }
        public double GpsLong { get; set; }
        public int GpsDirection { get; set; } = 0;
        public int GpsSpeed { get; set; } = 0;
    }

    public class NameIdDetails
    {
        public long Id { get; set; } = -1;
        public string Name { get; set; } = string.Empty;
    }

    public class CustomerDetails
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool SendPhoneToDriver { get; set; } = false;
    }

    public class NotificationDetails
    {
        public bool MessageOnApproach { get; set; } = false;
        public bool EmailOnApproach { get; set; } = false;
        public bool CallOnApproach { get; set; } = false;
        public bool CustomerCallOut { get; set; } = false;
        public bool MessageOnCreate { get; set; } = false;
    }

    public class BookingContactDetails
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string BookingInfo { get; set; } = string.Empty;
        public bool EmailOnCreate { get; set; } = false;
        public bool EmailOnAccept { get; set; } = false;
        public bool EmailOnPickup { get; set; } = false;
        public bool EmailOnComplete { get; set; } = false;
    }

    public class ScheduleDetails
    {
        public string DateUtcIso { get; set; } = string.Empty;
        public string TimeUtcIso { get; set; } = string.Empty;
        public bool TimeNow { get; set; } = true;
        public bool WillCall { get; set; } = false;
    }

    public class PaymentDetails
    {
        public string Price { get; set; } = "0.00";
        public string ChargesTotal { get; set; } = "0.00";
        public string Tip { get; set; } = "0.00";
    }

    public class DriverVehicleDetails
    {
        public long Identifier { get; set; } = -1;
        public string Name { get; set; } = string.Empty;
    }

    public class OperatorDetails
    {
        public string Identifier { get; set; } = "0";
        public string Name { get; set; } = string.Empty;
    }

    public class BookingSourceDetails
    {
        public string Identifier { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class DiscountDetails
    {
        public string Identifier { get; set; } = "-1";
        public string Name { get; set; } = string.Empty;
    }

    public class PromoCodeDetails
    {
        public string Identifier { get; set; } = "-1";
        public string Name { get; set; } = string.Empty;
    }

    public class CustomerStatusDetails
    {
        public string Identifier { get; set; } = "-1";
        public string Name { get; set; } = string.Empty;
    }

    public class BookingAccountDetails
    {
        public long AccountId { get; set; } = -1;
        public string AccountNumber { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public long AccountUserId { get; set; } = -1;
        public long CostCentreId { get; set; } = -1;
        public string CostCentreName { get; set; } = string.Empty;
        public long FixedRunId { get; set; } = -1;
    }

    public class BookingTemplateDetails
    {
        public long TemplateId { get; set; } = -1;
        public string TemplateKey { get; set; } = string.Empty;
        public int TemplateType { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public bool TemplateLocked { get; set; } = false;
        public bool StopService { get; set; } = false;
        public string TelopInformation { get; set; } = string.Empty;
        public object[] BookingHistory { get; set; } = new object[0];
    }

    public class SupervisorDataDetails
    {
        public int ShowCoverMultiplier { get; set; } = 0;
        public int RingMultiplier { get; set; } = 0;
        public int ShowCoverSizeMeters { get; set; } = 0;
        public int AutoCoverRingSizeMeters { get; set; } = 0;
        public int RingSizeMeters { get; set; } = 0;
        public int RingNumber { get; set; } = 0;
        public bool IsAssigned { get; set; } = false;
        public bool IsPrescribed { get; set; } = false;
        public bool ManualOutloadAvailable { get; set; } = false;
        public int CoverJobDisplayPriority { get; set; } = 0;
        public string LastRingbackTimeUtc { get; set; } = "0001-01-01T00:00:00Z";
        public string FirstSentToSupervisorTimeUtc { get; set; } = "0001-01-01T00:00:00Z";
        public string LastDispatchActionTimeUtc { get; set; } = "0001-01-01T00:00:00Z";
        public string LastActionTimeUtc { get; set; } = "0001-01-01T00:00:00Z";
        public string LastActionDescription { get; set; } = string.Empty;
        public long LastActionId { get; set; } = -1;
        public int SupervisorReason { get; set; } = 0;
        public int PaybackLevel { get; set; } = 0;
        public string LastDispatchRemark { get; set; } = string.Empty;
        public bool Ignored { get; set; } = false;
    }
}
