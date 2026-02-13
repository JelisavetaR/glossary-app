using Microsoft.AspNetCore.Http;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Text.Json;

namespace GlossaryAPI.Middleware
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
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode =
                    ex is KeyNotFoundException ? (int)HttpStatusCode.NotFound :
                    ex is UnauthorizedAccessException ? (int)HttpStatusCode.Unauthorized :
                    ex is ArgumentException ? (int)HttpStatusCode.BadRequest :
                    (int)HttpStatusCode.InternalServerError;


                var response = new { message = ex.Message };
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
