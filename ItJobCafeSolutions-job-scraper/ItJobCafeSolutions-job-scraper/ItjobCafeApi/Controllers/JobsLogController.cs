using ItjobCafeApi.FeedsData.Entities;
using ItjobCafeApi.Models;
using ItjobCafeApi.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ItjobCafeApi.Controllers
{
    public class JobsLogController : ApiController
    {
         private IDashBoardProvider _provider;
         public JobsLogController(IDashBoardProvider provider)
        {
            _provider = provider;
        }

        public HttpResponseMessage Get(string day)
        {
            try
            {
                var liveClicks = _provider.GetJobsClicksInformation(day);
                if (liveClicks != null)
                {
                    return Request.CreateResponse<List<SourceGroup>>(HttpStatusCode.OK, liveClicks);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
            
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound,ex.Message);
            }
        }  
    }
}
