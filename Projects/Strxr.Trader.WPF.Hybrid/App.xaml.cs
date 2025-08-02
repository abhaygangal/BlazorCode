using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DevExpress.Blazor;
using Strxr.Trader.Common;
using Microsoft.Extensions.Options;
using Strxr.Trader.Common.Interfaces;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json.Serialization;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Blazor.Components.ViewModels;
using Strxr.Trader.Common.Trackable;
using Strxr.Trader.Blazor.Components.Services.Kafka;

namespace Strxr.Trader.WPF.Hybrid
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private readonly IHost _host;
        private IServiceCollection _appServices;
        private readonly ILogger<App> _logger;
        private readonly TradingService _tradeService;
        private readonly KafkaConnectionManager _kafkaConnectionManager;


        public App()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("ApiConfig.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            IConfigurationRoot configuration = builder.Build();

            _host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration(configBuilder => configBuilder.AddConfiguration(configuration))
                .ConfigureServices((hostContext, services) =>
                {
                    _appServices = services;
                    services.AddWpfBlazorWebView();
                    services.AddBlazorWebViewDeveloperTools();
                    services.Configure<AppSettings>(configuration.GetSection("ApplicationSettings"));
                    services.Configure<ApiConfig>(configuration.GetSection("ApiConfig"));
                    services.AddDevExpressBlazor(configure =>
                    {
                        configure.BootstrapVersion = BootstrapVersion.v5;
                        configure.SizeMode = DevExpress.Blazor.SizeMode.Medium;
                    });
                }).ConfigureLogging((hostBuilderContext, loggingBuilder) =>
                {
                    loggingBuilder.ClearProviders();
                    loggingBuilder.AddLog4Net(); // Add log4net to the logging providers
                })
                .AddGeneralServices()
                .Build();

            //We are done with our registrations. We should update the service provider to make sure it has all registrations.
            var serviceHelper = _host.Services.GetRequiredService<IServicesHelper>();
            serviceHelper.UpdateServiceProvider();

            //Perform attributes registration
            AttributesHelper.PopulatePropInfoMapForAttributes<JsonPropertyNameAttribute, StrxrViewModelBase>();
            AttributesHelper.PopulatePropInfoMapForAttributes<TrackAttribute, StrxrViewModelBase>();
            var loggerFactory = _host.Services.GetRequiredService<ILoggerFactory>();
            _logger = loggerFactory.CreateLogger<App>();
            _logger.LogInformation("Host Configuration Complete");
            _tradeService = serviceHelper.ServiceProvider.GetRequiredService<TradingService>();
            _kafkaConnectionManager = serviceHelper.ServiceProvider.GetRequiredService<KafkaConnectionManager>();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();
            Current.DispatcherUnhandledException += OnDispatcherUnhandledException;

            // Get the MainWindow from the DI container
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show(); // Show the main window

            base.OnStartup(e);
        }

        private void OnDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            _logger.LogError( e.Exception, "Unhandled Exception in WPF Host");
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            _kafkaConnectionManager.ClearAllSubscriptions();
            await _tradeService.DisConnectFromTws();
            await _host.StopAsync();

            base.OnExit(e);
            Current.DispatcherUnhandledException -= OnDispatcherUnhandledException;
        }
    }

}
