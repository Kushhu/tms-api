using System.Net;

namespace School.Data.Responses
{
    public class Response<T> where T : class
    {
        public bool IsSuccess { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string? StatusMessage { get; set; }
        public string? Message { get; set; }
        public T? Model { get; set; }

        public Response()
        {
            IsSuccess = true;
            StatusCode = HttpStatusCode.OK;
            StatusMessage = nameof(HttpStatusCode.OK);
        }

        public Response(HttpStatusCode httpStatusCode)
        {
            IsSuccess = true;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
        }

        public Response(bool isSuccess, HttpStatusCode httpStatusCode)
        {
            IsSuccess = isSuccess;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
        }

        public Response(bool isSuccess, HttpStatusCode httpStatusCode, string message)
        {
            IsSuccess = isSuccess;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
            Message = message;
        }

        public Response(bool isSuccess, HttpStatusCode httpStatusCode, string message, T model)
        {
            IsSuccess = isSuccess;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
            Message = message;
            Model = model;
        }

        public Response(bool isSuccess, HttpStatusCode httpStatusCode, T model)
        {
            IsSuccess = isSuccess;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
            Model = model;
        }
    }

    public class Response
    {
        public bool IsSuccess { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string? StatusMessage { get; set; }
        public string? Message { get; set; }
        public object? Model { get; set; }

        public Response()
        {
            IsSuccess = true;
            StatusCode = HttpStatusCode.OK;
            StatusMessage = nameof(HttpStatusCode.OK);
        }

        public Response(HttpStatusCode httpStatusCode)
        {
            IsSuccess = true;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
        }

        public Response(HttpStatusCode httpStatusCode, string message)
        {
            IsSuccess = true;
            StatusCode = httpStatusCode;
            StatusMessage = message;
        }

        public Response(bool isSuccess, HttpStatusCode httpStatusCode)
        {
            IsSuccess = isSuccess;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
        }
        public Response(bool isSuccess, HttpStatusCode httpStatusCode, string message)
        {
            IsSuccess = isSuccess;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
            Message = message;
        }
        public Response(bool isSuccess, HttpStatusCode httpStatusCode, string message, object model)
        {
            IsSuccess = isSuccess;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
            Message = message;
            Model = model;
        }

        public Response(bool isSuccess, HttpStatusCode httpStatusCode, object model)
        {
            IsSuccess = isSuccess;
            StatusCode = httpStatusCode;
            StatusMessage = httpStatusCode.ToString();
            Model = model;
        }
    }
}
