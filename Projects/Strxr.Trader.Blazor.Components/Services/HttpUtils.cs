using System.Web;

namespace Strxr.Trader.Blazor.Components.Services
{
    public static class HttpUtils
    {
        public static string BuildUrlWithQueryParameters(string endpoint, Dictionary<string, string>? queryParams = null)
        {
            var uriBuilder = new UriBuilder(endpoint);
            if (queryParams != null)
            {
                var query = HttpUtility.ParseQueryString(uriBuilder.Query);

                foreach (var param in queryParams)
                {
                    query[param.Key] = param.Value;
                }

                uriBuilder.Query = query.ToString();
            }

            return uriBuilder.ToString();
        }
    }
}
