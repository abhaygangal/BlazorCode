using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Services.Kafka
{
    public interface IKafkaConsumer
    {
        string Topic { get; }
        bool HasStarted { get; }
        bool ConsumerDisposed { get; }
        void Start();
        void Stop();
        void DisposeConsumer();
    }

    public abstract class KafkaConsumer : IKafkaConsumer
    {
        private readonly object _syncLock = new();
        private readonly ILogger<KafkaConsumer> _logger;
        private readonly IConsumer<Ignore, string> _consumer;
        public string Topic { get; }
        public bool HasStarted { get; private set; }
        public bool ConsumerDisposed { get; private set; }
        private CancellationTokenSource? _cancellationTokenSource;
        private Task? _consumingTask;

        public KafkaConsumer(string topic, IServicesHelper serviceHelper, IApplicationState appState)
        {
            _logger = serviceHelper.LoggerFactory.CreateLogger<KafkaConsumer>();
            Topic = topic;

            var config = new ConsumerConfig
            {
                BootstrapServers = appState.KafkaBootstrapServer,
                GroupId = "abhayg",
                AutoOffsetReset = AutoOffsetReset.Latest,
                SecurityProtocol = SecurityProtocol.SaslSsl,
                SaslMechanism = SaslMechanism.ScramSha512,
                SaslUsername = appState.KafkaUser,
                SaslPassword = appState.KafkaPassword
            };

            _consumer = new ConsumerBuilder<Ignore, string>(config)
                .SetErrorHandler(OnError)
                .Build();
        }

        private void OnError(IConsumer<Ignore, string> consumer, Error error)
        {
            _logger.LogError($"Kafka consumer for topic: {Topic} has reported an error \r\n{error}.");
        }

        public void Start()
        {
            lock (_syncLock)
            {
                if (HasStarted || ConsumerDisposed)
                {
                    return;
                }
                _cancellationTokenSource = new CancellationTokenSource();
                _consumingTask = Task.Run(() => ConsumeMessages(_cancellationTokenSource.Token));
                HasStarted = true;
                _logger.LogInformation($"Kafka consumer for topic: {Topic} started.");
            }
        }

        public void Stop()
        {
            lock (_syncLock)
            {
                if (!HasStarted || ConsumerDisposed)
                {
                    return;
                }
                _cancellationTokenSource.Cancel();
                _consumingTask.Wait();
                HasStarted = false;
                _logger.LogInformation($"Kafka consumer for topic: {Topic} stopped.");
            }
        }

        private void ConsumeMessages(CancellationToken stoppingToken)
        {
            try
            {
                _consumer.Subscribe(Topic);

                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = _consumer.Consume(stoppingToken);
                    ProcessMessage(result);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation($"Cancellation token invoked for topic: {Topic}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred in Kafka consumer for topic: {Topic}.");
            }
            finally
            {
                _consumer.Close();
            }
        }

        protected abstract void ProcessMessage(ConsumeResult<Ignore, string> result);

        public void DisposeConsumer()
        {
            if (HasStarted)
            {
                Stop();
            }
            _consumer.Dispose();
            ConsumerDisposed = true;
        }
    }
}
