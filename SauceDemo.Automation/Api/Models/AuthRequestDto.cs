using System.Text.Json.Serialization;

namespace SauceDemo.Automation.Api.Models;

public class AuthRequestDto
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}