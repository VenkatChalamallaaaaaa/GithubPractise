using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models.Blogs; 

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IGetAllArticlesRepository
    {
        Task<IEnumerable<BlogModel>> GetCurrentArticles(string Cnt);

        Task<int> BlogSubscriberEmail(InsertBlogsubscriberEmail blogsubEmail);

        Task<int> BlogComments(InsertBlogComments blogComments);

        Task<IEnumerable<BlogModel>> GetArticleDetails(string IP, string TypeofView, string BId, string useragent, string refer);

        
    }
}
