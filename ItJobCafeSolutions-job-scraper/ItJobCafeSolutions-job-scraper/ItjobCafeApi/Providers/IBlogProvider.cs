using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItjobCafeApi.Providers
{
    public  interface IBlogProvider
    {

        List<BlogsMaster> insertBlogArticles(BlogsMaster blog);
    }
}
