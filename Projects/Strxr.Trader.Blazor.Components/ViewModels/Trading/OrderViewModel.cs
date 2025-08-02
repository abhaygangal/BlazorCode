using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Security.AccessControl;
using System.Text.Json.Serialization;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Messaging;
using DevExpress.Blazor;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Strxr.Trader.Blazor.Components.Components.Dialogs;
using Strxr.Trader.Blazor.Components.Models.Trading;
using Strxr.Trader.Blazor.Components.Pages.Trader;
using Strxr.Trader.Blazor.Components.Services.Cache.DataStore;
using Strxr.Trader.Blazor.Components.Services.Kafka;
using Strxr.Trader.Blazor.Components.Services.StaticData;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Common;
using Strxr.Trader.Common.EventAggregator;
using Strxr.Trader.Common.ExcelServices;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using KafkaConsumerFactory = Strxr.Trader.Blazor.Components.Services.Kafka.KafkaConsumerFactory;
using KafkaSubscriptionType = Strxr.Trader.Blazor.Components.Services.Kafka.KafkaSubscriptionType;

namespace Strxr.Trader.Blazor.Components.ViewModels.Trading
{
    public class OrderViewModel : StrxrViewModelBase, IKeyProvider
    {
        private readonly ILogger<OrderViewModel> _logger = CommonStaticHelper.ServicesHelper.LoggerFactory.CreateLogger<OrderViewModel>();
        private readonly BasketOrdersService _basketOrderDs = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<BasketOrdersService>();
        private readonly StaticDataService _staticDs = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<StaticDataService>();
        private readonly KafkaConnectionManager _kafkaConnector = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<KafkaConnectionManager>();
        private readonly IValidator<OrderViewModel> _validator = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<IValidator<OrderViewModel>>();
        private readonly object _syncLock = new object();
        private KafkaSubscriptionType _currentSubscription = KafkaSubscriptionType.None;
        private string? _currentSymbolSubscribed = null;
        private string? _currentOptionKeySubscribed = null;
        private int? _orderTranId;
        private int? _orderId;
        private int? _parentOrderId;
        private int? _basketId;
        private int? _basketTranId;
        private int? _twsOrderId;
        private int? _twsParentOrderId;
        private int? _version;
        private string? _orderStatus = BasketConstants.OrderStatusUnknown;
        private string? _clientBasketName;
        private string? _buySell = BasketConstants.Buy;
        private int _quantity;
        private int _unfilledQuantity;
        private string? _orderType;
        private decimal? _limitPrice;
        private decimal? _lastFillPrice;
        private string? _timeInForce = BasketConstants.TimeGtc;
        private string? _account = BasketConstants.UserAccount;
        private string? _ocaType;
        private string? _orderAction = BasketConstants.OrderActionNew;
        private int? _displaySize;
        private bool _blockOrder;
        private string? _sweepToFill;
        private DateTime? _goodAfterTime;
        private DateTime? _goodTillDate;
        private bool? _allOrNone;
        private decimal? _trailStopPrice;
        private decimal? _trailingPercent;
        private string? _openClose;
        private decimal? _triggerPrice;
        private string? _twsOrderError;
        private int? _twsContractId;
        private string? _contractSymbol;
        private string? _contractSecType = BasketConstants.SecTypeStock;
        private string? _contractLastTradeDateOrMonth;
        private DateTime? _contractLastTradeDate;
        private decimal? _contractStrikePrice;
        private string? _contractPutCall = BasketConstants.PutCallNone;
        private decimal? _contractMultiplier;
        private string? _contractExchange = BasketConstants.ExchangeSmart;
        private string? _contractCurrency;
        private string? _contractPrimaryExch;
        private string? _contractComboLegsDescription;
        private string? _twsClient;
        private string? _updatedBy;
        private DateTime? _lastUpdateTime;
        private bool _isTransmitDisabled;
        private bool _isCancelDisabled;
        private decimal? _last;
        private decimal? _delta;
        private decimal? _bid;
        private decimal? _ask;
        private decimal? _volume;
        private decimal? _bidSize;
        private decimal? _askSize;
        private decimal? _marketValue;
        private decimal? _timeValue;
        private decimal? _change;
        private decimal? _changePercent;
        private int _transmitQuantity;
        private int _balanceQuantity;
        private int _filledQuantity;
        private string _serviceClientOrderId = string.Empty;
        private IToastNotificationService _toastService;
        private DialogService _dlgService;
        private string _selectedContractSymbol;
        private string? _optionChainId;
        private decimal? _auxiliaryPrice;
        private long? _marketDataUpdateTime;
        private decimal? _high;
        private decimal? _low;
        private decimal? _close;
        private decimal? _lastSize;
        private decimal? _impliedVolatality;

        [JsonPropertyName("orderTranId")]
        public int? OrderTranId
        {
            get => _orderTranId;
            set => SetProperty(ref _orderTranId, value);
        }

        [JsonPropertyName("orderId")]
        public int? OrderId
        {
            get => _orderId;
            set => SetProperty(ref _orderId, value);
        }

        [JsonPropertyName("parentOrderId")]
        public int? ParentOrderId
        {
            get => _parentOrderId;
            set => SetProperty(ref _parentOrderId, value);
        }

        [JsonPropertyName("basketId")]
        public int? BasketId
        {
            get => _basketId;
            set => SetProperty(ref _basketId, value);
        }

        [JsonPropertyName("basketTranId")]
        public int? BasketTranId
        {
            get => _basketTranId;
            set => SetProperty(ref _basketTranId, value);
        }

        [JsonPropertyName("twsOrderId")]
        public int? TwsOrderId
        {
            get => _twsOrderId;
            set => SetProperty(ref _twsOrderId, value);
        }

        [JsonPropertyName("twsParentOrderId")]
        public int? TwsParentOrderId
        {
            get => _twsParentOrderId;
            set => SetProperty(ref _twsParentOrderId, value);
        }

        [JsonPropertyName("version")]
        public int? Version
        {
            get => _version;
            set => SetProperty(ref _version, value);
        }

        [JsonPropertyName("orderStatus")]
        public string? OrderStatus
        {
            get => _orderStatus;
            set => SetProperty(ref _orderStatus, value);
        }

        [JsonIgnore]
        public string ClientOrderId { get; } = Guid.NewGuid().ToString("D");

        [JsonPropertyName("clientOrderId")]
        public string ServiceClientOrderId
        {
            get => _serviceClientOrderId;
            set => SetProperty(ref _serviceClientOrderId, value);
        }


        [JsonPropertyName("clientBasketName")]
        public string? ClientBasketName
        {
            get => _clientBasketName;
            set => SetProperty(ref _clientBasketName, value);
        }

        [ExcelData("Action")]
        [JsonPropertyName("buySell")]
        public string? BuySell
        {
            get => _buySell;
            set => SetProperty(ref _buySell, value);
        }

        [ExcelData("Quantity")]
        [JsonPropertyName("quantity")]
        public int Quantity
        {
            get => _quantity;
            set
            {
                FilledQuantity = value - UnfilledQuantity;
                BalanceQuantity = value - FilledQuantity;
                SetProperty(ref _quantity, value);
            }
        }

        [JsonPropertyName("unfilledQuantity")]
        public int UnfilledQuantity
        {
            get => _unfilledQuantity;
            set
            {
                //Don't calculate if quantity update has not happened. Quantity update will calculate
                if (Quantity > 0)
                {
                    FilledQuantity = Quantity - value;
                    BalanceQuantity = Quantity - FilledQuantity;
                }
                SetProperty(ref _unfilledQuantity, value);
            }
        }

        [JsonIgnore]
        public int FilledQuantity
        {
            get => _filledQuantity;
            set => SetProperty(ref _filledQuantity, value);
        }

        [ExcelData("OrderType")]
        [JsonPropertyName("orderType")]
        public string? OrderType
        {
            get => _orderType;
            set => SetProperty(ref _orderType, value);
        }

        [JsonPropertyName("limitPrice")]
        public decimal? LimitPrice
        {
            get => _limitPrice;
            set => SetProperty(ref _limitPrice, value);
        }

        [JsonIgnore]
        public decimal? AuxiliaryPrice
        {
            get => _auxiliaryPrice;
            set => SetProperty(ref _auxiliaryPrice, value);
        }


        [JsonPropertyName("lastFillPrice")]
        public decimal? LastFillPrice
        {
            get => _lastFillPrice;
            set => SetProperty(ref _lastFillPrice, value);
        }

        [JsonPropertyName("timeInForce")]
        public string? TimeInForce
        {
            get => _timeInForce;
            set => SetProperty(ref _timeInForce, value);
        }

        [JsonPropertyName("account")]
        public string? Account
        {
            get => _account;
            set => SetProperty(ref _account, value);
        }

        [JsonPropertyName("ocaType")]
        public string? OcaType
        {
            get => _ocaType;
            set => SetProperty(ref _ocaType, value);
        }

        [JsonPropertyName("orderAction")]
        public string? OrderAction
        {
            get => _orderAction;
            set => SetProperty(ref _orderAction, value);
        }

        [JsonPropertyName("displaySize")]
        public int? DisplaySize
        {
            get => _displaySize;
            set => SetProperty(ref _displaySize, value);
        }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("blockOrder")]
        public bool BlockOrder
        {
            get => _blockOrder;
            set => SetProperty(ref _blockOrder, value);
        }

        [JsonPropertyName("sweepToFill")]
        public string? SweepToFill
        {
            get => _sweepToFill;
            set => SetProperty(ref _sweepToFill, value);
        }

        [JsonConverter(typeof(UnixTicksDateTimeConverter))]
        [JsonPropertyName("goodAfterTime")]
        public DateTime? GoodAfterTime
        {
            get => _goodAfterTime;
            set => SetProperty(ref _goodAfterTime, value);
        }

        [JsonConverter(typeof(UnixTicksDateTimeConverter))]
        [JsonPropertyName("goodTillDate")]
        public DateTime? GoodTillDate
        {
            get => _goodTillDate;
            set => SetProperty(ref _goodTillDate, value);
        }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("allOrNone")]
        public bool? AllOrNone
        {
            get => _allOrNone;
            set => SetProperty(ref _allOrNone, value);
        }

        [JsonPropertyName("trailStopPrice")]
        public decimal? TrailStopPrice
        {
            get => _trailStopPrice;
            set => SetProperty(ref _trailStopPrice, value);
        }

        [JsonPropertyName("trailingPercent")]
        public decimal? TrailingPercent
        {
            get => _trailingPercent;
            set => SetProperty(ref _trailingPercent, value);
        }

        [JsonPropertyName("openClose")]
        public string? OpenClose
        {
            get => _openClose;
            set => SetProperty(ref _openClose, value);
        }

        [JsonPropertyName("triggerPrice")]
        public decimal? TriggerPrice
        {
            get => _triggerPrice;
            set => SetProperty(ref _triggerPrice, value);
        }

        [JsonPropertyName("twsOrderError")]
        public string? TwsOrderError
        {
            get => _twsOrderError;
            set => SetProperty(ref _twsOrderError, value);
        }

        [JsonPropertyName("twsContractId")]
        public int? TwsContractId
        {
            get => _twsContractId;
            set => SetProperty(ref _twsContractId, value);
        }

        [ExcelData("Symbol")]
        [JsonPropertyName("contractSymbol")]
        public string? ContractSymbol
        {
            get => _contractSymbol;
            set
            {
                if (SetProperty(ref _contractSymbol, value))
                {
                    //Try to resolve symbol
                    if (!string.IsNullOrEmpty(value) && !ResolvedSymbols.SymbolExists(value))
                    {
                        _ = Task.Run(async () => await _staticDs.GetContractDetails(value).ConfigureAwait(false)).Result;
                    }
                    //Unsubscribe first
                    UnSubscribeKafkaStock();
                    //Subscribe if needed
                    if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(ContractSymbol))
                    {
                        var kafkaTopic =
                            KafkaConsumerFactory.GetKafkaTopicForSubscriptionType(
                                KafkaSubscriptionType.StockMarketData, value);
                        SubscribeKafkaStock(kafkaTopic);
                    }
                }
            }
        }

        [JsonPropertyName("contractSecType")]
        public string? ContractSecType
        {
            get => _contractSecType;
            set
            {
                if (SetProperty(ref _contractSecType, value))
                {
                    if (value == BasketConstants.SecTypeStock)
                    {
                        //Reset options related fields
                        OptionChainId = null;
                        ContractPutCall = BasketConstants.PutCallNone;
                        ContractStrikePrice = null;
                        ContractLastTradeDateOrMonth = null;
                    }

                    if (value == BasketConstants.SecTypeOption)
                    {
                        //Reset Stock related fields
                        LimitPrice = null;
                        AuxiliaryPrice = null;
                    }
                }
            }
        }

        [JsonIgnore]
        public DateTime ExpiryDate => ContractLastTradeDateOrMonth == null
            ? new DateTime()
            : DateTime.ParseExact(ContractLastTradeDateOrMonth, "MMddyyyy", CultureInfo.InvariantCulture);

        [JsonPropertyName("contractLastTradeDateOrMonth")]
        public string? ContractLastTradeDateOrMonth
        {
            get => _contractLastTradeDateOrMonth;
            set => SetProperty(ref _contractLastTradeDateOrMonth, value);
        }

        [JsonConverter(typeof(UnixTicksDateTimeConverter))]
        [JsonPropertyName("contractLastTradeDate")]
        public DateTime? ContractLastTradeDate
        {
            get => _contractLastTradeDate;
            set => SetProperty(ref _contractLastTradeDate, value);
        }

        [JsonPropertyName("contractStrikePrice")]
        public decimal? ContractStrikePrice
        {
            get => _contractStrikePrice;
            set => SetProperty(ref _contractStrikePrice, value);
        }

        [JsonPropertyName("contractPutCall")]
        public string? ContractPutCall
        {
            get => _contractPutCall;
            set => SetProperty(ref _contractPutCall, value);
        }

        [JsonPropertyName("contractMultiplier")]
        public decimal? ContractMultiplier
        {
            get => _contractMultiplier;
            set => SetProperty(ref _contractMultiplier, value);
        }

        [JsonPropertyName("contractExchange")]
        public string? ContractExchange
        {
            get => _contractExchange;
            set => SetProperty(ref _contractExchange, value);
        }

        [JsonPropertyName("contractCurrency")]
        public string? ContractCurrency
        {
            get => _contractCurrency;
            set => SetProperty(ref _contractCurrency, value);
        }

        [JsonPropertyName("contractPrimaryExch")]
        public string? ContractPrimaryExch
        {
            get => _contractPrimaryExch;
            set => SetProperty(ref _contractPrimaryExch, value);
        }

        [JsonPropertyName("contractComboLegsDescription")]
        public string? ContractComboLegsDescription
        {
            get => _contractComboLegsDescription;
            set => SetProperty(ref _contractComboLegsDescription, value);
        }

        [JsonPropertyName("twsClient")]
        public string? TwsClient
        {
            get => _twsClient;
            set => SetProperty(ref _twsClient, value);
        }

        [JsonPropertyName("updatedBy")]
        public string? UpdatedBy
        {
            get => _updatedBy;
            set => SetProperty(ref _updatedBy, value);
        }

        [JsonConverter(typeof(UnixTicksDateTimeConverter))]
        [JsonPropertyName("lastUpdateTime")]
        public DateTime? LastUpdateTime
        {
            get => _lastUpdateTime;
            set => SetProperty(ref _lastUpdateTime, value);
        }

        [JsonIgnore]
        public string? OptionChainId
        {
            get => _optionChainId;
            set
            {
                if (SetProperty(ref _optionChainId, value))
                {
                    //Unsubscribe first
                    UnSubscribeKafkaOption();
                    //Subscribe if needed
                    if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(ContractSymbol))
                    {
                        var kafkaTopic =
                            KafkaConsumerFactory.GetKafkaTopicForSubscriptionType(
                                KafkaSubscriptionType.OptionsMarketData, value);
                        SubscribeKafkaOption(kafkaTopic);
                    }
                }
            }
        }

        //Market Data
        [JsonIgnore]
        public decimal? Last
        {
            get => _last;
            set => SetProperty(ref _last, value);
        }

        [JsonIgnore]
        public decimal? Delta
        {
            get => _delta;
            set => SetProperty(ref _delta, value);
        }

        [JsonIgnore]
        public decimal? Bid
        {
            get => _bid;
            set => SetProperty(ref _bid, value);
        }

        [JsonIgnore]
        public decimal? Ask
        {
            get => _ask;
            set => SetProperty(ref _ask, value);
        }

        [JsonIgnore]
        public decimal? Volume
        {
            get => _volume;
            set => SetProperty(ref _volume, value);
        }

        [JsonIgnore]
        public decimal? BidSize
        {
            get => _bidSize;
            set => SetProperty(ref _bidSize, value);
        }

        [JsonIgnore]
        public decimal? AskSize
        {
            get => _askSize;
            set => SetProperty(ref _askSize, value);
        }

        [JsonIgnore]
        public decimal? MarketValue
        {
            get => _marketValue;
            set => SetProperty(ref _marketValue, value);
        }

        [JsonIgnore]
        public decimal? TimeValue
        {
            get => _timeValue;
            set => SetProperty(ref _timeValue, value);
        }

        [JsonIgnore]
        public decimal? Change
        {
            get => _change;
            set => SetProperty(ref _change, value);
        }

        [JsonIgnore]
        public decimal? ChangePercent
        {
            get => _changePercent;
            set => SetProperty(ref _changePercent, value);
        }

        [JsonIgnore]
        public decimal? High
        {
            get => _high;
            set => SetProperty(ref _high, value);
        }

        [JsonIgnore]
        public decimal? Low
        {
            get => _low;
            set => SetProperty(ref _low, value);
        }

        [JsonIgnore]
        public decimal? Close
        {
            get => _close;
            set => SetProperty(ref _close, value);
        }

        [JsonIgnore]
        public decimal? LastSize
        {
            get => _lastSize;
            set => SetProperty(ref _lastSize, value);
        }

        [JsonIgnore]
        public decimal? ImpliedVolatality
        {
            get => _impliedVolatality;
            set => SetProperty(ref _impliedVolatality, value);
        }

        [JsonIgnore]
        public long? MarketDataUpdateTime
        {
            get => _marketDataUpdateTime;
            set => SetProperty(ref _marketDataUpdateTime, value);
        }

        [JsonIgnore]
        public bool IsTransmitDisabled
        {
            get => _isTransmitDisabled;
            set => SetProperty(ref _isTransmitDisabled, value);
        }

        [JsonIgnore]
        public bool IsCancelDisabled
        {
            get => _isCancelDisabled;
            set => SetProperty(ref _isCancelDisabled, value);
        }

        [JsonIgnore]
        public int TransmitQuantity
        {
            get => _transmitQuantity;
            set => SetProperty(ref _transmitQuantity, value);
        }

        [JsonIgnore]
        public int BalanceQuantity
        {
            get => _balanceQuantity;
            set => SetProperty(ref _balanceQuantity, value);
        }

        [JsonIgnore]
        public string TransmitButtonCaption { get; set; } = "T";
        [JsonIgnore]
        public string CancelButtonCaption { get; set; } = "C";

        [JsonIgnore]
        public ObservableCollection<string> OrderTypes { get; private set; } = [];

        [JsonIgnore]
        public string SelectedContractSymbol
        {
            get => _selectedContractSymbol;
            set => SetProperty(ref _selectedContractSymbol, value);
        }

        public OrderViewModel()
        {
            WeakReferenceMessenger.Default.Register<MarketDataUpdateTickEvent>(this, MarketDataTickHandler);
            foreach (var orderType in StaticDataStore.ServiceEnums.OrderType)
            {
                OrderTypes.Add(orderType);
            }
        }
        private void MarketDataTickHandler(object recipient, MarketDataUpdateTickEvent message)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            try
            {
                if (ContractSecType == BasketConstants.SecTypeStock && !string.IsNullOrEmpty(ContractSymbol) &&
        ResolvedSymbols.SymbolExists(ContractSymbol))
                {
                    var marketData = MarketDataStore.GetData(ContractSymbol);
                    if (marketData is { LastUpdateTime: not null, CacheKey: not null } && (MarketDataUpdateTime == null || MarketDataUpdateTime <= marketData.LastUpdateTime))
                    {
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
                        MarketDataUpdateTime = marketData.LastUpdateTime;

                        //UpdateStockMarketData(marketData);
                    }
                }
                if (ContractSecType == BasketConstants.SecTypeOption && !string.IsNullOrEmpty(ContractSymbol) &&
                    !string.IsNullOrEmpty(OptionChainId))
                {
                    var marketData = MarketDataStore.GetData(OptionChainId);
                    if (marketData is { LastUpdateTime: not null, CacheKey: not null } && (MarketDataUpdateTime == null || MarketDataUpdateTime <= marketData.LastUpdateTime))
                    {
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
                        MarketDataUpdateTime = marketData.LastUpdateTime;

                        //UpdateMarketOptionData(marketData);
                    }
                }

            }
            finally
            {
                stopwatch.Stop();
                _logger.LogInformation($"Market Data update executed in {stopwatch.ElapsedMilliseconds} ms.");
            }
        }
        public void MarketDataTickHandler()
        {
            if (ContractSecType == BasketConstants.SecTypeStock && !string.IsNullOrEmpty(ContractSymbol) &&
                ResolvedSymbols.SymbolExists(ContractSymbol))
            {
                var marketData = MarketDataStore.GetData(ContractSymbol);
                if (marketData is { LastUpdateTime: not null, CacheKey: not null } && (MarketDataUpdateTime == null || MarketDataUpdateTime <= marketData.LastUpdateTime))
                {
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
                    MarketDataUpdateTime = marketData.LastUpdateTime;
                }
            }
            if (ContractSecType == BasketConstants.SecTypeOption && !string.IsNullOrEmpty(ContractSymbol) &&
                !string.IsNullOrEmpty(OptionChainId))
            {
                var marketData = MarketDataStore.GetData(OptionChainId);
                if (marketData is { LastUpdateTime: not null, CacheKey: not null } && (MarketDataUpdateTime == null || MarketDataUpdateTime <= marketData.LastUpdateTime))
                {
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
                    MarketDataUpdateTime = marketData.LastUpdateTime;
                }
            }
        }

        public void Init(DialogService dlgService, IToastNotificationService toastService)
        {
            _dlgService = dlgService;
            _toastService = toastService;
        }

        public override void Dispose()
        {
            WeakReferenceMessenger.Default.UnregisterAll(this);
            UnSubscribeKafkaStock();
            UnSubscribeKafkaOption();
            _kafkaConnector.ClearTopicsForComponent(ClientOrderId);
            base.Dispose();
        }

        private void UnSubscribeKafkaStock()
        {
            lock (_syncLock)
            {
                if (_currentSubscription == KafkaSubscriptionType.StockMarketData &&
                    !string.IsNullOrEmpty(_currentSymbolSubscribed))
                {
                    _kafkaConnector.UnSubscribeFromTopic(_currentSymbolSubscribed, ClientOrderId);
                    _currentSubscription = KafkaSubscriptionType.None;
                    _currentSymbolSubscribed = null;
                }
            }
        }
        private void UnSubscribeKafkaOption()
        {
            lock (_syncLock)
            {
                if (_currentSubscription == KafkaSubscriptionType.OptionsMarketData &&
                    !string.IsNullOrEmpty(_currentSymbolSubscribed))
                {
                    _kafkaConnector.UnSubscribeFromTopic(_currentSymbolSubscribed, ClientOrderId);
                    _currentSubscription = KafkaSubscriptionType.None;
                    _currentSymbolSubscribed = null;
                }
            }
        }

        private void SubscribeKafkaStock(string symbol)
        {
            lock (_syncLock)
            {
                //Clear current subscriptions
                UnSubscribeKafkaStock();
                UnSubscribeKafkaOption();
                _kafkaConnector.SubscribeToTopic(KafkaSubscriptionType.StockMarketData, symbol,
                    ClientOrderId);
                _currentSubscription = KafkaSubscriptionType.StockMarketData;
                _currentSymbolSubscribed = symbol;
            }
        }
        private void SubscribeKafkaOption(string symbol)
        {
            lock (_syncLock)
            {
                //Clear current subscriptions
                UnSubscribeKafkaStock();
                UnSubscribeKafkaOption();
                _kafkaConnector.SubscribeToTopic(KafkaSubscriptionType.OptionsMarketData, symbol,
                    ClientOrderId);
                _currentSubscription = KafkaSubscriptionType.OptionsMarketData;
                _currentSymbolSubscribed = symbol;
            }
        }

        private void ClearMarketDataFields()
        {
            Volume = null;
            Last = null;
            High = null;
            Low = null;
            Close = null;
            Bid = null;
            Ask = null;
            BidSize = null;
            AskSize = null;
            LastSize = null;
            Delta = null;
            ImpliedVolatality = null;
            TimeValue = null;
            Change = null;
            ChangePercent = null;
            MarketDataUpdateTime = null;
        }



        public string GetKey()
        {
            return ClientOrderId;
        }

        public override ValidationResult Validate()
        {
            return _validator.Validate(this);
        }

        public void UpdateStockMarketData((string? CacheOperation, string? CacheType, string? CacheKey, decimal? Strike, string? Expiration, string? PutCall, long? Volume, decimal? Last, decimal? High, decimal? Low, decimal? Close, decimal? Bid, decimal? Ask, long? BidSize, long? AskSize, long? LastSize, decimal? Delta, decimal? ImpliedVolatality, decimal? TimeValue, decimal? Change, decimal? ChangePercent, long? LastUpdateTime) marketData)
        {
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
            MarketDataUpdateTime = marketData.LastUpdateTime;
        }

        public void UpdateMarketOptionData((string? CacheOperation, string? CacheType, string? CacheKey, decimal? Strike, string? Expiration, string? PutCall, long? Volume, decimal? Last, decimal? High, decimal? Low, decimal? Close, decimal? Bid, decimal? Ask, long? BidSize, long? AskSize, long? LastSize, decimal? Delta, decimal? ImpliedVolatality, decimal? TimeValue, decimal? Change, decimal? ChangePercent, long? LastUpdateTime) marketData)
        {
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
            MarketDataUpdateTime = marketData.LastUpdateTime;
        }
    }
}
