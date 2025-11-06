using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using School.Data.Constants;
using School.Data.Responses;

namespace School.API.Controllers
{
    /// <summary>
    /// Base Action Controller
    /// </summary>
    public class BaseActionController : Controller
    {
        #region 'No Action'
        [NonAction]
        protected Response<TEntity> Succeeded<TEntity>(TEntity result) where TEntity : class
        {
            return new Response<TEntity>(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }

        [NonAction]
        protected Response<TEntity> Succeeded<TEntity>(string message) where TEntity : class
        {
            return new Response<TEntity>(Status.Succeeded, System.Net.HttpStatusCode.OK, message);
        }

        [NonAction]
        protected Response<TEntity> Succeeded<TEntity>(TEntity result, string message) where TEntity : class
        {
            return new Response<TEntity>(Status.Succeeded, System.Net.HttpStatusCode.OK, message, result);
        }

        [NonAction]
        protected Response<TEntity> Failed<TEntity>() where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.InternalServerError, Message.SomethingWentWrong);
        }

        [NonAction]
        protected Response<TEntity> Failed<TEntity>(string message) where TEntity : class
        {
            if (string.IsNullOrEmpty(message))
                message = Message.SomethingWentWrong;

            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.InternalServerError, message);
        }

        [NonAction]
        protected Response<TEntity> BadRequest<TEntity>(string message) where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.BadRequest, message);
        }

        [NonAction]
        protected Response<TEntity> Unauthorized<TEntity>() where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.Unauthorized, Message.Unauthorized);
        }

        [NonAction]
        protected Response<TEntity> NotFound<TEntity>() where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.NotFound, Message.NotFound);
        }

        [NonAction]
        protected Response<TEntity> NotFound<TEntity>(string message) where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.NotFound, message);
        }

        [NonAction]
        protected string FetchModelError(ModelStateDictionary modelState)
        {
            return string.Join(Environment.NewLine, modelState.Values
                                       .SelectMany(x => x.Errors)
                                       .Select(x => x.ErrorMessage));
        }
        #endregion
    }
}
