using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.Blogs;
using ItjobCafeApi.Providers; 

namespace ItjobCafeApi.Providers
{
    public class GetAllArticlesProvider : IGetAllArticlesProvider
    {
        private IGetAllArticlesRepository _repo;
        public GetAllArticlesProvider(IGetAllArticlesRepository repo)
        {
            _repo = repo;
        }
        public List<BlogModel> GetCurrentArticles(string  Cnt)
        {
            //var Articles = _repo.GetCurrentArticles(Cnt).Result.ToList<GetallArticlesModel>();
            //return Articles;

            return _repo.GetCurrentArticles(Cnt).Result.ToList<BlogModel>();

        }

        public int BlogSubscriberEmail(InsertBlogsubscriberEmail blogsubEmail)
        {
            return _repo.BlogSubscriberEmail(blogsubEmail).Result;
        }

        public int BlogComments(InsertBlogComments blogComments)
        {
            return _repo.BlogComments(blogComments).Result;
        }

        public List<BlogModel> GetArticleDetails(string IP, string Type, string BId,string useragent,string refer)
        {
            //var Articles = _repo.GetArticleDetails(IP, Type, BId, out  Status).Result.ToList<GetallArticlesModel>();
            //return Articles;

            return _repo.GetArticleDetails(IP, Type, BId,useragent,refer).Result.ToList<BlogModel>();



        }


    }
}