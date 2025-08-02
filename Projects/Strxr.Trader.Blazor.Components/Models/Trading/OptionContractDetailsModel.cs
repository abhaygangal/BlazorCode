

using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json.Serialization;

namespace Strxr.Trader.Blazor.Components.Models.Trading
{
    public class OptionContractDetailsModel : StrxrModelBase
    {
        private int? _conId;
        private string? _symbol;
        private string? _secType;
        private string? _lastTradeDateOrContractMonth;
        private decimal? _strike;
        private string? _right;
        private string? _multiplier;
        private string? _exchange;
        private string? _primaryExch;
        private string? _currency;
        private string? _localSymbol;
        private string? _tradingClass;
        private string? _secIdType;
        private string? _secId;
        private string? _description;
        private string? _issuerId;
        private string? _marketName;
        private decimal? _minTick;
        private int? _priceMagnifier;
        private string? _orderTypes;
        private string? _validExchanges;
        private int? _underConId;
        private string? _longName;
        private string? _contractMonth;
        private string? _industry;
        private string? _category;
        private string? _subcategory;
        private string? _timeZoneId;
        private string? _tradingHours;
        private string? _liquidHours;
        private string? _evRule;
        private decimal? _evMultiplier;
        private int? _aggGroup;
        private string? _underSymbol;
        private string? _underSecType;
        private string? _marketRuleIds;
        private string? _realExpirationDate;
        private string? _lastTradeTime;
        private string? _stockType;
        private long? _minSize;
        private long? _sizeIncrement;
        private long? _suggestedSizeIncrement;
        private string? _optionKey;

        [JsonPropertyName("conid")]
        public int? ConId
        {
            get => _conId;
            set => SetProperty(ref _conId, value);
        }

        [JsonPropertyName("symbol")]
        public string? Symbol
        {
            get => _symbol;
            set => SetProperty(ref _symbol, value);
        }

        [JsonPropertyName("secType")]
        public string? SecType
        {
            get => _secType;
            set => SetProperty(ref _secType, value);
        }

        [JsonPropertyName("lastTradeDateOrContractMonth")]
        public string? LastTradeDateOrContractMonth
        {
            get => _lastTradeDateOrContractMonth;
            set => SetProperty(ref _lastTradeDateOrContractMonth, value);
        }

        [JsonPropertyName("strike")]
        public decimal? Strike
        {
            get => _strike;
            set => SetProperty(ref _strike, value);
        }

        [JsonPropertyName("right")]
        public string? Right
        {
            get => _right;
            set => SetProperty(ref _right, value);
        }

        [JsonPropertyName("multiplier")]
        public string? Multiplier
        {
            get => _multiplier;
            set => SetProperty(ref _multiplier, value);
        }

        [JsonPropertyName("exchange")]
        public string? Exchange
        {
            get => _exchange;
            set => SetProperty(ref _exchange, value);
        }

        [JsonPropertyName("primaryExch")]
        public string? PrimaryExch
        {
            get => _primaryExch;
            set => SetProperty(ref _primaryExch, value);
        }

        [JsonPropertyName("currency")]
        public string? Currency
        {
            get => _currency;
            set => SetProperty(ref _currency, value);
        }

        [JsonPropertyName("localSymbol")]
        public string? LocalSymbol
        {
            get => _localSymbol;
            set => SetProperty(ref _localSymbol, value);
        }

        [JsonPropertyName("tradingClass")]
        public string? TradingClass
        {
            get => _tradingClass;
            set => SetProperty(ref _tradingClass, value);
        }

        [JsonPropertyName("secIdType")]
        public string? SecIdType
        {
            get => _secIdType;
            set => SetProperty(ref _secIdType, value);
        }

        [JsonPropertyName("secId")]
        public string? SecId
        {
            get => _secId;
            set => SetProperty(ref _secId, value);
        }

        [JsonPropertyName("description")]
        public string? Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        [JsonPropertyName("issuerId")]
        public string? IssuerId
        {
            get => _issuerId;
            set => SetProperty(ref _issuerId, value);
        }

        [JsonPropertyName("marketName")]
        public string? MarketName
        {
            get => _marketName;
            set => SetProperty(ref _marketName, value);
        }

        [JsonPropertyName("mintick")]
        public decimal? MinTick
        {
            get => _minTick;
            set => SetProperty(ref _minTick, value);
        }

        [JsonPropertyName("priceMagnifier")]
        public int? PriceMagnifier
        {
            get => _priceMagnifier;
            set => SetProperty(ref _priceMagnifier, value);
        }

        [JsonPropertyName("orderTypes")]
        public string? OrderTypes
        {
            get => _orderTypes;
            set => SetProperty(ref _orderTypes, value);
        }

        [JsonPropertyName("validExchanges")]
        public string? ValidExchanges
        {
            get => _validExchanges;
            set => SetProperty(ref _validExchanges, value);
        }

        [JsonPropertyName("underConid")]
        public int? UnderConId
        {
            get => _underConId;
            set => SetProperty(ref _underConId, value);
        }

        [JsonPropertyName("longName")]
        public string? LongName
        {
            get => _longName;
            set => SetProperty(ref _longName, value);
        }

        [JsonPropertyName("contractMonth")]
        public string? ContractMonth
        {
            get => _contractMonth;
            set => SetProperty(ref _contractMonth, value);
        }

        [JsonPropertyName("industry")]
        public string? Industry
        {
            get => _industry;
            set => SetProperty(ref _industry, value);
        }

        [JsonPropertyName("category")]
        public string? Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        [JsonPropertyName("subcategory")]
        public string? Subcategory
        {
            get => _subcategory;
            set => SetProperty(ref _subcategory, value);
        }

        [JsonPropertyName("timeZoneId")]
        public string? TimeZoneId
        {
            get => _timeZoneId;
            set => SetProperty(ref _timeZoneId, value);
        }

        [JsonPropertyName("tradingHours")]
        public string? TradingHours
        {
            get => _tradingHours;
            set => SetProperty(ref _tradingHours, value);
        }

        [JsonPropertyName("liquidHours")]
        public string? LiquidHours
        {
            get => _liquidHours;
            set => SetProperty(ref _liquidHours, value);
        }

        [JsonPropertyName("evRule")]
        public string? EvRule
        {
            get => _evRule;
            set => SetProperty(ref _evRule, value);
        }

        [JsonPropertyName("evMultiplier")]
        public decimal? EvMultiplier
        {
            get => _evMultiplier;
            set => SetProperty(ref _evMultiplier, value);
        }

        [JsonPropertyName("aggGroup")]
        public int? AggGroup
        {
            get => _aggGroup;
            set => SetProperty(ref _aggGroup, value);
        }

        [JsonPropertyName("underSymbol")]
        public string? UnderSymbol
        {
            get => _underSymbol;
            set => SetProperty(ref _underSymbol, value);
        }

        [JsonPropertyName("underSecType")]
        public string? UnderSecType
        {
            get => _underSecType;
            set => SetProperty(ref _underSecType, value);
        }

        [JsonPropertyName("marketRuleIds")]
        public string? MarketRuleIds
        {
            get => _marketRuleIds;
            set => SetProperty(ref _marketRuleIds, value);
        }

        [JsonPropertyName("realExpirationDate")]
        public string? RealExpirationDate
        {
            get => _realExpirationDate;
            set => SetProperty(ref _realExpirationDate, value);
        }

        [JsonPropertyName("lastTradeTime")]
        public string? LastTradeTime
        {
            get => _lastTradeTime;
            set => SetProperty(ref _lastTradeTime, value);
        }

        [JsonPropertyName("stockType")]
        public string? StockType
        {
            get => _stockType;
            set => SetProperty(ref _stockType, value);
        }

        [JsonPropertyName("minSize")]
        public long? MinSize
        {
            get => _minSize;
            set => SetProperty(ref _minSize, value);
        }

        [JsonPropertyName("sizeIncrement")]
        public long? SizeIncrement
        {
            get => _sizeIncrement;
            set => SetProperty(ref _sizeIncrement, value);
        }

        [JsonPropertyName("suggestedSizeIncrement")]
        public long? SuggestedSizeIncrement
        {
            get => _suggestedSizeIncrement;
            set => SetProperty(ref _suggestedSizeIncrement, value);
        }

        [JsonPropertyName("key")]
        public string? OptionKey
        {
            get => _optionKey;
            set => SetProperty(ref _optionKey, value);
        }

        [JsonIgnore]
        public DateTime ExpiryDate => LastTradeDateOrContractMonth == null
            ? new DateTime()
            : DateTime.ParseExact(LastTradeDateOrContractMonth, "MMddyyyy", CultureInfo.InvariantCulture);
    }
}
