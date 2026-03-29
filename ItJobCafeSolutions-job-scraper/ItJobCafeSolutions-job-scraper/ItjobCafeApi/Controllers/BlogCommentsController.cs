using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ItjobCafeApi.Providers;
using ItjobCafeApi.Models.Blogs;
using System.IO;
using System.Configuration;


namespace ItjobCafeApi.Controllers
{
    [RoutePrefix("api/BlogCommentsController")]
    public class BlogCommentsController : ApiController
    {
        private readonly IBlogCommentsProvider  _provider;
        public BlogCommentsController(IBlogCommentsProvider provider)
        {
            _provider = provider;
        }

        [HttpPost]
        [Route("BlogSubscriberEmail")]
        public HttpResponseMessage BlogSubscriberEmail(Models.BlogsubscriberInsert blogsubEmail)
        {
            try
            {

                var result = _provider.BlogSubscriberEmail(blogsubEmail);
                if (result != 0)
                {
                    return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);

            }

        }

        public HttpResponseMessage BlogComments(Models.BlogCommentsModel blogcomments)
        {
            try
            {

                var result = _provider.BlogComments(blogcomments);
                if (result != 0)
                {
                    return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);

            }

        }




    }
}
