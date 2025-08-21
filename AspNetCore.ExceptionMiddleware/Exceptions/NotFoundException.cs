using AspNetCore.ExceptionMiddleware.Resources;

namespace AspNetCore.ExceptionMiddleware.Exceptions
{
    public class NotFoundException: BaseException
    {
        public NotFoundException() : base(404, Error.NotFound)
        {
        }

        public NotFoundException(string detail) : base(404, detail)
        {
        }
    }
}
