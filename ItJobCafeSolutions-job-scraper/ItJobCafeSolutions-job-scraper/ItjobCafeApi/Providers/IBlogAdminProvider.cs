using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models.Blogs; 



namespace ItjobCafeApi.Providers
{
    public interface IBlogAdminProvider
    {
        int PostArticleAdmin(BlogsAdminModel blogsAdminModel);
        //List<BlogsAdminModel> DeleteArticle(int Sno);
        int DeleteArticle(int Sno);


    }

  

}
