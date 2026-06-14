using FluentValidation;
using Notes.Application.Common.Exeptions;
using System.Net;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace Notes.WebApi.middleware
{
    public class CustomExceptionHandlerMiddleware
    {
        RequestDelegate _next;
        public CustomExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context,  Exception ex)
        {
            var code = HttpStatusCode.InternalServerError;
            var result = "";

            switch (ex)
            {
                case ValidationException validation:
                    code = HttpStatusCode.BadRequest;
                    result = JsonSerializer.Serialize(validation.Errors);
                    break;
                case NotFoundException notFound:
                    code = HttpStatusCode.NotFound;
                    break;
            }
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            try
            {
                if (result == String.Empty)
                {
                    Console.WriteLine(ex);
                    result = JsonSerializer.Serialize(ex);
                }
            }
            catch
            {

            }

            return context.Response.WriteAsync(result);
        }
    }
}
