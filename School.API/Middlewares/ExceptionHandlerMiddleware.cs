// <copyright file="ExceptionHandlerMiddleware.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>1-05-2024</date>
// <summary>Exception Handler Middleware</summary>

using Newtonsoft.Json;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Responses;
using School.Tenant.Service;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace School.API.Extentions.Middlewares
{
    /// <summary>
    /// This class contains the exception handler delegate.
    /// Exception handler catch all the unhandled exception throught the application.
    /// </summary>
    public class ExceptionHandlerMiddleware
    {
        private const string JsonContentType = "application/json";
        private readonly RequestDelegate _requestDelegate;
        private readonly IErrorLogService _errorLogService;
        private readonly JsonSerializerSettings _serializerSettings;

        /// <summary>
        /// Constructor of the ExceptionHandlerMiddleware
        /// </summary>
        /// <param name="requestDelegate"></param>
        /// <param name="errorLogService"></param>
        public ExceptionHandlerMiddleware(RequestDelegate requestDelegate, IErrorLogService errorLogService)
        {
            _requestDelegate = requestDelegate;
            _errorLogService = errorLogService;
            _serializerSettings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented
            };
        }

        /// <summary>
        /// Request Delegate
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _requestDelegate(context);
            }
            catch (Exception exception)
            {
                var httpStatusCode = await ConfigurateExceptionTypes(exception);

                // set http status code and content type
                context.Response.StatusCode = (int)httpStatusCode;
                context.Response.ContentType = JsonContentType;

                // writes / returns error model to the response
                await context.Response.WriteAsync(
                    JsonConvert.SerializeObject(new Response<ErrorLog>
                    {
                        IsSuccess = Status.Failed,
                        Message = exception.Message,
                        StatusCode = httpStatusCode,
                        StatusMessage = httpStatusCode.ToString(),
                        Model = null
                    }, _serializerSettings));

                //context.Response.Headers.Clear();
            }
        }

        /// <summary>
        /// Configure the exception types
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        private async Task<HttpStatusCode> ConfigurateExceptionTypes(Exception exception)
        {
            HttpStatusCode httpStatusCode;

            switch (exception)
            {
                case var _ when exception is ValidationException:
                    httpStatusCode = HttpStatusCode.BadRequest;
                    break;
                case var _ when exception is InvalidOperationException:
                    httpStatusCode = HttpStatusCode.OK;
                    break;
                case var _ when exception is KeyNotFoundException:
                    httpStatusCode = HttpStatusCode.OK;
                    break;
                case var _ when exception is UnauthorizedAccessException:
                    httpStatusCode = HttpStatusCode.Unauthorized;
                    break;
                default:
                    await _errorLogService.LogExceptionAsync(exception);
                    httpStatusCode = HttpStatusCode.InternalServerError;
                    break;
            }

            return httpStatusCode;
        }
    }
}
