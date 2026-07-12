using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Shared.Modelerror;

namespace E_Commerce.Api.Middleware
{
    public class GlobalExceptionHandelingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandelingMiddleware> _logger;

        public GlobalExceptionHandelingMiddleware(RequestDelegate next,ILogger<GlobalExceptionHandelingMiddleware> logger) 
        {
            this._next = next;
            this._logger = logger;
        }
        public async Task InvokeAsync(HttpContext context) 
        {
            try
            {
                await _next(context);
                if(context.Response.StatusCode==StatusCodes.Status404NotFound) 
                    await HandelExceptionApiAsync(context);
            }
            catch(Exception ex)
            {
                _logger.LogError($"Something is occur => : {ex.Message}");
                await HandleExceptionasync(context,ex);


            }
        
        
        }

        private async Task HandelExceptionApiAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            var response =new Errordetails
            {
                StatusCode=StatusCodes.Status404NotFound,
                ErrorMessage=$"The EndPoint Url Is {context.Request.Path} is not found"
            }.ToString();
            await context.Response.WriteAsync(response);
        }

        private async Task HandleExceptionasync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            var response = new Errordetails
            {
               
                ErrorMessage = ex.Message

            };
            context.Response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                UnAuthorizedException =>StatusCodes.Status401Unauthorized,
                ValidationException validationException=>HaddlevalidationError(validationException,response),
                (_)=>StatusCodes.Status500InternalServerError


            };
           
           response.StatusCode= context.Response.StatusCode  ;
            await context.Response.WriteAsync(response.ToString());
           

            
        }

        private int HaddlevalidationError(ValidationException validationException, Errordetails response)
        {
           response.Errors=validationException.Errors;
            return StatusCodes.Status400BadRequest;
        }
    }
}
