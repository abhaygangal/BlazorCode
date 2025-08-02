namespace Strxr.Trader.Blazor.Components.ViewModels.Trading
{
    public enum OrderNonCrudActions
    {
        None,
        Transmit,
        Cancel,
        Close,
        Reverse,
        Pause
    }

    public class BasketConstants
    {
        public static string BasketFileSource = "File";
        public static string BasketDbSource= "Database";
        public static string DataSourceDefault = BasketDbSource;
        public static string DeltaOptWriteStrategy= "Delta";
        public static string StrikeOptWriteStrategy = "Strike";

        public static string BasketActionNew = "New";
        public static string BasketActionModify = "Modify";
        public static string BasketActionDelete = "Delete";


        public static string OrderActionNew = "New";
        public static string OrderActionModify = "Modify";
        public static string OrderActionDelete = "Delete";
        public static string OrderActionTransmit = "Transmit";
        public static string OrderActionCancel = "Cancel";
        public static string OrderActionClose = "Close";
        public static string OrderActionReverse = "Reverse";
        public static string OrderActionPause = "Pause";

        public static string OrderStatusApiPending = "ApiPending";
        public static string OrderStatusApiCancelled = "ApiCancelled";
        public static string OrderStatusPreSubmitted = "PreSubmitted";
        public static string OrderStatusPendingCancel = "PendingCancel";
        public static string OrderStatusCancelled = "Cancelled";
        public static string OrderStatusSubmitted = "Submitted";
        public static string OrderStatusFilled = "Filled";
        public static string OrderStatusInactive = "Inactive";
        public static string OrderStatusPendingSubmit = "PendingSubmit";
        public static string OrderStatusUnknown = "Unknown";

        public static string SecTypeStock = "STK";
        public static string SecTypeOption = "OPT";
        public static readonly List<string> SecTypes = [SecTypeStock, SecTypeOption];

        public static string Buy = "BUY";
        public static string Sell = "SELL";

        public static string PutCallNone = "None";
        public static string PutCallPut = "Put";
        public static string PutCallCall = "Call";
        public static readonly List<string> OptionTypes = [PutCallNone, PutCallPut, PutCallCall];

        public static string ExchangeSmart = "SMART";
        public static string ExchangeArca = "ARCA";

        public static readonly List<string> Exchanges = [ExchangeSmart, ExchangeArca];

        public static string TimeDay = "DAY";
        public static string TimeGtc = "GTC";
        public static string TimeOpg = "OPG";
        public static string TimeIoc = "IOC";
        public static string TimeGtd = "GTD";
        public static string TimeGtt = "GTT";
        public static string TimeAuc = "AUC";
        public static string TimeFok=  "FOK";
        public static string TimeGtx = "GTX";
        public static string TimeDtc = "DTC";

        public static string UserAccount = "DU9172379";
        public static string TimeMinutes = "Minutes";

        public static int? SellCallsNearestExpirationDefault = 8;
        public static int? BuyPutsNearestExpirationDefault = 8;
        public static decimal? SellCallsNearestToDeltaDefault = 0.5m;
        public static decimal? BuyPutsNearestToDeltaDefault = -0.5m;

    }
}
