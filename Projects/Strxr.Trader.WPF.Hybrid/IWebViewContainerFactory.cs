using Strxr.Trader.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.WPF.Hybrid
{
    public interface IWebViewContainerFactory
    {
        WebViewContainer CreateViewFromParams(WebViewParams viewParams);
        WebViewParams BuildWebViewParams();
        WebViewParams BuildWebViewParams(Type componentType, Dictionary<string, object> routeParams = null);
        bool CreateStandAloneViewFromRoute(string route);
    }
}
