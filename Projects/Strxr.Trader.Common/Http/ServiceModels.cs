using System.Text.Json.Serialization;

namespace Strxr.Trader.Blazor.Components.Models
{
    public class Credentials
    {
        [JsonPropertyName("username")]
        public required string Username { get; init; }
        [JsonPropertyName("password")]
        public required string Password { get; init; }
    }

    public class KafkaClientCredentials
    {
        [JsonPropertyName("bootstrapServer")]
        public string? BootstrapServer { get; init; }
        [JsonPropertyName("user")]
        public string? User { get; init; }
        [JsonPropertyName("pwd")]
        public string? Pwd { get; init; }
    }

    public class ContractDetailsModel
    {
        [JsonPropertyName("symbol")] 
        public string? Symbol { get; set; }
        [JsonPropertyName("secType")] 
        public string? SecType { get; set; }
        [JsonPropertyName("currency")] 
        public string? Currency { get; set; }
        [JsonPropertyName("exchange")] 
        public string? Exchange { get; set; }
    }
}
