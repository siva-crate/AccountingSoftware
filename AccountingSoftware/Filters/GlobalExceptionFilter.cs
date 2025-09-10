using AccountingSoftware.Models.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Filters;
using WebGrease.Css.Ast;

namespace AccountingSoftware.Filters
{
    public class GlobalExceptionFilter : ExceptionFilterAttribute
    {

        public override void OnException(HttpActionExecutedContext context)
        {
            HttpStatusCode status = HttpStatusCode.InternalServerError;
            object errorResponse;

            if (context.Exception is ChartOfAccountsException caoEx)
            {
                status = caoEx.StatusCode;
                errorResponse = new
                {
                    success = false,
                    message = caoEx.Message,
                    details = caoEx.ErrorDetails
                };
            }
            else
            {
                errorResponse = new
                {
                    success = false,
                    message = "An unexpected error occurred.",
                    details = context.Exception.Message
                };
            }

            context.Response = context.Request.CreateResponse(status, errorResponse);
        }


    }
}