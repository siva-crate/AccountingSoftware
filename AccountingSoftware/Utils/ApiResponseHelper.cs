using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;

namespace AccountingSoftware.Utils
{
    public static class ApiResponseHelper
    {
        public static IHttpActionResult Success<T>(T data)
        {
            return new ResponseMessageResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ObjectContent(typeof(object), new { success = true,  data },
                    GlobalConfiguration.Configuration.Formatters.JsonFormatter)
                });
        }

        public static IHttpActionResult Error(string message, HttpStatusCode statusCode)
        {
            return new ResponseMessageResult(
                new HttpResponseMessage(statusCode)
                {
                    Content = new ObjectContent(typeof(object), new { success = false, message },
                    GlobalConfiguration.Configuration.Formatters.JsonFormatter)
                });
        }
    }

}