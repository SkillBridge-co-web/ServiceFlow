using ServiceFlow.Business.Exceptions;

namespace ServiceFlow.Web.Middleware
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

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BusinessException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Business rule failure while processing {Path}",
                    context.Request.Path);

                context.Response.Redirect(
                    $"/Home/Error?message={Uri.EscapeDataString(ex.Message)}");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhandled exception while processing {Path}",
                    context.Request.Path);

                context.Response.Redirect(
                    "/Home/Error?message=An unexpected error occurred.");
            }
        }
    }
}