using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models.Blogs;  

namespace ItjobCafeApi.Providers
{
   public interface IGetAllArticlesProvider
    {
       List<BlogModel> GetCurrentArticles(string Cnt);

        int BlogSubscriberEmail(InsertBlogsubscriberEmail blogsubEmail);

        int BlogComments(InsertBlogComments blogComments);

        List<BlogModel> GetArticleDetails(string IP, string Type, string BId, string useragent, string refer);

    }

   
}
