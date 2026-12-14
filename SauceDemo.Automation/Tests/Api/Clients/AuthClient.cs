using RestSharp;
using SauceDemo.Automation.Api.Models;

namespace SauceDemo.Automation.Tests.Api.Clients;

public class AuthClient
{
    private readonly RestClient _client;

    // Constructor to initialize the RestClient with the base URL of the API
    public AuthClient(string baseUrl = "https://restful-booker.herokuapp.com")
    {
        _client = new RestClient(baseUrl);
        _client.AddDefaultHeader("Accept", "application/json");
    }

    // Method to authenticate a user by sending a POST request to the /auth endpoint
    public async Task<RestResponse<AuthResponseDto>> AuthenticateAsync(AuthRequestDto authRequest)
    {
        var request = new RestRequest("/auth", Method.Post);
        request.AddJsonBody(authRequest);
        return await _client.ExecuteAsync<AuthResponseDto>(request);
    }

    // Method to get an authentication token for a user with the specified username and password
    public async Task<string> GetTokenAsync(string username = "admin", string password = "password123")
    {
        var request = new AuthRequestDto { Username = username, Password = password };
        var response = await AuthenticateAsync(request);
        return response.Data?.Token ?? string.Empty;
    }
}