using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace red_social_backend.WebApi.Filters
{
    public class ValidationExceptionFilter:IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var errors=Enumerable.Empty<object>();

            switch (context.Exception)
            {
                case FluentValidation.ValidationException ex:
                    errors=ex.Errors.Select(e => new
                    {
                        Field = e.PropertyName,
                        Message = e.ErrorMessage
                    });
                    break;
                case Exception ex:
                    errors = new List<object>
                    {
                        new { Message = ex.Message }
                    };
                    break;
            }

            context.Result = new BadRequestObjectResult(
               new
               {
                   Errors = errors
               });

            context.ExceptionHandled = true;
        }
    }
}
