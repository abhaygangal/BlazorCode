using System.Security.Claims;
using DevExpress.Xpo.Logger;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.ExcelServices;
using Strxr.Trader.Common.Navigation;
using Strxr.Trader.Common.Routing;
using Strxr.Trader.Interfaces.FileServices;
using Trader.Common.Navigation;

namespace Strxr.Trader.Common.Interfaces
{
    public interface IApplicationState
    {
        AppSettings AppSettings { get; set; }
        object? MainDockLayoutManager { get; set; }
        object? HomeLayoutGroup { get; set; }
        List<AppRouteData> AppRoutes { get; set; }
        Dictionary<Type, List<AppRouteData>> ComponentTypeToRoutesMap { get; set; }
        Dictionary<string, AppRouteData> RouteTemplateToDataMap { get; set; }
        Dictionary<string, NavMenuItem> NavPathToMenuItemMap { get; set; }
        Dictionary<int, List<NavMenuItem>> LevelToMenuItemsMap { get; set; }
        Dictionary<string, NavigationDataAttribute> RouteTemplateToNavDataMap { get; set; }
        Dictionary<string,Type> TemplateBasePathToTypeMap { get; set; }
        int MaxMenuLevel { get; set; }
        CsvDataService? CsvDataService { get; set; }
        IFileDialogService? FileDialogService { get; set; }
        string ToastProviderName { get; }

        string LocalToastProviderName { get; }
        string HomeToastProviderName { get; }
        ClaimsPrincipal User { get; set; }
        string? JwtTokenString { get; set; }
        ApiConfig ApiConfig { get; set; }

        ILogger<Global> GlobalLogger { get; }
        string? TwsConnectionId { get; set; }
        string? KafkaBootstrapServer { get; set; }
        string? KafkaUser { get; set; }
        string? KafkaPassword { get; set; }
        double MarketDataRefreshInterval { get; set; }
    }
}
