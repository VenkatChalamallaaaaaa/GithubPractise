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
    [RoutePrefix("api/Blogs")]
    public class BlogsController : ApiController
    {

        private IGetAllArticlesProvider _provider;
        public BlogsController(IGetAllArticlesProvider provider)
        {

            _provider = provider;
        } 

       [HttpGet]      
       [Route("GetBlogs")]
        public HttpResponseMessage GetBlogs(string Cnt)
        {

            try
            {
                var Articles = _provider.GetCurrentArticles(Cnt);
                if (Articles != null)
                {
                    if (Articles.Count == 0)
                    {
                        return Request.CreateResponse<List<BlogModel>>(HttpStatusCode.OK, new List<BlogModel>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<BlogModel>>(HttpStatusCode.OK, Articles);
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


        [HttpGet]
        //[Route("GetBlogDetail/{Bid?}")]
        //[Route("GetBlogDetail/{IP}/{Type}/{Bid}")]
         [Route("GetBlogDetail")]
        public HttpResponseMessage GetBlogDetail(string IP, string Type, string BId,string useragent="",string refer="")
        {

            try
            {
                var Article = _provider.GetArticleDetails(IP, Type, BId,useragent,refer);
                var blog = Article.FirstOrDefault(x => x.Sno ==Convert.ToInt32(BId));
                if (Article != null)
                {
                    if (Article.Count == 0)
                    {
                        return Request.CreateResponse<BlogModel>(HttpStatusCode.OK, new BlogModel());
                    }
                    else
                    {
                        return Request.CreateResponse<BlogModel>(HttpStatusCode.OK, blog);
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
        [Route("BlogSubscriberEmail")]
        [HttpPost]
        public HttpResponseMessage Post(InsertBlogsubscriberEmail value)
        {
            try
            {
                var result = _provider.BlogSubscriberEmail(value);
                if (result != 0)
                {
                    return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


        [Route("BlogComments")]
        [HttpPost]
        public HttpResponseMessage Post(InsertBlogComments value)
        {
            try
            {
                var result = _provider.BlogComments(value);
                if (result != 0)
                {
                    return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }




    }
}
