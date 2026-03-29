using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ItjobCafeApi.Providers;
using ItjobCafeApi.Models.Blogs;    

namespace ItjobCafeApi.Controllers
{
     [RoutePrefix("api/ArticleDetails")]
    public class ArticleDetailsController : ApiController
    {
         private IGetArticlesDetailsProvider  _provider;
         public ArticleDetailsController(IGetArticlesDetailsProvider provider)
        {

            _provider = provider;
        }
          
         

         [Route("ArticleDetails")]
         public HttpResponseMessage Get(string Ip, string TypeofView, string Bid)
         {
             try
             {
                 var livejobs = _provider.GetArticleDetails(Ip, TypeofView, Bid);
                 if (livejobs != null)
                 {
                     if (livejobs.Count == 0)
                     {
                         return Request.CreateResponse<List<BlogModel>>(HttpStatusCode.OK, new List<BlogModel>());
                     }
                     else
                     {
                         return Request.CreateResponse<List<BlogModel>>(HttpStatusCode.OK, livejobs);
                     }
                 }
                 else

                     return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
             }
             catch (Exception ex)
             {
                 return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
             }
         }






     
     
     
     }

}
