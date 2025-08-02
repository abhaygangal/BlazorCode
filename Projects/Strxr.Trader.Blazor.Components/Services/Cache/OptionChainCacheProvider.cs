using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Blazor.DateEdit.Internal;
using DevExpress.ClipboardSource.SpreadsheetML;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Strxr.Trader.Blazor.Components.ViewModels.Trading;
using Strxr.Trader.Common;
using Strxr.Trader.Common.Collections;
using Strxr.Trader.Common.EventAggregator;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.Trackable;
using KafkaSubscriptionType = Strxr.Trader.Blazor.Components.Services.Kafka.KafkaSubscriptionType;

namespace Strxr.Trader.Blazor.Components.Services.Cache
{
    internal interface IOptionChainCacheProvider<T> where T : IKeyProvider, ICacheData, ITrackable
    {
        ObservableDictionaryCollection<T> CacheData { get; }
        Task GetAndSubscribe();
        void Dispose();
    }

    internal class OptionChainCacheProvider : CacheDataProvider<OptionChainViewModel, OptionChainsForSymbolEvent>, IOptionChainCacheProvider<OptionChainViewModel>
    {
        private readonly ILogger<OptionChainCacheProvider> _logger =
            CommonStaticHelper.ServicesHelper.LoggerFactory.CreateLogger<OptionChainCacheProvider>();
        public OptionChainCacheProvider(string topicKey) : base(topicKey)
        {
        }

        public override KafkaSubscriptionType SubscriptionType => KafkaSubscriptionType.OptionChainsForSymbol;
        public override string ServiceUrl => Endpoints.RequestOptionsMarketDataEp;

        protected override void PopulateDataFromTokens(string[] tokens, OptionChainViewModel vm)
        {
            try
            {
                vm.CacheOperation = tokens[AppConstants.CacheOperationIndex];
                vm.OptionsKey = tokens[AppConstants.CacheKeyIndex];
                vm.Volume = string.IsNullOrEmpty(tokens[AppConstants.VolumeIndex])
                        ? null
                        : long.Parse(tokens[AppConstants.VolumeIndex]);
                vm.Last = string.IsNullOrEmpty(tokens[AppConstants.LastIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.LastIndex]);
                vm.High = string.IsNullOrEmpty(tokens[AppConstants.HighIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.HighIndex]);
                vm.Low = string.IsNullOrEmpty(tokens[AppConstants.LowIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.LowIndex]);
                vm.Close = string.IsNullOrEmpty(tokens[AppConstants.CloseIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.CloseIndex]);
                vm.Bid = string.IsNullOrEmpty(tokens[AppConstants.BidIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.BidIndex]);
                vm.Ask = string.IsNullOrEmpty(tokens[AppConstants.AskIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.AskIndex]);
                vm.BidSize = string.IsNullOrEmpty(tokens[AppConstants.BidSizeIndex])
                        ? null
                        : long.Parse(tokens[AppConstants.BidSizeIndex]);
                vm.AskSize = string.IsNullOrEmpty(tokens[AppConstants.AskSizeIndex])
                        ? null
                        : long.Parse(tokens[AppConstants.AskSizeIndex]);
                vm.LastSize = string.IsNullOrEmpty(tokens[AppConstants.LastSizeIndex])
                        ? null
                        : long.Parse(tokens[AppConstants.LastSizeIndex]);
                vm.Delta = string.IsNullOrEmpty(tokens[AppConstants.DeltaIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.DeltaIndex]);
                vm.ImpliedVolatality = string.IsNullOrEmpty(tokens[AppConstants.ImpliedVolatalityIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.ImpliedVolatalityIndex]);
                vm.TimeValue = string.IsNullOrEmpty(tokens[AppConstants.TimeValueIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.TimeValueIndex]);
                vm.Change = string.IsNullOrEmpty(tokens[AppConstants.ChangeIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.ChangeIndex]);
                vm.ChangePercent = string.IsNullOrEmpty(tokens[AppConstants.ChangePercentIndex])
                        ? null
                        : decimal.Parse(tokens[AppConstants.ChangePercentIndex]);
                vm.LastUpdateTime = string.IsNullOrEmpty(tokens[AppConstants.LastUpdateTimeIndex])
                        ? null
                        : long.Parse(tokens[AppConstants.LastUpdateTimeIndex]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error while populating data from tokens");
            }
        }

        protected override void PopulateServiceParams()
        {
            ServiceParams.Add(Endpoints.SymbolQueryParam, TopicKey);
        }
    }
}
