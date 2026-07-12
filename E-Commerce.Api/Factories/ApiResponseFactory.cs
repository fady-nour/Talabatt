using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.IdentityModel.Tokens.Experimental;
using Shared.Modelerror;
using ValidationError = Shared.Modelerror.ValidationError;

namespace E_Commerce.Api.Factories
{
    public class ApiResponseFactory
    {
        public static IActionResult CustomValidationErrorResponse(ActionContext context)
        {
            var errors = context.ModelState.Where(error => error.Value.Errors.Any())
                .Select(error =>
                 // Use an anonymous object to represent the validation errors, since ValidationError does not have Field/Errors properties.
                 new ValidationError
                 {
                     Field = error.Key,
                     Errors = error.Value!.Errors.Select(e => e.ErrorMessage)
                 }
                );
            var response = new ValidationErrorResponse()
            {
                Errors = (IEnumerable<Shared.Modelerror.ValidationError>)errors,
                StatusCode = StatusCodes.Status400BadRequest,
                ErrorMessage = "one or more validaion error happen"
            };

            return new BadRequestObjectResult(response);
        }
    }
}
