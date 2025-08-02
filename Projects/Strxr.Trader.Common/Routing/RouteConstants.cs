using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Routing
{
    public static class RouteConstants
    {
        public static class Routes
        {
            public const string BasketTrades = "/BasketTrades";
            public const string ClosingPage = $"/ClosingPage";
        }
        public static class RouteParams
        {
            public const string IdParam = "{id}";
            public const string ComponentDescParam = "{componentDesc}";
        }
    }

}
