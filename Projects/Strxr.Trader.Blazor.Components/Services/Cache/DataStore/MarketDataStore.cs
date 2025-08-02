using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.Services.Cache.DataStore
{
    public static class MarketDataStore
    {
        private static readonly Dictionary<string, (string? CacheOperation, string? CacheType, string? CacheKey, decimal? Strike,
                string? Expiration, string? PutCall, long? Volume, decimal? Last, decimal? High, decimal? Low, decimal?
                Close, decimal? Bid, decimal? Ask, long? BidSize, long? AskSize, long? LastSize, decimal? Delta, decimal?
                ImpliedVolatality, decimal? TimeValue, decimal? Change, decimal? ChangePercent, long? LastUpdateTime)>
            Data = [];
        private static readonly object SyncLock = new object();

        public static void SetData(string key, (string? CacheOperation, string? CacheType, string? CacheKey, decimal? Strike,
            string? Expiration, string? PutCall, long? Volume, decimal? Last, decimal? High, decimal? Low, decimal?
            Close, decimal? Bid, decimal? Ask, long? BidSize, long? AskSize, long? LastSize, decimal? Delta, decimal?
            ImpliedVolatality, decimal? TimeValue, decimal? Change, decimal? ChangePercent, long? LastUpdateTime) value)
        {
            lock (SyncLock)
            {
                if (value.LastUpdateTime != null)
                {
                    if (!Data.ContainsKey(key))
                    {
                        Data[key] = value;
                    }
                    else
                    {
                        if (Data[key].LastUpdateTime <= value.LastUpdateTime)
                        {
                            Data[key] = value;
                        }
                    }
                }
            }
        }

        public static (string? CacheOperation, string? CacheType, string? CacheKey, decimal? Strike,
            string? Expiration, string? PutCall, long? Volume, decimal? Last, decimal? High, decimal? Low, decimal?
            Close, decimal? Bid, decimal? Ask, long? BidSize, long? AskSize, long? LastSize, decimal? Delta, decimal?
            ImpliedVolatality, decimal? TimeValue, decimal? Change, decimal? ChangePercent, long? LastUpdateTime) GetData(string key)
        {
            lock (SyncLock)
            {
                Data.TryGetValue(key, out var retVal);
                return retVal;
            }
        }

    }
}
