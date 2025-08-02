using Strxr.Trader.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Strxr.Trader.Blazor.Components.Services.Cache.DataStore
{
    public static class MarketDataHelper
    {
        public static (string? CacheOperation, string? CacheType, string? CacheKey, decimal? Strike,
            string? Expiration, string? PutCall, long? Volume, decimal? Last, decimal? High, decimal? Low, decimal?
            Close, decimal? Bid, decimal? Ask, long? BidSize, long? AskSize, long? LastSize, decimal? Delta, decimal?
            ImpliedVolatality, decimal? TimeValue, decimal? Change, decimal? ChangePercent, long? LastUpdateTime)
            GetTupleFromString(string input)
        {
            try
            {
                var tokens = input.Split('|');
                return (
                    tokens[AppConstants.CacheOperationIndex],
                    tokens[AppConstants.CacheTypeIndex],
                    tokens[AppConstants.CacheKeyIndex],
                    string.IsNullOrEmpty(tokens[AppConstants.StrikeIndex]) ? null : decimal.Parse(tokens[AppConstants.StrikeIndex]),
                    tokens[AppConstants.ExpirationIndex],
                    tokens[AppConstants.PutCallIndex],
                    string.IsNullOrEmpty(tokens[AppConstants.VolumeIndex]) ? null : long.Parse(tokens[AppConstants.VolumeIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.LastIndex]) ? null : decimal.Parse(tokens[AppConstants.LastIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.HighIndex]) ? null : decimal.Parse(tokens[AppConstants.HighIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.LowIndex]) ? null : decimal.Parse(tokens[AppConstants.LowIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.CloseIndex]) ? null : decimal.Parse(tokens[AppConstants.CloseIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.BidIndex]) ? null : decimal.Parse(tokens[AppConstants.BidIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.AskIndex]) ? null : decimal.Parse(tokens[AppConstants.AskIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.BidSizeIndex]) ? null : long.Parse(tokens[AppConstants.BidSizeIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.AskSizeIndex]) ? null : long.Parse(tokens[AppConstants.AskSizeIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.LastSizeIndex]) ? null : long.Parse(tokens[AppConstants.LastSizeIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.DeltaIndex]) ? null : decimal.Parse(tokens[AppConstants.DeltaIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.ImpliedVolatalityIndex]) ? null : decimal.Parse(tokens[AppConstants.ImpliedVolatalityIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.TimeValueIndex]) ? null : decimal.Parse(tokens[AppConstants.TimeValueIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.ChangeIndex]) ? null : decimal.Parse(tokens[AppConstants.ChangeIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.ChangePercentIndex]) ? null : decimal.Parse(tokens[AppConstants.ChangePercentIndex]),
                    string.IsNullOrEmpty(tokens[AppConstants.LastUpdateTimeIndex]) ? null : long.Parse(tokens[AppConstants.LastUpdateTimeIndex]));
            }
            catch (Exception ex)
            {
                CommonStaticHelper.GlobalLogger.LogError($"Failed to parse market data string {input}", ex);
                return default;
            }
        }

    }
}
