using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models.Blogs; 

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IBlogAdminRepository
    {
        Task<int> PostArticleAdmin(BlogsAdminModel blogsAdminModel);


        // Task<IEnumerable<BlogsAdminModel>>DeleteArticle(int Sno);

         int DeleteArticle(int Sno);

    }
}
