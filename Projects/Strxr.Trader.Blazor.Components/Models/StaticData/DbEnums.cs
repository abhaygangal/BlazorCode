using System.Text.Json.Serialization;

namespace Strxr.Trader.Blazor.Components.Models.StaticData
{
    public class DbEnums
    {
        [JsonPropertyName("OpenClose")]
        public List<string> OpenClose { get; set; } = [];
        [JsonPropertyName("OrderBoolean")]
        public List<string> OrderBoolean { get; set; } = [];
        [JsonPropertyName("BuySell")]
        public List<string> BuySell { get; set; } = [];
        [JsonPropertyName("OptionStrikeStrategy")]
        public List<string> OptionStrikeStrategy { get; set; } = [];
        [JsonPropertyName("OrderAction")]
        public List<string> OrderAction { get; set; } = [];
        [JsonPropertyName("Exchange")]
        public List<string> Exchange { get; set; } = [];
        [JsonPropertyName("PutCall")]
        public List<string> PutCall { get; set; } = [];
        [JsonPropertyName("SecType")]
        public List<string> SecType { get; set; } = [];
        [JsonPropertyName("OrderStatus")]
        public List<string> OrderStatus { get; set; } = [];
        [JsonPropertyName("OrderType")]
        public List<string> OrderType { get; set; } = [];
        [JsonPropertyName("BasketAction")]
        public List<string> BasketAction { get; set; } = [];
        [JsonPropertyName("TimeInForce")]
        public List<string> TimeInForce { get; set; } = [];
        [JsonPropertyName("TickType")]
        public List<string> TickType { get; set; } = [];
        [JsonPropertyName("OcaType")]
        public List<string> OcaType { get; set; } = [];
    }
}
