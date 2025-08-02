using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Routing;
using Strxr.Trader.Common.Routing;

namespace Strxr.Trader.Common.Interfaces.Routing
{
    public interface IRoutingHelper
    {
        void PopulateRoutesAndNavigation(Router router);
    }
}
