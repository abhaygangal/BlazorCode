using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Strxr.Trader.Blazor.Components.Models;
using Strxr.Trader.Blazor.Components.Models.Http;

namespace Strxr.Trader.Common.Interfaces
{
    public interface ITradingService
    {
        Task<ResponseModel<string?>> ConnectToTws(string? host);
        Task<ResponseModel<string?>> DisConnectFromTws();
        Task<ResponseModel<string?>> RequestRealtimeBars(string symbol);
        Task<ResponseModel<string?>> RequestStockMarketData(string symbol);
        Task<ResponseModel<string?>> RequestOptionsMarketData(string symbol);
        Task<ResponseModel<KafkaClientCredentials?>> GetKafkaClientCredentials();
        Task ReconnectToTws();
    }
}
