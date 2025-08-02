using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Models;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Blazor.Components.Models.Trading;
using Strxr.Trader.Blazor.Components.ViewModels.Trading;
using Strxr.Trader.Common;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Services.Trading
{
    public class BasketOrdersService(IApplicationState appState, IServicesHelper serviceHelper, IHttpClientFactory httpClientFactory)
    {
        private readonly IApplicationState _appState = appState;
        private readonly ILogger<BasketOrdersService> _logger = serviceHelper.LoggerFactory.CreateLogger<BasketOrdersService>();
        private readonly IServicesHelper _serviceHelper = serviceHelper;
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

        public async Task<ResponseModel<List<BasketViewModel>?>> GetLatestBaskets()
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);
                _logger.LogInformation($"Getting latest baskets");
                var response = await httpClient.GetAsync(Endpoints.GetLatestBasketsEp);
                ResponseModel<List<BasketViewModel>?> retVal = await response.ParseResponseToType<List<BasketViewModel>?> ();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Got Basket orders: {retVal.Response.ToJsonString()}");
                }
                else
                {
                    _logger.LogError($"GetLatestBaskets Service returned response code {retVal.HttpStatusCode} and message {retVal.ErrorMessage} ");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to GetLatestBaskets failed");
            }

            return new ResponseModel<List<BasketViewModel>?>();
        }

        public async Task<ResponseModel<List<OrderViewModel>?>> GetOrdersByBasketId(int basketId)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);
                _logger.LogInformation($"Getting orders for basket id: {basketId}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.GetOrdersByBasketIdEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.BasketIdParam, basketId.ToString() }
                    });

                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<List<OrderViewModel>?> retVal = await response.ParseResponseToType<List<OrderViewModel>?>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Got orders for basket Id {basketId}: {retVal.Response.ToJsonString()}");
                }
                else
                {
                    _logger.LogError($"GetOrdersByBasketId Service returned response code {retVal.HttpStatusCode} and message {retVal.ErrorMessage} ");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to GetOrdersByBasketId failed");
            }

            return new ResponseModel<List<OrderViewModel>?>();
        }

        public async Task<ResponseModel<BasketViewModel?>> GetBasketDetailsForId(int basketId)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);
                _logger.LogInformation($"Getting basket details for basket id: {basketId}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.GetBasketDetailsEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.BasketIdParam, basketId.ToString() }
                    });

                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<BasketViewModel?> retVal = await response.ParseResponseToType<BasketViewModel?>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Got basket details for basket Id {basketId}: {retVal.Response.ToJsonString()}");
                }
                else
                {
                    _logger.LogError($"GetBasketDetailsForId Service returned response code {retVal.HttpStatusCode} and message {retVal.ErrorMessage} ");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to GetBasketDetailsForId failed");
            }

            return new ResponseModel<BasketViewModel?>();
        }

        public async Task<ResponseModel<BasketViewModel?>> SaveBasket(BasketViewModel basketVm)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);
                _logger.LogInformation($"Saving basket: {basketVm.ToJsonString()}");

                var response = await httpClient.PostAsJsonAsync(Endpoints.SaveBasketEp, basketVm);
                ResponseModel<BasketViewModel?> retVal = await response.ParseResponseToType<BasketViewModel?>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Got saved basket details : {retVal.Response.ToJsonString()}");
                }
                else
                {
                    _logger.LogError($"SaveBasket Service returned response code {retVal.HttpStatusCode} and message {retVal.ErrorMessage} ");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to SaveBasket failed");
            }

            return new ResponseModel<BasketViewModel?>();
        }

        public async Task<ResponseModel<List<OrderViewModel>?>> ProcessOrders(List<OrderViewModel> orders)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);
                _logger.LogInformation($"Saving basket: {orders.ToJsonString()}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.ProcessOrdersEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId }
                    });
                var response = await httpClient.PostAsJsonAsync(serviceUri, orders);
                ResponseModel<List<OrderViewModel>?> retVal = await response.ParseResponseToType<List<OrderViewModel>?>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Got processed order details : {retVal.Response.ToJsonString()}");
                }
                else
                {
                    _logger.LogError($"ProcessOrders Service returned response code {retVal.HttpStatusCode} and message {retVal.ErrorMessage} ");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to ProcessOrders failed");
            }

            return new ResponseModel<List<OrderViewModel>?>();
        }
        public async Task<ResponseModel<OptionContractDetailsModel>> GetNearestCalls(string symbol, int basketId)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);
                _logger.LogInformation($"Getting nearest calls for symbol {symbol} and basket Id {basketId}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.NearestCallOptionEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId },
                        { Endpoints.BasketIdParam, basketId.ToString() },
                        { Endpoints.SymbolQueryParam, symbol }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<OptionContractDetailsModel?> retVal = await response.ParseResponseToType<OptionContractDetailsModel?>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Getting nearest calls for symbol {symbol} and basket Id {basketId}. service returned order details : {retVal.Response.ToJsonString()}");
                }
                else
                {
                    _logger.LogError($"GetNearestCalls Service returned response code {retVal.HttpStatusCode} and message {retVal.ErrorMessage} ");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to GetNearestCalls failed");
            }

            return new ResponseModel<OptionContractDetailsModel>();
        }

        public async Task<ResponseModel<OptionContractDetailsModel?>> GetNearestPuts(string symbol, int basketId)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);
                _logger.LogInformation($"Getting nearest puts for symbol {symbol} and basket Id {basketId}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.NearestPutOptionEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId },
                        { Endpoints.BasketIdParam, basketId.ToString() },
                        { Endpoints.SymbolQueryParam, symbol }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<OptionContractDetailsModel?> retVal = await response.ParseResponseToType <OptionContractDetailsModel?> ();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Getting nearest puts for symbol {symbol} and basket Id {basketId}. service returned order details : {retVal.Response.ToJsonString()}");
                }
                else
                {
                    _logger.LogError($"GetNearestPuts Service returned response code {retVal.HttpStatusCode} and message {retVal.ErrorMessage} ");
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to GetNearestPuts failed");
            }

            return new ResponseModel<OptionContractDetailsModel?>();
        }

    }
}
