using CommunityToolkit.Mvvm.Messaging;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Services.Cache.DataStore;
using Strxr.Trader.Common.EventAggregator;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Services.Kafka
{
    public class StockMarketDataConsumer : KafkaConsumer
    {
        private readonly ILogger<StockMarketDataConsumer> _logger;

        protected override void ProcessMessage(ConsumeResult<Ignore, string> result)
        {
            _logger.LogInformation(result.Message.Value);
            if (!string.IsNullOrEmpty(result.Message.Value))
            {
                var marketDataTuple = MarketDataHelper.GetTupleFromString(result.Message.Value);
                MarketDataStore.SetData(marketDataTuple.CacheKey, marketDataTuple);
            }
            _logger.LogInformation("Data Parsed");
        }

        public StockMarketDataConsumer(string topic, IServicesHelper serviceHelper, IApplicationState appState) : base(topic, serviceHelper, appState)
        {
            _logger = serviceHelper.LoggerFactory.CreateLogger<StockMarketDataConsumer>();
        }
    }
}
