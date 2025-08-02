using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Common;
using Strxr.Trader.Common.EventAggregator;

namespace Strxr.Trader.Blazor.Components.Services
{
    public static class HttpExtensions
    {
        public static async Task<ResponseModel> ParseResponse(this HttpResponseMessage response)
        {
            var responseStr = await response.Content.ReadAsStringAsync();
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                WeakReferenceMessenger.Default.Send(new ServerConnectivityEvent()
                {
                    SenderId = "service",
                    EventData = ConnectivityStatusType.UnAuthorizedUser
                });
            }
            if (response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.InternalServerError ||
                response.StatusCode == HttpStatusCode.Unauthorized)
            {
                CommonStaticHelper.GlobalLogger.LogInformation($"{response.RequestMessage.RequestUri} returned response with status code {response.StatusCode.ToString()}");
                CommonStaticHelper.GlobalLogger.LogInformation($"{response.RequestMessage.RequestUri} returned response: {responseStr}");
            }
            else
            {
                CommonStaticHelper.GlobalLogger.LogError($"{response.RequestMessage.RequestUri} returned response with status code {response.StatusCode.ToString()}");
                CommonStaticHelper.GlobalLogger.LogError($"{response.RequestMessage.RequestUri} returned response: {responseStr}");
            }
            if (response.IsSuccessStatusCode)
            {
                return new ResponseModel()
                {
                    HttpStatusCode = response.StatusCode.ToString(),
                    Response = responseStr,
                    ResponseStatus = ResponseModelStatus.Success
                };
            }
            else
                return response.StatusCode switch
                {
                    HttpStatusCode.InternalServerError => new ResponseModel()
                    {
                        HttpStatusCode = response.StatusCode.ToString(),
                        Response = responseStr,
                        ResponseStatus = ResponseModelStatus.InternalServerError
                    },
                    HttpStatusCode.Unauthorized => new ResponseModel()
                    {
                        HttpStatusCode = response.StatusCode.ToString(),
                        Response = responseStr,
                        ResponseStatus = ResponseModelStatus.UnAuthorized
                    },
                    _ => new ResponseModel()
                    {
                        HttpStatusCode = response.StatusCode.ToString(),
                        Response = responseStr,
                        ResponseStatus = ResponseModelStatus.Error
                    }
                };
        }

        public static async Task<ResponseModel<T>> ParseResponseToType<T>(this HttpResponseMessage response)
        {
            ResponseModel responseModel = await response.ParseResponse();
            var embededType = default(T);
            try
            {
                if (responseModel.Response != null)
                {
                    embededType = (typeof(T).IsValueType || typeof(T) == typeof(string))
                        ? (T)Convert.ChangeType(responseModel.Response, typeof(T))
                        : JsonSerializer.Deserialize<T>(responseModel.Response);
                }
            }
            catch (Exception ex)
            {
                CommonStaticHelper.GlobalLogger.LogError(ex, $"Error occurred while deserializing {responseModel.Response}");
            }
            return new ResponseModel<T>()
            {
                ErrorMessage = responseModel.ResponseStatus != ResponseModelStatus.Success ? responseModel.Response : null,
                HttpStatusCode = responseModel.HttpStatusCode,
                ResponseStatus = responseModel.ResponseStatus,
                Response = embededType
            };
        }

        public static HttpClient AddDefaultMediaTypeHeaders(this HttpClient client)
        {
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        public static HttpClient AddAuthTokenToHeaders(this HttpClient client, string? token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

    }
}
