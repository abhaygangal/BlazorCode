using System.Text.Json;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Models;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Common;
using Strxr.Trader.Common.EventAggregator;
using Strxr.Trader.Common.Helpers;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Services.Trading
{
    public class TradingService(
        IApplicationState appState,
        IServicesHelper serviceHelper,
        IHttpClientFactory httpClientFactory) : ITradingService
    {
        private readonly IApplicationState _appState = appState;
        private readonly ILogger<TradingService> _logger = serviceHelper.LoggerFactory.CreateLogger<TradingService>();
        private readonly IServicesHelper _serviceHelper = serviceHelper;
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

        public async Task<ResponseModel<string?>> ConnectToTws(string? host)
        {
            try
            {
                var twsHost = string.IsNullOrEmpty(host) ? Global.TwsHost : host;
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Connecting to TWS Host {twsHost}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.ConnectEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.HostQueryParam, twsHost }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<string?> retVal = await response.ParseResponseToType<string?>();
                // Save TWS Connection Id
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _appState.TwsConnectionId = retVal.Response;
                    LocalStorageHelper.SaveConnectionId(_appState.TwsConnectionId);
                    _logger.LogInformation($"Connected to TWS with connection Id {_appState.TwsConnectionId}");
                    WeakReferenceMessenger.Default.Send(new ServerConnectivityEvent()
                    {
                        SenderId = "ConnectService",
                        EventData = ConnectivityStatusType.TwsConnectionSuccessful
                    });
                }
                else
                {
                    _logger.LogError($"Connection attempt to TWS Host {twsHost} failed");
                    WeakReferenceMessenger.Default.Send(new ServerConnectivityEvent()
                    {
                        SenderId = "ConnectService",
                        EventData = ConnectivityStatusType.TwsConnectionAttemptFailed
                    });
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to connect service failed");
            }

            return new ResponseModel<string?>();
        }

        public async Task<ResponseModel<string?>> DisConnectFromTws()
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Disconnecting from TWS Host for  connection Id {_appState.TwsConnectionId}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.DisconnectEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<string?> retVal = await response.ParseResponseToType<string?>();
                // Reset TWS connection Id
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _appState.TwsConnectionId = string.Empty;
                    LocalStorageHelper.SaveConnectionId(_appState.TwsConnectionId);
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to Disconnect service failed");
            }

            return new ResponseModel<string?>();

        }
        public async Task<ResponseModel<string?>> RequestRealtimeBars(string symbol)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Requesting realtime bars for symbol {symbol}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.RequestRealTimeBarsEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId },
                        { Endpoints.SymbolQueryParam, symbol }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<string?> retVal = await response.ParseResponseToType<string?>();
                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to subscribe to real time bars for symbol {symbol}");
            }

            return new ResponseModel<string?>();

        }

        public async Task<ResponseModel<string?>> RequestStockMarketData(string symbol)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Requesting stock market data updates for symbol {symbol}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.RequestStockMarketDataEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId },
                        { Endpoints.SymbolQueryParam, symbol }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<string?> retVal = await response.ParseResponseToType<string?>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Successfully subscribed to stock market data for symbol {symbol}");
                }
                else
                {
                    _logger.LogError($"Failed to subscribe to stock market data for symbol {symbol}. Service returned error {retVal.ErrorMessage}");
                }
                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to subscribe to stock market data for symbol {symbol}");
            }

            return new ResponseModel<string?>();

        }

        public async Task<ResponseModel<string?>> RequestOptionsMarketData(string symbol)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Requesting options market data updates for symbol {symbol}");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.RequestOptionsMarketDataEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId },
                        { Endpoints.SymbolQueryParam, symbol }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<string?> retVal = await response.ParseResponseToType<string?>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"Successfully subscribed to options market data for symbol {symbol}");
                }
                else
                {
                    _logger.LogError($"Failed to subscribe to options market data for symbol {symbol}. Service returned error {retVal.ErrorMessage}");
                }
                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to subscribe to options market data for symbol {symbol}");
            }

            return new ResponseModel<string?>();

        }

        public async Task<ResponseModel<KafkaClientCredentials?>> GetKafkaClientCredentials()
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Requesting Kafka Credentials");
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(Endpoints.KafkaCredentialsEp,
                    new Dictionary<string, string>()
                    {
                        { Endpoints.IbClientQueryParam, _appState.TwsConnectionId }
                    });
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<KafkaClientCredentials?> retVal = await response.ParseResponseToType<KafkaClientCredentials?>();
                // Save Kafka credentials to AppState
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    KafkaClientCredentials? kafkaCredentials = retVal.Response;
                    if (kafkaCredentials != null)
                    {
                        _appState.KafkaBootstrapServer = kafkaCredentials.BootstrapServer;
                        _appState.KafkaUser = kafkaCredentials.User;
                        _appState.KafkaPassword = kafkaCredentials.Pwd;
                    }
                    else
                    {
                        _logger.LogError($"Service returned null for kafka connection details");
                    }
                    _logger.LogInformation($"Successfully retrieved kafka connection details");
                }
                else
                {
                    _logger.LogInformation($"Failed to retrieve kafka connection details");
                    WeakReferenceMessenger.Default.Send(new ServerConnectivityEvent()
                    {
                        SenderId = "ConnectService",
                        EventData = ConnectivityStatusType.TwsConnectionAttemptFailed
                    });
                }
                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get Kafka Credentials from the service");
            }

            return new ResponseModel<KafkaClientCredentials?>();

        }

        public async Task ReconnectToTws()
        {
            await DisConnectFromTws();
            await ConnectToTws(null);
            await GetKafkaClientCredentials();
        }

        public async Task<ResponseModel<Dictionary<string, T>?>> GetCacheData<T>(string url, Dictionary<string,string>? requestParams = null)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient()
                    .AddDefaultMediaTypeHeaders()
                    .AddAuthTokenToHeaders(_appState.JwtTokenString);

                _logger.LogInformation($"Requesting Cache data from {url} with parameters {JsonSerializer.Serialize(requestParams)}");
                //Prepare request parameters
                var paramsMap = new Dictionary<string, string>()
                {
                    { Endpoints.IbClientQueryParam, _appState.TwsConnectionId },
                };
                if (requestParams != null)
                {
                    foreach (var keyValue in requestParams)
                    {
                        paramsMap.Add(keyValue.Key, keyValue.Value);
                    }
                }
                var serviceUri = HttpUtils.BuildUrlWithQueryParameters(url, paramsMap);
                var response = await httpClient.GetAsync(serviceUri);
                ResponseModel<Dictionary<string, T>?> retVal = await response.ParseResponseToType<Dictionary<string, T>?>();
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    _logger.LogInformation($"uccessfully received cache data from {url}");
                }
                else
                {
                    _logger.LogError($"Failed to subscribe get cache data from {url} with error message {retVal.ErrorMessage}");
                }
                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError( ex, $"Failed to subscribe get cache data from {url}");
            }

            return new ResponseModel<Dictionary<string, T>?>();
        }
    }
}



