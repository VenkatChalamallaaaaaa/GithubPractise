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
    public class CurrentJobInfoController : ApiController
    {
         private IDashBoardProvider _provider;
         public CurrentJobInfoController(IDashBoardProvider provider)
         {
             _provider = provider;
         }

         public HttpResponseMessage Get()
         {
             try
             {
                 var livejobs = _provider.GetCurrentJobs(1);
                 if (livejobs != null)
                 {
                     return Request.CreateResponse<List<JobMaster>>(HttpStatusCode.OK, livejobs);
                 }
                 else

                     return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

             }
             catch (Exception ex)
             {
                 return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
             }
         }  
    }
}
