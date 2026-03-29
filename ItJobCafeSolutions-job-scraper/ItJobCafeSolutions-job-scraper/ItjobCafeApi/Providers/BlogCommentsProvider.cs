using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models;
using ItjobCafeApi.Providers;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models.Blogs;


namespace ItjobCafeApi.Providers
{
    public class BlogCommentsProvider :IBlogCommentsProvider 
    {
        private IBlogCommentsRepository  _repo;
        public BlogCommentsProvider(IBlogCommentsRepository repo)
        {
            _repo = repo;
        }

        public int BlogComments(BlogCommentsModel blogcomments)
        {
            throw new NotImplementedException();
        }

        public int BlogSubscriberEmail(Models.BlogsubscriberInsert blogsubEmail)
        {
            return _repo.BlogSubscriberEmail(blogsubEmail).Result;
        }
    }
}