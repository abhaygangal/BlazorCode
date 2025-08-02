using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.Routing;
using Strxr.Trader.Common.Navigation;
using Strxr.Trader.Common.ExcelServices;
using Strxr.Trader.Interfaces.FileServices;
using System.Security.Claims;
using System.Security.Principal;
using Microsoft.Extensions.Logging;
using Trader.Common.Navigation;

namespace Strxr.Trader.Common
{
    public class ApplicationState : IApplicationState
    {
        public required AppSettings AppSettings { get; set; }
        public object? MainDockLayoutManager { get; set; }
        public List<AppRouteData> AppRoutes { get; set; } = [];
        public Dictionary<Type, List<AppRouteData>> ComponentTypeToRoutesMap { get; set; } = [];
        public Dictionary<string, AppRouteData> RouteTemplateToDataMap { get; set; } = [];
        public Dictionary<string, NavMenuItem> NavPathToMenuItemMap { get; set; } = [];
        public Dictionary<int, List<NavMenuItem>> LevelToMenuItemsMap { get; set; } = [];
        public Dictionary<string, NavigationDataAttribute> RouteTemplateToNavDataMap { get; set; } = [];
        public int MaxMenuLevel { get; set; }
        public Dictionary<string, Type> TemplateBasePathToTypeMap { get; set; } = [];
        public object? HomeLayoutGroup { get; set; }
        public CsvDataService? CsvDataService { get; set; }
        public IFileDialogService? FileDialogService { get; set; }

        public string ToastProviderName => AppSettings.NavStyle == NavStyle.Desktop ? LocalToastProviderName : HomeToastProviderName;

        public string LocalToastProviderName => "LocalProvider";
        public string HomeToastProviderName => "HomeProvider";

        public ClaimsPrincipal User { get; set; } = new(new ClaimsIdentity());
        public string? JwtTokenString { get; set; }
        public required ApiConfig ApiConfig { get; set; }
        public required ILogger<Global> GlobalLogger { get ; init; }
        public string? TwsConnectionId { get; set; }
        public string? KafkaBootstrapServer { get; set; }
        public string? KafkaUser { get; set; }
        public string? KafkaPassword { get; set; }
        public double MarketDataRefreshInterval { get; set; } = 1;
    }
}
