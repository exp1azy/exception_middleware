using AspNetCore.ExceptionMiddleware.Resources;

namespace AspNetCore.ExceptionMiddleware.Exceptions
{
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException() : base(401, Error.Unauthorized)
        {
        }

        public UnauthorizedException(string detail) : base(401, detail)
        {
        }
    }
}
