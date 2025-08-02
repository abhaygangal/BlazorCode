using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Models;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Common.Authentication;
using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Services.Authentication
{
    public class AuthService(IApplicationState appState, IServicesHelper serviceHelper, IHttpClientFactory httpClientFactory, CustomAuthStateProvider authStateProvider)
    {
        private readonly IApplicationState _appState = appState;
        private readonly ILogger<AuthService> _logger = serviceHelper.LoggerFactory.CreateLogger<AuthService>();
        private readonly IServicesHelper _serviceHelper = serviceHelper;
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly CustomAuthStateProvider _authStateProvider = authStateProvider;

        public async Task<ResponseModel<string?>> Login(string? username, string? password)
        {
            var userCredentials = new Credentials()
            {
                Username = username,
                Password = password
            };
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient().AddDefaultMediaTypeHeaders();
                var response = await httpClient.PostAsJsonAsync(Endpoints.LoginEp, userCredentials);
                ResponseModel<string?> retVal = await response.ParseResponseToType<string?>();
                // Save token to authentication state provider
                if (retVal.ResponseStatus == ResponseModelStatus.Success)
                {
                    authStateProvider.SetToken(retVal.Response);
                }

                return retVal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Call to login service failed");
            }

            return new ResponseModel<string?>();
        }

        public void Logout()
        {
            authStateProvider.SetToken(null);
        }

    }
}
