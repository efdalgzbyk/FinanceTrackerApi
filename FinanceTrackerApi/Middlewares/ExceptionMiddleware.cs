using System.Net;
using System.Text.Json;

namespace FinanceTrackerApi.Middlewares
{
    public class ExceptionMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // istegi bir sonraki adima iletir..
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Beklenmedik hata meydana geldi ..");
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = new
                {
                    StatusCode = context.Response.StatusCode,
                    Message = "Sunucu tarafindan beklenmdeik bir hata meydana geldi",
                    Detail = ex.Message
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));

            }

        }
    }
}
