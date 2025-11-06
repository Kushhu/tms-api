// <copyright file="ForbiddenRequestException.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>1-05-2024</date>
// <summary>Exception Handler Middleware</summary>

namespace School.Core.Exceptions
{
    /// <summary>
    /// Exception thrown when a request is forbidden.
    /// </summary>
    public class ForbiddenRequestException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ForbiddenRequestException"/> class.
        /// </summary>
        public ForbiddenRequestException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ForbiddenRequestException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ForbiddenRequestException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ForbiddenRequestException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception, or a null reference if no inner exception is specified.</param>
        public ForbiddenRequestException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
