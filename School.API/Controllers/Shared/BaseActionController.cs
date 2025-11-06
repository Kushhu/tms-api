// <copyright file="BaseActionController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>24-05-2024</date>
// <summary>Base action controller class</summary>

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using School.Data.Constants;
using School.Data.Responses;

namespace School.API.Controllers
{
    /// <summary>
    /// Base Action Controller
    /// </summary>
    public abstract class BaseActionController : Controller
    {
        #region 'No Action'
        /// <summary>
        /// Succeeded action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <param name="result">Entity result class instance</param>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> Succeeded<TEntity>(TEntity result) where TEntity : class
        {
            return new Response<TEntity>(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Succeeded action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <param name="message"></param>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> Succeeded<TEntity>(string message) where TEntity : class
        {
            return new Response<TEntity>(Status.Succeeded, System.Net.HttpStatusCode.OK, message);
        }

        /// <summary>
        /// Succeeded action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <param name="result"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> Succeeded<TEntity>(TEntity result, string message) where TEntity : class
        {
            return new Response<TEntity>(Status.Succeeded, System.Net.HttpStatusCode.OK, message, result);
        }

        /// <summary>
        /// Failed action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> Failed<TEntity>() where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.InternalServerError, Message.SomethingWentWrong);
        }

        /// <summary>
        /// Failed action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <param name="message"></param>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> Failed<TEntity>(string message) where TEntity : class
        {
            if (string.IsNullOrEmpty(message))
                message = Message.SomethingWentWrong;

            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.InternalServerError, message);
        }

        /// <summary>
        /// Bad Request action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <param name="message"></param>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> BadRequest<TEntity>(string message) where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.BadRequest, message);
        }

        /// <summary>
        /// Unauthorized action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> Unauthorized<TEntity>() where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.Unauthorized, Message.Unauthorized);
        }

        /// <summary>
        /// Not Found action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> NotFound<TEntity>() where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.NotFound, Message.NotFound);
        }

        /// <summary>
        /// Not Found action method
        /// </summary>
        /// <typeparam name="TEntity">Entity Type</typeparam>
        /// <param name="message"></param>
        /// <returns></returns>
        [NonAction]
        protected Response<TEntity> NotFound<TEntity>(string message) where TEntity : class
        {
            return new Response<TEntity>(Status.Failed, System.Net.HttpStatusCode.NotFound, message);
        }

        /// <summary>
        /// Fetch model errors
        /// </summary>
        /// <param name="modelState"></param>
        /// <returns></returns>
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
