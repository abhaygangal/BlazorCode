using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Services.Kafka
{
    public class OptionChainsForSymbolConsumer : KafkaConsumer
    {
        private readonly ILogger<OptionChainsForSymbolConsumer> _logger;
        public OptionChainsForSymbolConsumer(string topic, IServicesHelper serviceHelper, IApplicationState appState) : base(topic, serviceHelper, appState)
        {
            _logger = serviceHelper.LoggerFactory.CreateLogger<OptionChainsForSymbolConsumer>();
        }

        protected override void ProcessMessage(ConsumeResult<Ignore, string> result)
        {
            _logger.LogInformation(result.Message.Value);
            //WeakReferenceMessenger.Default.Send(new OptionChainsForSymbolEvent()
            //{
            //    SenderId = null,
            //    Category = Topic,
            //    PublishDateTime = DateTime.Now,
            //    EventData = result.Message.Value
            //}, Topic);
        }
    }
}
