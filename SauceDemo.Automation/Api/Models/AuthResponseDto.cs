using System.Text.Json.Serialization;

namespace SauceDemo.Automation.Api.Models;
public class AuthResponseDto
{
    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;
}