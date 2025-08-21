using AspNetCore.ExceptionMiddleware.Exceptions;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace AspNetCore.ExceptionMiddleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BaseException ex)
            {
                await WriteAsync(context, ex.StatusCode, ex.Detail);
            }
            catch (Exception ex)
            {
                await WriteAsync(context, 500, ex.Message);
            }
        }

        private static async Task WriteAsync(HttpContext context, int statusCode, string message)
        {
            var response = new ErrorResponse
            {
                Type = ErrorResponse.GetType(statusCode),
                Title = ErrorResponse.GetTitle(statusCode),
                Status = statusCode,
                Detail = message,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = response.Status;
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
