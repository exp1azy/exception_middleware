using AspNetCore.ExceptionMiddleware.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("badrequest/{value}")]
        public IActionResult Get([FromRoute] bool value)
        {
            if (value)
                throw new BadRequestException("Bad request");
            else
                throw new BadRequestException();
        }

        [HttpGet("unauthorized/{value}")]
        public IActionResult Get2([FromRoute] bool value)
        {
            if (value)
                throw new UnauthorizedException("Unauthorized");
            else
                throw new UnauthorizedException();
        }

        [HttpGet("forbidden/{value}")]
        public IActionResult Get3([FromRoute] bool value)
        {
            if (value)
                throw new ForbiddenException("Forbidden");
            else
                throw new ForbiddenException();
        }

        [HttpGet("notfound/{value}")]
        public IActionResult Get4([FromRoute] bool value)
        {
            if (value)
                throw new NotFoundException("Not found");
            else
                throw new NotFoundException();
        }

        [HttpGet("conflict/{value}")]
        public IActionResult Get5([FromRoute] bool value)
        {
            if (value)
                throw new ConflictException("Conflict");
            else
                throw new ConflictException();
        }

        [HttpGet("internalservererror/{value}")]
        public IActionResult Get6([FromRoute] bool value)
        {
            if (value)
                throw new InternalServerErrorException("Internal server error");
            else
                throw new InternalServerErrorException();
        }
    }
}