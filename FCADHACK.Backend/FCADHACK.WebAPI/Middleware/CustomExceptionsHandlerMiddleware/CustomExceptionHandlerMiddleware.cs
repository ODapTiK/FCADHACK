using System.Net;
using System.Text.Json;
using FluentValidation;

namespace FCADHACK
{
    public class CustomExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _Next;

        public CustomExceptionHandlerMiddleware(RequestDelegate next) => _Next = next;

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _Next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var code = HttpStatusCode.InternalServerError;
            var result = string.Empty;

            switch (ex)
            {
                case ValidationException validationExeption:
                    code = HttpStatusCode.BadRequest;
                    result = JsonSerializer.Serialize(validationExeption.Errors);
                    break;
                case EntityNotFoundException:
                    code = HttpStatusCode.NotFound;
                    break;
                case AuthentificationException:
                    code  = HttpStatusCode.Unauthorized;
                    break;
                case ForbiddenOriginException:
                    code = HttpStatusCode.Forbidden;
                    break;
                case IncorrectRequestException:
                    code = HttpStatusCode.BadRequest;
                    break;
            }
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            if (result == string.Empty)
            {
                result = JsonSerializer.Serialize(new { error = ex.Message });
            }

            return context.Response.WriteAsync(result);
        }
    }
}
