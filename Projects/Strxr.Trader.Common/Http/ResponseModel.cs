using Strxr.Trader.Common.Interfaces;

namespace Strxr.Trader.Blazor.Components.Models.Http
{
    public enum ResponseModelStatus
    {
        Unknown,
        Error,
        InternalServerError,
        Success,
        UnAuthorized
    }

    public class ResponseModel
    {
        public ResponseModelStatus ResponseStatus { get; set; }
        public string? HttpStatusCode { get; set; }
        public string? Response { get; set; }
    }

    public class ResponseModel<T> 
    {
        public ResponseModelStatus ResponseStatus { get; set; }
        public string? HttpStatusCode { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Response { get; set; }
    }

}
