using AspNetCore.ExceptionMiddleware.Resources;

namespace AspNetCore.ExceptionMiddleware.Exceptions
{
    public class InternalServerErrorException : BaseException
    {
        public InternalServerErrorException() : base(500, Error.InternalServerError)
        {
        }

        public InternalServerErrorException(string detail) : base(500, detail)
        {
        }
    }
}
