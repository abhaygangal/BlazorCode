using Microsoft.Extensions.Logging;
using Strxr.Trader.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Blazor.Components.Services.Cache;
using CommunityToolkit.Mvvm.Messaging;
using Strxr.Trader.Common.EventAggregator;
using Strxr.Trader.Blazor.Components.Services.Cache.DataStore;
using Strxr.Trader.Blazor.Components.Services.StaticData;

namespace Strxr.Trader.Blazor.Components.ViewModels.Trading
{
    public class OptionChainViewModel : StrxrViewModelBase, IKeyProvider, ICacheData
    {
        private readonly ILogger<OptionChainViewModel> _logger =
            CommonStaticHelper.ServicesHelper.LoggerFactory.CreateLogger<OptionChainViewModel>();

        private string? _symbol;
        private decimal? _strike;
        private string? _expiration;
        private string? _putCall;
        private long? _volume;
        private decimal? _last;
        private decimal? _high;
        private decimal? _low;
        private decimal? _close;
        private decimal? _bid;
        private decimal? _ask;
        private long? _bidSize;
        private long? _askSize;
        private long? _lastSize;
        private decimal? _delta;
        private decimal? _impliedVolatality;
        private decimal? _timeValue;
        private decimal? _change;
        private decimal? _changePercent;
        private long? _lastUpdateTime;
        private string? _messageStr;
        private string? _optionsKey;
        private string? _cacheOperation;
        private string? _cacheType;
        private string? _cacheKey;

        [JsonPropertyName("cacheOperation")]
        public string? CacheOperation
        {
            get => _cacheOperation;
            set => SetProperty(ref _cacheOperation, value);
        }

        [JsonPropertyName("symbol")]
        public string? Symbol
        {
            get => _symbol;
            set => SetProperty(ref _symbol, value);
        }

        [JsonPropertyName("strike")]
        public decimal? Strike
        {
            get => _strike;
            set => SetProperty(ref _strike, value);
        }

        [JsonPropertyName("expiration")]
        public string? Expiration
        {
            get => _expiration;
            set => SetProperty(ref _expiration, value);
        }

        [JsonPropertyName("putCall")]
        public string? PutCall
        {
            get => _putCall;
            set => SetProperty(ref _putCall, value);
        }

        [JsonPropertyName("volume")]
        public long? Volume
        {
            get => _volume;
            set => SetProperty(ref _volume, value);
        }

        [JsonPropertyName("last")]
        public decimal? Last
        {
            get => _last;
            set => SetProperty(ref _last, value);
        }

        [JsonPropertyName("high")]
        public decimal? High
        {
            get => _high;
            set => SetProperty(ref _high, value);
        }

        [JsonPropertyName("low")]
        public decimal? Low
        {
            get => _low;
            set => SetProperty(ref _low, value);
        }

        [JsonPropertyName("close")]
        public decimal? Close
        {
            get => _close;
            set => SetProperty(ref _close, value);
        }

        [JsonPropertyName("bid")]
        public decimal? Bid
        {
            get => _bid;
            set => SetProperty(ref _bid, value);
        }

        [JsonPropertyName("ask")]
        public decimal? Ask
        {
            get => _ask;
            set => SetProperty(ref _ask, value);
        }

        [JsonPropertyName("bidSize")]
        public long? BidSize
        {
            get => _bidSize;
            set => SetProperty(ref _bidSize, value);
        }

        [JsonPropertyName("askSize")]
        public long? AskSize
        {
            get => _askSize;
            set => SetProperty(ref _askSize, value);
        }

        [JsonPropertyName("lastSize")]
        public long? LastSize
        {
            get => _lastSize;
            set => SetProperty(ref _lastSize, value);
        }

        [JsonPropertyName("delta")]
        public decimal? Delta
        {
            get => _delta;
            set => SetProperty(ref _delta, value);
        }

        [JsonPropertyName("impliedVolatality")]
        public decimal? ImpliedVolatality
        {
            get => _impliedVolatality;
            set => SetProperty(ref _impliedVolatality, value);
        }

        [JsonPropertyName("timeValue")]
        public decimal? TimeValue
        {
            get => _timeValue;
            set => SetProperty(ref _timeValue, value);
        }

        [JsonPropertyName("change")]
        public decimal? Change
        {
            get => _change;
            set => SetProperty(ref _change, value);
        }

        [JsonPropertyName("changePercent")]
        public decimal? ChangePercent
        {
            get => _changePercent;
            set => SetProperty(ref _changePercent, value);
        }

        [JsonPropertyName("lastUpdateTime")]
        public long? LastUpdateTime
        {
            get => _lastUpdateTime;
            set => SetProperty(ref _lastUpdateTime, value);
        }

        [JsonPropertyName("messageStr")]
        public string? MessageStr
        {
            get => _messageStr;
            set => SetProperty(ref _messageStr, value);
        }

        [JsonPropertyName("key")]
        public string? OptionsKey
        {
            get => _optionsKey;
            set
            {
                CacheKey = value;
                SetProperty(ref _optionsKey, value);
            }
        }

        [JsonPropertyName("cacheType")]
        public string? CacheType
        {
            get => _cacheType;
            set => SetProperty(ref _cacheType, value);
        }

        [JsonPropertyName("cacheKey")]
        public string? CacheKey
        {
            get => _cacheKey;
            set => SetProperty(ref _cacheKey, value);
        }

        public string GetKey()
        {
            if (string.IsNullOrEmpty(OptionsKey))
                throw new ArgumentNullException(nameof(OptionsKey));
            return OptionsKey;
        }

        public OptionChainViewModel()
        {
            WeakReferenceMessenger.Default.Register<MarketDataUpdateTickEvent>(this, MarketDataTickHandler);
        }

        private void MarketDataTickHandler(object recipient, MarketDataUpdateTickEvent message)
        {
            if (!string.IsNullOrEmpty(OptionsKey))
            {
                var marketData = MarketDataHelper.GetTupleFromString(OptionsKey);
                if (marketData is { LastUpdateTime: not null, CacheKey: not null } && LastUpdateTime <= marketData.LastUpdateTime)
                {
                    UpdateMarketOptionData(marketData);
                }
            }
        }

        private void UpdateMarketOptionData((string? CacheOperation, string? CacheType, string? CacheKey, decimal? Strike, string? Expiration, string? PutCall, long? Volume, decimal? Last, decimal? High, decimal? Low, decimal? Close, decimal? Bid, decimal? Ask, long? BidSize, long? AskSize, long? LastSize, decimal? Delta, decimal? ImpliedVolatality, decimal? TimeValue, decimal? Change, decimal? ChangePercent, long? LastUpdateTime) marketData)
        {
            CacheOperation = marketData.CacheOperation;
            CacheType = marketData.CacheType;
            CacheKey = marketData.CacheKey;
            Strike = marketData.Strike;
            Expiration = marketData.Expiration;
            PutCall = marketData.PutCall;
            Volume = marketData.Volume;
            Last = marketData.Last;
            High = marketData.High;
            Low = marketData.Low;
            Close = marketData.Close;
            Bid = marketData.Bid;
            Ask = marketData.Ask;
            BidSize = marketData.BidSize;
            AskSize = marketData.AskSize;
            LastSize = marketData.LastSize;
            Delta = marketData.Delta;
            ImpliedVolatality = marketData.ImpliedVolatality;
            TimeValue = marketData.TimeValue;
            Change = marketData.Change;
            ChangePercent = marketData.ChangePercent;
            LastUpdateTime = marketData.LastUpdateTime;
        }

        public override void Dispose()
        {
            WeakReferenceMessenger.Default.UnregisterAll(this);
            base.Dispose();
        }
    }
}
