using System.Text.Json.Serialization;

namespace SauceDemo.Automation.Api.Models;

public class BookingResponseDto
{
    // The unique identifier for the booking
    [JsonPropertyName("bookingid")]
    public int BookingId { get; set; }

    // The booking details, represented by a BookingDto object
    [JsonPropertyName("booking")]
    public BookingDto Booking { get; set; } = new();
}