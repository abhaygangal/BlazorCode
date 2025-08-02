using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Common.Interfaces;
using IKafkaConsumer = Strxr.Trader.Blazor.Components.Services.Kafka.IKafkaConsumer;
using KafkaConsumerFactory = Strxr.Trader.Blazor.Components.Services.Kafka.KafkaConsumerFactory;
using KafkaSubscriptionType = Strxr.Trader.Blazor.Components.Services.Kafka.KafkaSubscriptionType;

namespace Strxr.Trader.Blazor.Components.Services.Kafka
{
    public class KafkaConnectionManager(IServicesHelper serviceHelper, TradingService tradeService, IApplicationState appState)
    {
        private readonly ILogger<KafkaConnectionManager> _logger = serviceHelper.LoggerFactory.CreateLogger<KafkaConnectionManager>();
        private readonly TradingService _tradeService = tradeService;
        private readonly IApplicationState _appState = appState;

        private readonly object _syncLock = new();
        //Real time Bars
        private readonly Dictionary<string, IKafkaConsumer> _topicToConsumerMap = [];
        private readonly Dictionary<string, HashSet<string>> _topicToComponentMap = [];


        public void SubscribeToTopic(KafkaSubscriptionType subscriptionType, string kafkaTopic, string componentId)
        {
            lock (_syncLock)
            {
                if (!_topicToConsumerMap.ContainsKey(kafkaTopic))
                {
                    var consumer = KafkaConsumerFactory.CreateKafkaConsumer(subscriptionType, kafkaTopic);
                    //Update dictionary
                    _topicToConsumerMap.Add(consumer.Topic, consumer);
                    //Update component map
                    _topicToComponentMap.Add(consumer.Topic, [componentId]);
                    //Start the consumer
                    consumer.Start();
                    _logger.LogInformation($"{consumer.Topic} subscription was started for component {componentId}");
                }
                else
                {
                    //Consumer already exists, just add component Id to map
                    _topicToComponentMap[kafkaTopic].Add(componentId);
                }
                _logger.LogInformation($"Component Id {componentId} was added to real time bars subscription list for kafkaTopic {kafkaTopic}");
            }
        }

        public void UnSubscribeFromTopic(string kafkaTopic, string componentId)
        {
            lock (_syncLock)
            {
                if (!_topicToConsumerMap.ContainsKey(kafkaTopic))
                {
                    _logger.LogWarning($"Kafka Consumer for {kafkaTopic} was not found");
                    return;
                }

                if (!_topicToComponentMap.ContainsKey(kafkaTopic))
                {
                    _logger.LogWarning($"Cannot unsubscribe. Component Id {componentId} is not subscribed to Kafka Consumer for {kafkaTopic}");
                    return;
                }
                _topicToComponentMap[kafkaTopic].Remove(componentId);
                //Check if someone is subscribing to this kafkaTopic
                if (_topicToComponentMap[kafkaTopic].Count == 0)
                {
                    //No one is listening. Stop and remove the consumer.
                    _topicToConsumerMap[kafkaTopic].Stop();
                    _topicToConsumerMap[kafkaTopic].DisposeConsumer();
                    _topicToConsumerMap.Remove(kafkaTopic);
                    _topicToComponentMap.Remove(kafkaTopic);
                    _logger.LogInformation($"Consumer was stopped and disposed for kafkaTopic {kafkaTopic}");
                }
                _logger.LogInformation($"Component Id {componentId} was removed from subscription list for kafkaTopic {kafkaTopic}");
            }
        }


        public void ClearAllSubscriptions()
        {
            lock (_syncLock)
            {
                foreach (var key in _topicToConsumerMap.Keys)
                {
                    _topicToConsumerMap[key].Stop();
                    _topicToConsumerMap[key].DisposeConsumer();
                }
                _topicToConsumerMap.Clear();
                _topicToComponentMap.Clear();
            }
        }

        public void ClearTopicsForComponent(string componentId)
        {
            lock (_syncLock)
            {
                var kafkaTopics = _topicToComponentMap.Keys.Where(key => _topicToComponentMap[key].Contains(componentId))
                    .ToList();
                //Get symbols to which component has subscribed
                //Unsubscribe all subscriptions
                foreach (var kafkaTopic in kafkaTopics)
                {
                    UnSubscribeFromTopic(kafkaTopic, componentId);
                }
            }
        }
    }
}
