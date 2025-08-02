using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Routing
{
    public class AppRouteData
    {
        public required string Template { get; set; }
        public required string PagePath { get; set; }
        public required Type ComponentType { get; set; }
        public Dictionary<string, string?> Parameters { get; } = [];
    }
}
