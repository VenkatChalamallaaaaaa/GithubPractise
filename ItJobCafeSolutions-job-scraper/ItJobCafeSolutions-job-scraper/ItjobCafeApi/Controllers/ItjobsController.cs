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
    public class ItjobsController : ApiController
    {
        private IDashBoardProvider _provider;

        public ItjobsController(IDashBoardProvider provider)
        {
            _provider = provider;
        }

        public HttpResponseMessage Get()
        {
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        public HttpResponseMessage Get(string id,string source)
        {
            try
            {

                var livejobs = _provider.GetJobDetail(Convert.ToInt16(source),id);

                if (livejobs != null)
                {
                    return Request.CreateResponse<JobMaster>(HttpStatusCode.OK, livejobs);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }       
    }
}
