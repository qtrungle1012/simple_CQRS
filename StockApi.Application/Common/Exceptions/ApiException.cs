using System.Net;

namespace StockApi.Application.Common.Exceptions
{
    public class ApiException: Exception
    {
        public int Code { get; }
        public HttpStatusCode StatusCode { get; }

        public ApiException(ErrorCode errorCode)
            : base(errorCode.Message)
        {
            Code = errorCode.Code;
            StatusCode = errorCode.StatusCode;
        }

        public ApiException(ErrorCode errorCode, string? customMessage)
            : base(customMessage ?? errorCode.Message)
        {
            Code = errorCode.Code;
            StatusCode = errorCode.StatusCode;
        }
    }
}