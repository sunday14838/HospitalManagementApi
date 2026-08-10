using HospitalManagementApi.Exceptions;
using System.Net;
using System.Text.Json;

namespace HospitalManagementApi.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(
            RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleException(context, ex);
            }
        }

        private static async Task HandleException(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType =
                "application/json";

            var statusCode =
                exception switch
                {
                    NotFoundException =>
                        (int)HttpStatusCode.NotFound,

                    BadRequestException =>
                        (int)HttpStatusCode.BadRequest,

                    _ =>
                        (int)HttpStatusCode.InternalServerError
                };

            context.Response.StatusCode =
                statusCode;

            var response =
                new
                {
                    success = false,
                    message = exception.Message
                };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
