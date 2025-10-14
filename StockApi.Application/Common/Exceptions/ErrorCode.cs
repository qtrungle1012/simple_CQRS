using System.Net;


namespace StockApi.Application.Common.Exceptions
{
    public class ErrorCode
    {
        public int Code { get; }
        public string Message { get; }
        public HttpStatusCode StatusCode { get; }

        private ErrorCode(int code, string message, HttpStatusCode statusCode)
        {
            Code = code;
            Message = message;
            StatusCode = statusCode;
        }


        public static readonly ErrorCode UNCATEGORIZED_EXCEPTION = new(9999, "Uncategorized error", HttpStatusCode.InternalServerError);
        public static readonly ErrorCode INVALID_KEY = new(1001, "Invalid key", HttpStatusCode.BadRequest);
        public static readonly ErrorCode VALIDATION_ERROR = new(1002, "Validation error", HttpStatusCode.BadRequest);
         public static readonly ErrorCode SUCCESS = new(1000, "Success", HttpStatusCode.OK);


        public static readonly ErrorCode UNAUTHENTICATED = new(1006, "Unauthenticated", HttpStatusCode.Unauthorized);
        public static readonly ErrorCode UNAUTHORIZED = new(1007, "You do not have permission", HttpStatusCode.Forbidden);
        public static readonly ErrorCode INVALID_LOGIN_INFOMATION = new(1012, "Invalid username or password", HttpStatusCode.Unauthorized);
        public static readonly ErrorCode INVALID_REFRESH_TOKEN = new(1012, "Invalid refresh token", HttpStatusCode.Unauthorized);


      
        public static readonly ErrorCode CANNOT_SEND_EMAIL = new(1008, "Cannot send email", HttpStatusCode.BadRequest);
        public static readonly ErrorCode COMMENT_NOT_EXIST = new(1009, "Comment not found", HttpStatusCode.BadRequest);
        public static readonly ErrorCode DUPLICATE_RESOURCE = new(1010, "Resource already exists", HttpStatusCode.Conflict);
        public static readonly ErrorCode USER_NOT_FOUND = new(1011, "Not found user", HttpStatusCode.NotFound);
        public static readonly ErrorCode TOKEN_INVALID = new(1013, "Refresh token invalid or expired", HttpStatusCode.BadRequest);
        public static readonly ErrorCode USERNAME_EXIST = new(1014, "Username already exists", HttpStatusCode.Conflict);
        public static readonly ErrorCode EMAIL_EXIST = new(1015, "Email already exists", HttpStatusCode.Conflict);

    }
}