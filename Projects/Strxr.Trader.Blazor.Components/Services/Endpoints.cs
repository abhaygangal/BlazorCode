using Strxr.Trader.Common;

namespace Strxr.Trader.Blazor.Components.Services
{
    public static class Endpoints
    {
        private static readonly string LoginService = "login";
        private static readonly string ConnectToTws = "connect";
        private static readonly string DisConnectFromTws = "disconnect";
        private static readonly string KafkaClientCredentials = "clientcreds/messaging";
        private static readonly string RequestContractDetails = "requeststkcontractdetails";
        private static readonly string RequestRealTimeBars = "requestrealtimebars";
        private static readonly string DbEnums = "staticdata/allenums";
        private static readonly string LatestBaskets = "latestbaskets";
        private static readonly string OrdersByBasketId = "ordersbybasketid";
        private static readonly string SaveBasket = "savebasket";
        private static readonly string BasketDetails = "basketbybasketid";
        private static readonly string ProcessOrders = "processorders";
        private static readonly string NearestCallOption = "nearestcalloption";
        private static readonly string NearestPutOption = "nearestputoption";

        private static readonly string RequestStockMarketData = "requesttopmarketdata";
        private static readonly string RequestOptionsMarketData = "requestoptionmarketdata";

        //Endpoint constants
        public static readonly string IbClientQueryParam = "ibClientUserKey";
        public static readonly string HostQueryParam = "host";
        public static readonly string SymbolQueryParam = "symbol";
        public static readonly string BasketIdParam = "basketId";

        public static string? LoginEp { get; private set; }
        public static string? ConnectEp { get; private set; }
        public static string? DisconnectEp { get; private set; }
        public static string? RequestRealTimeBarsEp { get; private set; }
        public static string? KafkaCredentialsEp { get; private set; }
        public static string? ContractDetailsEp { get; private set; }
        public static string? DbEnumsEp { get; private set; }
        public static string? GetLatestBasketsEp { get; private set; }
        public static string? GetOrdersByBasketIdEp { get; private set; }
        public static string? GetBasketDetailsEp { get; private set; }
        public static string? SaveBasketEp { get; private set; }
        public static string? ProcessOrdersEp { get; private set; }
        public static string? NearestCallOptionEp { get; private set; }
        public static string? NearestPutOptionEp { get; private set; }
        public static string? RequestStockMarketDataEp { get; private set; }
        public static string? RequestOptionsMarketDataEp { get; private set; }

        public static void InitializeEndPoints()
        {
            LoginEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.BaseUrl + LoginService).ToString();
            ConnectEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + ConnectToTws).ToString();
            DisconnectEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + DisConnectFromTws).ToString();
            RequestRealTimeBarsEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + RequestRealTimeBars).ToString();
            KafkaCredentialsEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.BaseUrl + KafkaClientCredentials).ToString();
            ContractDetailsEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + RequestContractDetails).ToString();
            DbEnumsEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.BaseUrl + DbEnums).ToString();
            GetLatestBasketsEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + LatestBaskets).ToString();
            GetOrdersByBasketIdEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + OrdersByBasketId).ToString();
            GetBasketDetailsEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + BasketDetails).ToString();
            SaveBasketEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + SaveBasket).ToString();
            ProcessOrdersEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + ProcessOrders).ToString();
            NearestCallOptionEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + NearestCallOption).ToString();
            NearestPutOptionEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + NearestPutOption).ToString();
            RequestStockMarketDataEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + RequestStockMarketData).ToString();
            RequestOptionsMarketDataEp = new UriBuilder(CommonStaticHelper.ApplicationState.ApiConfig.IbClientBaseUrl + RequestOptionsMarketData).ToString();
        }
    }
}
