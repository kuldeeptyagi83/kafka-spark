namespace SoapApiClient.Models
{
    public class BookingResponse
    {
        public bool Success { get; set; }
        public string BookingId { get; set; } = string.Empty;
        public string ConfirmationNumber { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public string RawResponse { get; set; } = string.Empty;
    }
}
