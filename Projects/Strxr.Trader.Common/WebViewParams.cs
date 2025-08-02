using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common
{
    public class WebViewParams
    {
        public required string HostPage { get; set; }
        public required string StartPath { get; set; }
        public required string Selector { get; set; }
        public required Type ComponentType { get; set; }
        public Dictionary<string, object>? Parameters { get; set; }
    }
}
