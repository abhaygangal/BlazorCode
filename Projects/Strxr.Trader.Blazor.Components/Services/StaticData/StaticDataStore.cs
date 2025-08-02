using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Blazor.Components.Models.StaticData;
using Strxr.Trader.Common;

namespace Strxr.Trader.Blazor.Components.Services.StaticData
{
    public static class StaticDataStore
    {
        private static readonly object SyncLock = new();
        private static DbEnums? _serviceEnums;
        private static bool _staticDataUpdated = false;
        private static ILogger<Global> _logger = CommonStaticHelper.ApplicationState.GlobalLogger;

        private static StaticDataService _staticDataService =
            CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<StaticDataService>();

        public static DbEnums ServiceEnums
        {
            get
            {
                if (_serviceEnums == null)
                {
                    _serviceEnums = new DbEnums();
                }
                return _serviceEnums;
            }
            private set => _serviceEnums = value;
        }

        public static List<string>? UserAccounts { get; private set; }

        public static async Task UpdateStaticData(bool forceUpdate = false)
        {
            if (forceUpdate || !_staticDataUpdated)
            {
                _logger.LogInformation($"Updating static data. Force update value is {forceUpdate} and data updated flag is {_staticDataUpdated}");

                var dbEnumResponse = await _staticDataService.GetDbEnums();
                if (dbEnumResponse.ResponseStatus == ResponseModelStatus.Success && dbEnumResponse.Response != null)
                {
                    ServiceEnums = dbEnumResponse.Response;
                }
                else
                {
                    _logger.LogWarning($"DBEnums static service returned error {dbEnumResponse.ErrorMessage}");
                }
                _logger.LogInformation($"Static data loaded successfully");
                _staticDataUpdated = true;
            }
        }

    }
}
