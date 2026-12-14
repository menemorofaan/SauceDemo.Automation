using Newtonsoft.Json.Linq;
using RestSharp;
using SauceDemo.Automation.Api.Models;

namespace SauceDemo.Automation.Tests.Api.Clients;

public class BookingClient
{
    // RestClient instance for making API requests
    private readonly RestClient _client;

    public BookingClient()
    {
        var options = new RestClientOptions("https://restful-booker.herokuapp.com");
        _client = new RestClient(options);

        // Add a default header to the RestClient to specify that we expect JSON responses from the API
        _client.AddDefaultHeader("Accept", "application/json");
    }

    // Method for creating a new booking
    public async Task<RestResponse<BookingResponseDto>> CreateBookingAsync(BookingDto booking)
    {
        var request = new RestRequest("/booking", Method.Post);
        request.AddJsonBody(booking);

        return await _client.ExecuteAsync<BookingResponseDto>(request);
    }

    // Method for retrieving a booking by its ID
    public async Task<RestResponse<BookingDto>> GetBookingByIdAsync(int id)
    {
        var request = new RestRequest($"/booking/{id}", Method.Get);

        return await _client.ExecuteAsync<BookingDto>(request);
    }

    // Method for updating a existing booking
    public async Task<RestResponse<BookingDto>> UpdateBookingAsync(int id, BookingDto booking, string token)
    {
        var request = new RestRequest($"/booking/{id}", Method.Put);
        request.AddHeader("Cookie", $"token={token}");
        request.AddJsonBody(booking);

        return await _client.ExecuteAsync<BookingDto>(request);
    }

    // Method for deleting a booking by its ID
    public async Task<RestResponse> DeleteBookingAsync(int id, string token)
    {
        var request = new RestRequest($"/booking/{id}", Method.Delete);
        request.AddHeader("Cookie", $"token={token}");

        return await _client.ExecuteAsync(request);
    }
}