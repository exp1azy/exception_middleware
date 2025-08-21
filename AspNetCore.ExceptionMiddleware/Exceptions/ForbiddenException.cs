using AspNetCore.ExceptionMiddleware.Resources;

namespace AspNetCore.ExceptionMiddleware.Exceptions
{
    public class ForbiddenException : BaseException
    {
        public ForbiddenException() : base(403, Error.Forbidden)
        {
        }

        public ForbiddenException(string detail) : base(403, detail)
        {
        }
    }
}
