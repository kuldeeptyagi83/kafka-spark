using System;

namespace DispatchSoapApiClient.Models
{
    public class BookingRequest
    {
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string PickupAddress { get; set; } = string.Empty;
        public string DropoffAddress { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public string VehicleType { get; set; } = string.Empty;
        public string SpecialInstructions { get; set; } = string.Empty;
    }
}
