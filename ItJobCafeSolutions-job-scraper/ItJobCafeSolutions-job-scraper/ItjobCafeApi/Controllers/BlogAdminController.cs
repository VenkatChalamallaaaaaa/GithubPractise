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
   [RoutePrefix("api/BlogAdmin")]
    public class BlogAdminController : ApiController
    {
       
        private readonly IBlogAdminProvider _provider;
        public BlogAdminController(IBlogAdminProvider provider)
        {
            _provider = provider;
        }

        [HttpPost]
       [Route("PostArticleFromAdmin")]
        public HttpResponseMessage PostArticleFromAdmin(BlogsAdminModel blogsAdminModel)
        {
            try
            {
           
                var result = _provider.PostArticleAdmin(blogsAdminModel);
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



        [HttpGet]
        [Route("DeleteArticle")]
        public HttpResponseMessage DeleteArticle(int Sno)
        {
            try
            {

                var result = _provider.DeleteArticle(Sno);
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
