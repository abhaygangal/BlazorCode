using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.EventAggregator
{
    public enum ConnectivityStatusType
    {
        UnSpecified,
        UnAuthorizedUser,
        TwsConnectionAttemptFailed,
        TwsConnectionSuccessful,
        KafakaConnectionDetailsRquestFailed,
    }

    public class AppEvent<T>
    {
        public required string? SenderId { get; init; }
        public string Category { get; init; } = "General";

        public DateTime PublishDateTime { get; init; }

        public T? EventData { get; init; }
    }

    public class MarketDataUpdateTickEvent : AppEvent<string>
    {
    }
    
    public class OptionChainsForSymbolEvent : AppEvent<string>
    {
    }

    //This message will be broadcasted in event of service returning Unauthorized service response
    public class ServerConnectivityEvent : AppEvent<ConnectivityStatusType>
    {

    }
    public class CloseRequestedFromBlazor : AppEvent<string>
    {

    }

}
