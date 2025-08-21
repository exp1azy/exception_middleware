using AspNetCore.ExceptionMiddleware.Resources;

namespace AspNetCore.ExceptionMiddleware.Exceptions
{
    public class ConflictException : BaseException
    {
        public ConflictException() : base(409, Error.Conflict)
        {
        }

        public ConflictException(string detail) : base(409, detail)
        {
        }
    }
}
