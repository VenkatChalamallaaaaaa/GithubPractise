using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models.Blogs;
using ItjobCafeApi.Providers;
using ItjobCafeApi.Models;
using ItjobCafeApi.FeedsData.Repositories;  

namespace ItjobCafeApi.Providers
{
    
    public class GetIndividualArticleDetailsProvider:IGetArticlesDetailsProvider        
    {
        private IGetArticlesDetailsRepository _repo;

        public GetIndividualArticleDetailsProvider(IGetArticlesDetailsRepository repo)
        {
            _repo = repo;
        }
       


        public List<BlogModel> GetArticleDetails(string IP, string Type, string BId)
        {
            //var Articles = _repo.GetArticleDetails(IP, Type, BId, out  Status).Result.ToList<GetallArticlesModel>();
            //return Articles;

            return _repo.GetArticleDetails(IP,Type,BId).Result.ToList<BlogModel>();

            

        }



       

    }
}