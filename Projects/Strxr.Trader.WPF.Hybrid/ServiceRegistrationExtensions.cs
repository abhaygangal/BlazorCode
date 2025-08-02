using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Strxr.Trader.Common;
using Strxr.Trader.Common.Interfaces;
using Microsoft.Extensions.Options;
using Strxr.Trader.Common.ExcelServices;
using Strxr.Trader.Common.Interfaces.Navigation;
using Strxr.Trader.Common.Interfaces.Routing;
using Strxr.Trader.Common.Routing;
using Strxr.Trader.Interfaces.FileServices;
using Strxr.Trader.Platform.WPF.FileServices;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http;
using System.Net.Http.Headers;
using DevExpress.Xpo.Logger;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Services.Authentication;
using Strxr.Trader.Common.Authentication;
using Strxr.Trader.Common.Helpers;
using Strxr.Trader.Blazor.Components.Services.StaticData;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Blazor.Components.ViewModels.Authentication;
using Strxr.Trader.Blazor.Components.ViewModels.Trading;
using Strxr.Trader.Blazor.Components.Services.Kafka;
using Trader.Common.Navigation;

namespace Strxr.Trader.WPF.Hybrid
{
    internal static class ServiceRegistrationExtensions
    {
        public static IHostBuilder AddGeneralServices(this IHostBuilder builder)
        {
            builder.ConfigureServices((hostContext, services) =>
            {
                services.AddHttpClient();
                ServiceProvider serviceProvider = services.BuildServiceProvider();
                IServicesHelper svHelper = new ServicesHelper(services);
                services.AddSingleton<IServicesHelper>(svHelper);
                //IServicesHelper svHelper = serviceProvider.GetRequiredService<IServicesHelper>();
                //Register AppSate
                IOptions <AppSettings> appSettingsFromConfig =
                    serviceProvider.GetRequiredService<IOptions<AppSettings>>();
                IOptions<ApiConfig> apiConfig = serviceProvider.GetRequiredService<IOptions<ApiConfig>>();
                IApplicationState appState = new ApplicationState()
                {
                    AppSettings = appSettingsFromConfig.Value,
                    ApiConfig = apiConfig.Value,
                    GlobalLogger = svHelper.LoggerFactory.CreateLogger<Global>()
                };
                services.AddSingleton<IApplicationState>(appState);
                //Initialize Common static helper
                CommonStaticHelper.Initialize(svHelper, appState);
                //Register validators in viewmodel folder
                services.AddValidatorsFromAssemblyContaining(typeof(LoginViewModel));
                services.AddSingleton<IWebViewContainerFactory, WebViewContainerFactory>();
                services.AddSingleton<IRoutingHelper, RoutingHelper>();
                services.AddSingleton<INavigationHelper, NavigationHelper>();
                services.AddSingleton<IFileDialogService, FileDialogService>();
                services.AddSingleton<FactoryHelper>();
                services.AddSingleton<CsvDataService>();
                services.AddSingleton<MainWindow>();
                services.AddSingleton<AppHome>();
                services.AddSingleton<CustomAuthStateProvider>();
                services.AddScoped<AuthenticationStateProvider>(provider =>
                    provider.GetRequiredService<CustomAuthStateProvider>());
                services.AddAuthorizationCore();
                services.AddSingleton<KafkaConnectionManager>();
                services.AddSingleton<AuthService>();
                services.AddSingleton<ITradingService,TradingService>();
                services.AddSingleton<TradingService>();
                services.AddSingleton<StaticDataService>();
                services.AddSingleton<BasketOrdersService>();
                services.AddTransient<LoginViewModel>();
                services.AddTransient<BasketViewModel>();
                services.AddTransient<OrderViewModel>();
            });

            return builder;
        }
    }
}
