using System.Net;
using EmsApiSystem.BLL.Model;

namespace EmsApiSystem.PL.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An exception occurred.");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();

                var statusCode = ex switch
                {
                    KeyNotFoundException =>
                        HttpStatusCode.NotFound,

                    ArgumentException =>
                        HttpStatusCode.BadRequest,

                    UnauthorizedAccessException =>
                        HttpStatusCode.Forbidden,

                    _ => HttpStatusCode.InternalServerError
                };

                context.Response.StatusCode = (int)statusCode;

                var message = statusCode switch
                {
                    HttpStatusCode.NotFound =>
                        "Requested resource was not found.",

                    HttpStatusCode.BadRequest =>
                        "Invalid request.",

                    HttpStatusCode.Forbidden =>
                        "Access denied.",

                    _ => "An internal server error occurred."
                };

                var response = new ApiResponse<object>
                {
                    Success = false,
                    Message = message,
                    Data = null
                };

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}