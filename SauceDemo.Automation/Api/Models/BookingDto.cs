using System.Text.Json.Serialization;

namespace SauceDemo.Automation.Api.Models;

public class BookingDto
{
    // The first name of the guest
    [JsonPropertyName("firstname")]
    public string Firstname { get; set; } = string.Empty;
    
    // The last name of the guest
    [JsonPropertyName("lastname")]
    public string Lastname { get; set; } = string.Empty;

    // The total price for the booking
    [JsonPropertyName("totalprice")]
    public int TotalPrice { get; set; }
    
    // Whether the deposit has been paid
    [JsonPropertyName("depositpaid")]
    public bool DepositPaid { get; set; }

    // The booking dates, represented by a BookingDatesDto object
    [JsonPropertyName("bookingdates")]
    public BookingDatesDto BookingDates { get; set; } = new();
}