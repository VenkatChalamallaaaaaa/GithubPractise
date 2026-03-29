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
    public class JobsDetailController : ApiController
    { 
        
        private IDashBoardProvider _provider;

        public JobsDetailController(IDashBoardProvider provider)
        {
            _provider = provider;
        }

        public HttpResponseMessage Get()
        {
           return new HttpResponseMessage();
        }

        public HttpResponseMessage Get(string id)
        {
            try
            {
                var livejobs = _provider.GetJobDetail(1,id);
                if (livejobs != null)
                {
                    return Request.CreateResponse<JobMaster>(HttpStatusCode.OK, livejobs);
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
