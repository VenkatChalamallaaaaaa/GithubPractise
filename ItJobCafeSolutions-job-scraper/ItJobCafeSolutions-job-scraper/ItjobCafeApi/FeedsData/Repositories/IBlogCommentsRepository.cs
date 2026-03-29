using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models;


namespace ItjobCafeApi.FeedsData.Repositories
{
    public  interface IBlogCommentsRepository
    {
        Task<int> BlogSubscriberEmail(BlogsubscriberInsert blogsubEmail);

        Task<int> BlogComments(BlogCommentsModel blogComments);



    }
}
