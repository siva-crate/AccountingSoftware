using AccountingSoftware.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace AccountingSoftware.Models.Exceptions
{
    public class ChartOfAccountsException : Exception
    {
        public HttpStatusCode StatusCode { get; set; }
        public object ErrorDetails { get; set; }

        public ChartOfAccountsException(string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest, object errorDetails = null) : base(message)
        {
            StatusCode = statusCode;
            ErrorDetails = errorDetails;
        }
    }
}