using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models.Blogs; 

namespace ItjobCafeApi.Providers
{
    public interface IGetArticlesDetailsProvider
    {
        List<BlogModel> GetArticleDetails(string IP, string Type, string BId);

        
    }
}
