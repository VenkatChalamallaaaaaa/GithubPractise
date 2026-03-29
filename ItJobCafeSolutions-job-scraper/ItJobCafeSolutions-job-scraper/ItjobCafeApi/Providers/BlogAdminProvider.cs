using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models.Blogs;

namespace ItjobCafeApi.Providers
{
    
    public class BlogAdminProvider:IBlogAdminProvider 
    {
        private IBlogAdminRepository _repo;
        public BlogAdminProvider(IBlogAdminRepository repo)
        {
            _repo = repo;
        }
        public int PostArticleAdmin(BlogsAdminModel blogsAdminModel)
        {
            return _repo.PostArticleAdmin(blogsAdminModel).Result;
        }

        public int  DeleteArticle(int Sno)
        {

            return _repo.DeleteArticle(Sno);



        }

    }
}