using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Common;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Services.Kafka
{
    public enum KafkaSubscriptionType
    {
        None,
        StockMarketData,
        OptionsMarketData,
        OptionChainsForSymbol
    }

    public static class KafkaConsumerFactory
    {
        private const string StockMarketDataTopicPrefix = "MarketDataStock";
        private const string OptionMarketDataTopicPrefix = "MarketDataOptions";
        private static ILogger<Global> _logger = CommonStaticHelper.ApplicationState.GlobalLogger;
        private static readonly HashSet<string> RequestedOptionChainSymbols = [];
        private static readonly ITradingService TradeService = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<ITradingService>();

        public static IKafkaConsumer CreateKafkaConsumer(KafkaSubscriptionType subscriptionType, string kafkaTopic)
        {
            var parameterForSubscriptionRequest = GetParameterForSubscriptionRequest(subscriptionType, kafkaTopic);
            switch (subscriptionType)
            {
                case KafkaSubscriptionType.StockMarketData:
                {
                    _ = Task.Run(async () => await TradeService.RequestStockMarketData(parameterForSubscriptionRequest)).Result;
                    return new StockMarketDataConsumer(kafkaTopic, CommonStaticHelper.ServicesHelper,
                        CommonStaticHelper.ApplicationState);
                }
                case KafkaSubscriptionType.OptionsMarketData:
                {
                    //If the symbol was requested before. Don't do it again.
                    if (!RequestedOptionChainSymbols.Contains(parameterForSubscriptionRequest))
                    {
                        var response = Task.Run(async () =>
                            await TradeService.RequestStockMarketData(parameterForSubscriptionRequest)).Result;
                        //On success, update the symbols map
                        if (response.ResponseStatus == ResponseModelStatus.Success)
                        {
                            RequestedOptionChainSymbols.Add(parameterForSubscriptionRequest);
                        }
                    }
                    return new OptionChainMarketDataConsumer(kafkaTopic, CommonStaticHelper.ServicesHelper,
                        CommonStaticHelper.ApplicationState);
                }
                case KafkaSubscriptionType.OptionChainsForSymbol:
                {
                    _ = Task.Run(async () => await TradeService.RequestStockMarketData(parameterForSubscriptionRequest)).Result;
                    return new OptionChainsForSymbolConsumer(kafkaTopic, CommonStaticHelper.ServicesHelper,
                        CommonStaticHelper.ApplicationState);
                }
                default:
                    throw new ArgumentOutOfRangeException(nameof(subscriptionType), subscriptionType, null);
            }

        }

        public static string GetKafkaTopicForSubscriptionType(KafkaSubscriptionType subscriptionType, string topicKey)
        {
            return subscriptionType switch
            {
                KafkaSubscriptionType.StockMarketData => $"{StockMarketDataTopicPrefix}_{topicKey}",
                KafkaSubscriptionType.OptionsMarketData => $"{OptionMarketDataTopicPrefix}_{topicKey}",
                KafkaSubscriptionType.OptionChainsForSymbol => $"{OptionMarketDataTopicPrefix}_{topicKey}",
                _ => throw new ArgumentOutOfRangeException(nameof(subscriptionType), subscriptionType, null)
            };
        }

        public static string GetParameterForSubscriptionRequest(KafkaSubscriptionType subscriptionType, string kafkaTopic)
        {
            var topicParts = kafkaTopic.Split('_');
            switch (subscriptionType)
            {
                case KafkaSubscriptionType.StockMarketData:
                {
                    return topicParts[1];
                }
                case KafkaSubscriptionType.OptionsMarketData:
                {
                    return topicParts[2];
                }
                case KafkaSubscriptionType.OptionChainsForSymbol:
                {
                    return topicParts[1];
                }
                default:
                    throw new ArgumentOutOfRangeException(nameof(subscriptionType), subscriptionType, null);
            }
        }

    }
}
