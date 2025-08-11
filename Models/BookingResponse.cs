using System.Text.Json.Serialization;
using System.Text.Json;
namespace CnprestApiClient.Models
{
    public class CreateV1bResponse
    {
        public JsonElement? Value { get; set; }
        public bool IsSuccess { get; set; }
        public JsonElement? Error { get; set; }
    }

    public class GetFareV4Response
    {
        public JsonElement? Value { get; set; }
        public bool IsSuccess { get; set; }
        public JsonElement? Error { get; set; }
    }

    public class TrackBookingByKeyResponse
    {
        public JsonElement? Value { get; set; }
        public bool IsSuccess { get; set; }
        public JsonElement? Error { get; set; }
    }
    public class PaymentCardResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("cardType")]
        public string CardType { get; set; } = string.Empty;

        [JsonPropertyName("lastFourDigits")]
        public string LastFourDigits { get; set; } = string.Empty;

        [JsonPropertyName("isDefault")]
        public bool IsDefault { get; set; }
    }

    public class CabServiceResponse
    {
        [JsonPropertyName("isServiceable")]
        public bool IsServiceable { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }

    public class CuratedLocationResponse
    {
        [JsonPropertyName("locationId")]
        public string LocationId { get; set; } = string.Empty;

        [JsonPropertyName("zoneName")]
        public string ZoneName { get; set; } = string.Empty;
    }

    public class BookingValue
    {
        [JsonPropertyName("bookingId")]
        public long BookingId { get; set; }

        [JsonPropertyName("hashCode")]
        public string HashCode { get; set; } = string.Empty;
    }

}
