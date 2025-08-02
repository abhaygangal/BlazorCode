using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Models;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Blazor.Components.Models.StaticData;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Services.StaticData
{
    public class StaticDataService(IApplicationState appState, IServicesHelper serviceHelper, IHttpClientFactory httpClientFactory)
    {
        private readonly IApplicationState _appState = appState;
        private readonly ILogger<StaticDataService> _logger = serviceHelper.LoggerFactory.CreateLogger<StaticDataService>();
        private readonly IServicesHelper _serviceHelper = serviceHelper;
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

        public async Task<ResponseModel<ContractDetailsModel>> GetContractDetails(string symbol)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Tring to resolve symbol {symbol}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.ContractDetailsEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId },
                        { Endpoints.SymbolQueryParam, symbol }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<ContractDetailsModel> retVal = await response.ParseResponseToType<ContractDetailsModel>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    ResolvedSymbols.AddSymbol(symbol);
                    _logger.LogInformation($"Resolved Symbol {symbol}");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Call to GetContractDetails for symbol {symbol} failed");
            }

            return new ResponseModel<ContractDetailsModel>();
        }

        public async Task<ResponseModel<DbEnums>> GetDbEnums()
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Getting all DB Enums");
                var response = await httpClient.GetAsync(Endpoints.DbEnumsEp);
                ResponseModel<DbEnums> retVal = await response.ParseResponseToType<DbEnums>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Got All DB Enums");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Call to GetDbEnums failed");
            }

            return new ResponseModel<DbEnums>();
        }

    }
}
