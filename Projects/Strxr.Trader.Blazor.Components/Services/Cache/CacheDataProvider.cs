using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Services.StaticData;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Common.Collections;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Common.EventAggregator;
using DevExpress.ClipboardSource.SpreadsheetML;
using Strxr.Trader.Blazor.Components.ViewModels.Trading;
using Strxr.Trader.Common.Trackable;
using DevExpress.Blazor.Internal.TreeListData;
using KafkaConsumerFactory = Strxr.Trader.Blazor.Components.Services.Kafka.KafkaConsumerFactory;
using KafkaSubscriptionType = Strxr.Trader.Blazor.Components.Services.Kafka.KafkaSubscriptionType;
using Strxr.Trader.Blazor.Components.Services.Kafka;

namespace Strxr.Trader.Blazor.Components.Services.Cache
{
    public abstract class CacheDataProvider<T, TKafkaEventType> : IDisposable where T : IKeyProvider, ICacheData, ITrackable, new()
        where TKafkaEventType : AppEvent<string>
    {
        private readonly ILogger<CacheDataProvider<T, TKafkaEventType>> _logger =
            CommonStaticHelper.ServicesHelper.LoggerFactory.CreateLogger<CacheDataProvider<T, TKafkaEventType>>();

        private readonly TradingService _tradingService =
            CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<TradingService>();

        private readonly KafkaConnectionManager _kafkaConnector =
            CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<KafkaConnectionManager>();

        protected readonly object SyncLock = new();
        private readonly Queue<string> _updatesQueue = [];
        private bool _isInitialDataFetched = false;
        private string _kafkaTopic;
        protected readonly string TopicKey;
        private readonly string _instanceId = Guid.NewGuid().ToString("D");
        protected Dictionary<string, string> ServiceParams = [];

        // Event to notify about new data received from subscription

        public abstract KafkaSubscriptionType SubscriptionType { get; }
        public abstract string ServiceUrl { get; }

        public ObservableDictionaryCollection<T> CacheData { get; } = [];

        protected CacheDataProvider(string topicKey)
        {
            TopicKey = topicKey;
        }

        public async Task GetAndSubscribe()
        {
            StartSubscription();
            await FetchInitialDataAsync();
        }

        private void StartSubscription()
        {
            _kafkaTopic = KafkaConsumerFactory.GetKafkaTopicForSubscriptionType(SubscriptionType, TopicKey);
            WeakReferenceMessenger.Default.Register<TKafkaEventType, string>(this, _kafkaTopic,
                CacheDataHandler);
            _kafkaConnector.SubscribeToTopic(SubscriptionType, _kafkaTopic, _instanceId);

        }

        private void CacheDataHandler(object recipient, TKafkaEventType message)
        {
            lock (SyncLock)
            {
                if (string.IsNullOrEmpty(message.EventData)) throw new InvalidOperationException("Kafka message value cannot be null"); 
                if (_isInitialDataFetched)
                {
                    // Apply data directly if initial data fetch is complete
                    ApplyUpdate(message.EventData);
                    //_logger.LogInformation($"Writing to queue {message.EventData}");
                }
                else
                {
                    // Queue the data if initial data fetch is still in progress
                    _updatesQueue.Enqueue(message.EventData);
                    //_logger.LogInformation($"Updating collection {message.EventData}");
                }
            }
        }

        protected abstract void PopulateDataFromTokens(string[] tokens, T vm);
        protected abstract void PopulateServiceParams();
        protected void ApplyUpdate(string messageData)
        {
            lock (SyncLock)
            {
                try
                {
                    var tokens = messageData.Split('|');
                    var cacheOperation = tokens[AppConstants.CacheOperationIndex];
                    long? lastUpdateTime = string.IsNullOrEmpty(tokens[AppConstants.LastUpdateTimeIndex])
                        ? null
                        : long.Parse(tokens[AppConstants.LastUpdateTimeIndex]);
                    var cacheKey = tokens[AppConstants.CacheKeyIndex];


                    if (string.IsNullOrEmpty(cacheOperation))
                        throw new ArgumentNullException(nameof(cacheOperation));
                    if (cacheOperation == AppConstants.CacheOperationAdd ||
                        cacheOperation == AppConstants.CacheOperationUpdate)
                    {
                        CacheData.TryGetIndex(cacheKey, out var insertUpdateAt);
                        if (insertUpdateAt == -1)
                        {
                            T vm = new();
                            PopulateDataFromTokens(tokens, vm);
                            CacheData.Add(vm);
                        }
                        else
                        {
                            T vm = CacheData[insertUpdateAt];
                            PopulateDataFromTokens(tokens, vm);
                        }
                    }

                    if (cacheOperation == AppConstants.CacheOperationDelete)
                    {
                        CacheData.TryGetIndex(cacheKey, out var deleteAt);
                        if (deleteAt == -1)
                        {
                            _logger.LogError($"Not able to find {cacheKey} in present data. Was supposed to remove this item");
                        }
                        else
                        {
                            CacheData.RemoveAt(deleteAt);
                        }
                    }

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error while applying data from kafka message {messageData}");
                }
            }
        }

        protected async Task FetchInitialDataAsync()
        {
            PopulateServiceParams();
            ResponseModel<Dictionary<string, T>?> cacheServiceResponse = await _tradingService.GetCacheData<T>(ServiceUrl, ServiceParams);
            if (cacheServiceResponse.ResponseStatus == ResponseModelStatus.Success &&
                cacheServiceResponse.Response != null)
            {
                lock (SyncLock)
                {
                    _isInitialDataFetched = true;

                    // Process queued updates
                    while (_updatesQueue.TryDequeue(out var update))
                    {
                        ApplyUpdate(update);
                    }

                    _logger.LogInformation("Cache data provider has synced up with real time updates.");
                }
            }
        }

        public void Dispose()
        {
            _kafkaConnector.UnSubscribeFromTopic(_kafkaTopic, _instanceId);
            WeakReferenceMessenger.Default.Unregister<TKafkaEventType, string>(this, _kafkaTopic);
            CacheData.Clear();
        }
    }

}
