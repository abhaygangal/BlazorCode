using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.Services.Cache
{
    public interface ICacheData
    {
        string? CacheOperation { get; set; }
        string? CacheType { get; set; }
        string? CacheKey { get; set; }
    }
}
