using SupplyChain.Application.Exceptions;

namespace SupplyChain.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }

                var (statusCode, message) = ex switch
                {
                    ConflictException =>
                        (409, ex.Message),

                    ArgumentException =>
                        (400, ex.Message),

                    _ =>
                        (500, "An unexpected error occurred")
                };

                if (statusCode == 500)
                {
                    _logger.LogError(ex, "An unexpected error occurred");
                }
                else
                {
                    _logger.LogWarning(ex, "Request validation failed");
                }

                context.Response.Clear();
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = message
                });
            }
        }
    }
}