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
    public class JobsLoggerController : ApiController
    {
        private ILoggerProvider _provider;
        public JobsLoggerController(ILoggerProvider provider)
        {
            _provider = provider;
        }
        public HttpResponseMessage Post(LogModel logModel)
        {
            try
            {
                var result = _provider.CreateJobLog(logModel);
                if (result != 0)
                {
                    return Request.CreateResponse<List<JobMaster>>(HttpStatusCode.OK, new List<JobMaster>());
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }
    }
}
