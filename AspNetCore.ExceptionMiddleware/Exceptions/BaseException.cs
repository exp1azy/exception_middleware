namespace AspNetCore.ExceptionMiddleware.Exceptions
{
    public class BaseException : Exception
    {
        public BaseException(int statusCode, string? detail) : base(detail)
        {
            StatusCode = statusCode;
            Detail = detail;
        }

        public int StatusCode { get; }
        public string Detail { get; }
    }
}
