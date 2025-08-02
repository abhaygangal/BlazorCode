using Strxr.Trader.Common.ExcelServices;
using System.Text.Json.Serialization;
using Strxr.Trader.Common.Json;

namespace Strxr.Trader.Blazor.Components.Models.Trading
{
    public class OrderModel : StrxrModelBase
    {

        [JsonPropertyName("orderTranId")]
        public int? OrderTranId { get; set; }

        [JsonPropertyName("orderId")]
        public int? OrderId { get; set; }

        [JsonPropertyName("parentOrderId")]
        public int? ParentOrderId { get; set; }

        [JsonPropertyName("basketId")]
        public int? BasketId { get; set; }

        [JsonPropertyName("basketTranId")]
        public int? BasketTranId { get; set; }

        [JsonPropertyName("twsOrderId")]
        public int? TwsOrderId { get; set; }

        [JsonPropertyName("twsParentOrderId")]
        public int? TwsParentOrderId { get; set; }

        [JsonPropertyName("version")]
        public int? Version { get; set; }

        [JsonPropertyName("orderStatus")]
        public string? OrderStatus { get; set; }

        [JsonIgnore]
        public string ClientOrderId { get; } = Guid.NewGuid().ToString("D");

        [JsonPropertyName("clientOrderId")]
        public string ServiceClientOrderId { get; set; }


        [JsonPropertyName("clientBasketName")]
        public string? ClientBasketName { get; set; }

        [ExcelData("Action")]
        [JsonPropertyName("buySell")]
        public string? BuySell { get; set; }

        [ExcelData("Quantity")]
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("unfilledQuantity")]
        public int UnfilledQuantity { get; set; }

        [ExcelData("OrderType")]
        [JsonPropertyName("orderType")]
        public string? OrderType { get; set; }

        [JsonPropertyName("limitPrice")]
        public decimal? LimitPrice { get; set; }

        [JsonPropertyName("lastFillPrice")]
        public decimal? LastFillPrice { get; set; }

        [JsonPropertyName("timeInForce")]
        public string? TimeInForce { get; set; }

        [JsonPropertyName("account")]
        public string? Account { get; set; }

        [JsonPropertyName("ocaType")]
        public string? OcaType { get; set; }

        [JsonPropertyName("orderAction")]
        public string? OrderAction { get; set; }

        [JsonPropertyName("displaySize")]
        public int? DisplaySize { get; set; }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("blockOrder")]
        public bool BlockOrder { get; set; }

        [JsonPropertyName("sweepToFill")]
        public string? SweepToFill { get; set; }

        [JsonConverter(typeof(UnixTicksDateTimeConverter))]
        [JsonPropertyName("goodAfterTime")]
        public DateTime? GoodAfterTime { get; set; }

        [JsonConverter(typeof(UnixTicksDateTimeConverter))]
        [JsonPropertyName("goodTillDate")]
        public DateTime? GoodTillDate { get; set; }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("allOrNone")]
        public bool? AllOrNone { get; set; }

        [JsonPropertyName("trailStopPrice")]
        public decimal? TrailStopPrice { get; set; }

        [JsonPropertyName("trailingPercent")]
        public decimal? TrailingPercent { get; set; }

        [JsonPropertyName("openClose")]
        public string? OpenClose { get; set; }

        [JsonPropertyName("triggerPrice")]
        public decimal? TriggerPrice { get; set; }

        [JsonPropertyName("twsOrderError")]
        public string? TwsOrderError { get; set; }

        [JsonPropertyName("twsContractId")]
        public int? TwsContractId { get; set; }

        [ExcelData("Symbol")]
        [JsonPropertyName("contractSymbol")]
        public string? ContractSymbol { get; set; }

        [JsonPropertyName("contractSecType")]
        public string? ContractSecType { get; set; }

        [JsonPropertyName("contractLastTradeDateOrMonth")]
        public string? ContractLastTradeDateOrMonth { get; set; }

        [JsonConverter(typeof(UnixTicksDateTimeConverter))]
        [JsonPropertyName("contractLastTradeDate")]
        public DateTime? ContractLastTradeDate { get; set; }

        [JsonPropertyName("contractStrikePrice")]
        public decimal? ContractStrikePrice { get; set; }

        [JsonPropertyName("contractPutCall")]
        public string? ContractPutCall { get; set; }

        [JsonPropertyName("contractMultiplier")]
        public decimal? ContractMultiplier { get; set; }

        [JsonPropertyName("contractExchange")]
        public string? ContractExchange { get; set; }

        [JsonPropertyName("contractCurrency")]
        public string? ContractCurrency { get; set; }

        [JsonPropertyName("contractPrimaryExch")]
        public string? ContractPrimaryExch { get; set; }

        [JsonPropertyName("contractComboLegsDescription")]
        public string? ContractComboLegsDescription { get; set; }

        [JsonPropertyName("twsClient")]
        public string? TwsClient { get; set; }

        [JsonPropertyName("updatedBy")]
        public string? UpdatedBy { get; set; }

        [JsonConverter(typeof(UnixTicksDateTimeConverter))]
        [JsonPropertyName("lastUpdateTime")]
        public DateTime? LastUpdateTime { get; set; }

    }
}
