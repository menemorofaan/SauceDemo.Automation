using System.Text.Json.Serialization;

namespace SauceDemo.Automation.Api.Models;

public class BookingDatesDto
{
    [JsonPropertyName("checkin")]
    public string Checkin { get; set; } = string.Empty;

    [JsonPropertyName("checkout")]
    public string Checkout { get; set; } = string.Empty;
}