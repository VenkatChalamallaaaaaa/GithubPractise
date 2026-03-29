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
   
    public class EmailTrackController : ApiController
    {
        private ILoggerProvider _provider;
        public EmailTrackController(ILoggerProvider provider)
        {
            _provider = provider;
        }

        public HttpResponseMessage Post(EmailTrackModel logModel)
        {
            try
            {
                var result = _provider.CreateEmailTrack(logModel);
                if (result != 0)
                {
                    return Request.CreateResponse(HttpStatusCode.OK);
                }
                
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }
    }

   
}
