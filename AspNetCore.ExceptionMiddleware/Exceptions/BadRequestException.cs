using AspNetCore.ExceptionMiddleware.Resources;

namespace AspNetCore.ExceptionMiddleware.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException() : base(400, Error.BadRequest)
        {
        }

        public BadRequestException(string detail) : base(400, detail)
        {
        }
    }
}