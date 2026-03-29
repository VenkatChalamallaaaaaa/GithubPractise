using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.Blogs; 

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IGetArticlesDetailsRepository
    {

       // List<GetallArticlesModel> GetArticleDetails(string IP, string Type, string BId, out String Status);

        Task<IEnumerable<BlogModel>> GetArticleDetails(string IP, string TypeofView, string BId);


    }
}
