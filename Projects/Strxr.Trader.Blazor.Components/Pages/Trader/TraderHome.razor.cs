using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.AspNetCore.Components;
using StackExchange.Redis;
using Strxr.Trader.Blazor.Components.Components.Dialogs;
using Strxr.Trader.Blazor.Components.Components.Trading;
using Strxr.Trader.Blazor.Components.Services.Kafka;
using Strxr.Trader.Blazor.Components.Services.StaticData;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Blazor.Components.ViewModels.Trading;
using Strxr.Trader.Common.EventAggregator;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Pages.Trader
{
    public partial class TraderHome : StrxrBaseComponent
    {
        private MultiLineParagraph mlp;
        private string[] messageLines = new[]{"Abhay 1"};
        private DialogService dlgService;
        private OptionChainsViewer<OptionChainViewModel> optChainViewer;

        [Inject]
        private IServicesHelper _serviceHelper { get; set; }

        [Inject]
        private TradingService tsvc { get; set; }

        [Inject]
        private StaticDataService staticDataSvc { get; set; }

        [Inject]
        private KafkaConnectionManager kcm { get; set; }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                messageLines = new[] { "Changed", "From", "Message", "Line" }; 

            }
            return Task.CompletedTask;
        }


        private async void RedisTest()
        {
            try
            {
                //string connectionString = "strxr-cache-dev-y9ggvm.serverless.use1.cache.amazonaws.com:6380,user=strxr-cache-admin-user-dev,password=RdisChestRXRDv%28,ssl=True,abortConnect=False";

                //string connectionString = "RdisChestRXRDv$39@strxr-cache-dev-y9ggvm.serverless.use1.cache.amazonaws.com:6379,ssl=True,abortConnect=True";
                ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(new ConfigurationOptions
                {
                    AbortOnConnectFail = true,
                    Ssl = true,
                    ConnectRetry = 3,
                    ConnectTimeout = 5000,
                    SyncTimeout = 5000,
                    DefaultDatabase = 0,
                    SslHost = "redis.configuration.endpoint",
                    EndPoints = { new DnsEndPoint("strxr-cache-dev-y9ggvm.serverless.use1.cache.amazonaws.com", 6379) },
                    Password = "RdisChestRXRDv%28"
                });

                //ConnectionMultiplexer redis = ConnectionMultiplexer.ConnectAsync(connectionString).Result;
                ISubscriber subscriber = redis.GetSubscriber();

                // Subscribe to a channel
                await subscriber.SubscribeAsync("MarketDataStock_AAPL", (channel, message) =>
                {
                    Console.WriteLine($"Received message: {message}");
                });

            }
            catch (Exception ex)
            {
                
            }        }
    }
}
