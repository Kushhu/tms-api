using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Responses;

namespace School.API.Filters
{
    /// <summary>
    /// Validate model state attribute class
    /// </summary>
    public class ValidateModelStateAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Validate model state
        /// </summary>
        /// <param name="context"></param>
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                context.Result = new BadRequestObjectResult(
                    BadRequest(FetchModelError(context.ModelState)
                    ));
            }
        }

        /// <summary>
        /// Bad Request method
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private Response<ErrorLog> BadRequest(string message)
        {
            return new Response<ErrorLog>(Status.Failed, System.Net.HttpStatusCode.BadRequest, message);
        }

        /// <summary>
        /// Fetch model error
        /// </summary>
        /// <param name="modelState"></param>
        /// <returns></returns>
        private string FetchModelError(ModelStateDictionary modelState)
        {
            return string.Join(Environment.NewLine, modelState.Values
                         .SelectMany(x => x.Errors)
                         .Select(x => x.ErrorMessage));
        }
    }
}
