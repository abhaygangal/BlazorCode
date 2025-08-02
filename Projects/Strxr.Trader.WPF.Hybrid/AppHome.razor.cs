using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components;
using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Strxr.Trader.Blazor.Components.Components;
using Strxr.Trader.Blazor.Components.Pages.Authentication;
using Strxr.Trader.Blazor.Components.Services;
using Strxr.Trader.Common.ExcelServices;
using Strxr.Trader.Common.Interfaces.Routing;
using Strxr.Trader.Interfaces.FileServices;
using Strxr.Trader.Platform.WPF.FileServices;
using Strxr.Trader.Common.Helpers;
using Strxr.Trader.Common;
using Strxr.Trader.Common.EventAggregator;
using Strxr.Trader.Blazor.Components.Services.StaticData;
using Strxr.Trader.Blazor.Components.Services.Trading;

namespace Strxr.Trader.WPF.Hybrid
{
    public partial class AppHome  
    {
        [Inject]
        private ILogger<AppHome> Logger { get; set; }
        [Inject]
        private IRoutingHelper RoutingHelper { get; set; }
        [Inject]
        private IApplicationState AppState { get; set; }
        [Inject]
        private CsvDataService CsvDataService { get; set; }
        [Inject]
        private IFileDialogService FileDialogService { get; set; }
        [Inject]
        private TradingService _tradeService { get; set; }

        public bool LoadingPanelVisible { get; set; }
        public string LoadingPanelText { get; set; } = "Please wait...";

        private Router _routerElement;
        private LoginPage _loginDialog;


        protected override async void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);

            try
            {
                LoadingPanelVisible = true;
                //Application Startup Code
                Endpoints.InitializeEndPoints();
                var jwtToken = LocalStorageHelper.LoadToken();
                AppState.JwtTokenString = jwtToken;
                bool loginRequired = string.IsNullOrEmpty(jwtToken);
                loginRequired = true;
                if (!loginRequired)
                {
                    var tc = jwtToken.ToTokenClaims();
                    //Check if token is valid till end of day
                    if ((DateTime.Today.AddHours(17) - tc.Expiry).TotalHours > 0)
                    {
                        loginRequired = true;
                    }
                    else
                    {
                        await _tradeService.ReconnectToTws();
                    }
                }

                if (loginRequired)
                {
                    AppState.JwtTokenString = null;
                    //Implement login logic here
                    await _loginDialog.ShowLoginFormAsync("abhayg", "MyCognito!23");
                }


                //Update App routes in AppState
                //We should do this only once
                if (AppState.RouteTemplateToDataMap.Count == 0)
                {
                    RoutingHelper.PopulateRoutesAndNavigation(_routerElement);
                    AppState.CsvDataService = CsvDataService;
                    AppState.FileDialogService = FileDialogService;
                    Logger.LogInformation("Populated Routes and Navigation data.");

                    //Update Static data
                    await StaticDataStore.UpdateStaticData();
                }
                //Application Startup Code - End

            }
            finally
            {
                LoadingPanelVisible = false;
            }
        }
    }
}
