using System.Text.Json.Serialization;
using Strxr.Trader.Common.Json;

namespace Strxr.Trader.Blazor.Components.Models.Trading
{
    public class BasketModel : StrxrModelBase
    {

        [JsonPropertyName("basketTranId")]
        public int? BasketTranId { get; set; }

        [JsonPropertyName("basketId")]
        public int? BasketId { get; set; }

        [JsonPropertyName("basketName")]
        public string? BasketName { get; set; }

        [JsonPropertyName("basketAction")]
        public string? BasketAction { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("coverLongStkPositions")]
        public bool CoverLongStkPositions { get; set; }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("coverShortStkPositions")]
        public bool CoverShortStkPositions { get; set; }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("sellCoveredCalls")]
        public bool SellCoveredCalls { get; set; }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("buyProtectivePuts")]
        public bool BuyProtectivePuts { get; set; }

        [JsonPropertyName("sellCallsStrikeSelectionStrategy")]
        public string? SellCallsStrikeSelectionStrategy { get; set; }

        [JsonPropertyName("buyPutsStrikeSelectionStrategy")]
        public string? BuyPutsStrikeSelectionStrategy { get; set; }

        [JsonPropertyName("sellCallsNearestExpirationDays")]
        public int? SellCallsNearestExpirationDays { get; set; }

        [JsonPropertyName("buyPutsNearestExpirationDays")]
        public int? BuyPutsNearestExpirationDays { get; set; }

        [JsonPropertyName("sellCallsStrikeNearestToDelta")]
        public decimal? SellCallsStrikeNearestToDelta { get; set; }

        [JsonPropertyName("buyPutsStrikeNearestToDelta")]
        public decimal? BuyPutsStrikeNearestToDelta { get; set; }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("closeAllPositions")]
        public bool CloseAllPositions { get; set; }

        [JsonPropertyName("version")]
        public int? Version { get; set; }

    }
}
