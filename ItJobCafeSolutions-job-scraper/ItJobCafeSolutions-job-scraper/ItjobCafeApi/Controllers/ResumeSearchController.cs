using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ItjobCafeApi.Models;
using ItjobCafeApi.Providers;


namespace ItjobCafeApi.Controllers
{
    [RoutePrefix("api/ResumeSearch")]
    public class ResumeSearchController : ApiController
    {
        private IResumeSearchProvider _provider;

        public ResumeSearchController(IResumeSearchProvider provider)
        {
            _provider = provider;
        
        }
        [HttpGet]
        public HttpResponseMessage Get(string keyword,string State)
        {
            try
            {
                //var livejobs = _provider.GetResumes(Userid, keyword, ExcludeKeyword, State, WillingtoRelocate, WorkAuth, Telecom, EmpType, Days, Education);

                var livejobs = _provider.Resumes(keyword, State);
                if (livejobs != null)
                {
                    if (livejobs.Count == 0)
                    {
                        return Request.CreateResponse<List<ResumeSearchModel>>(HttpStatusCode.OK, new List<ResumeSearchModel>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<ResumeSearchModel>>(HttpStatusCode.OK, livejobs);
                    }
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }
        [Route("GetStates")]
        public HttpResponseMessage GetStates()
        {
            try
            {
                var States = _provider.GetStates();
                if (States != null)
                {
                    if (States.Count == 0)
                    {
                        return Request.CreateResponse<List<StateModel>>(HttpStatusCode.OK, new List<StateModel>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<StateModel>>(HttpStatusCode.OK, States);
                    }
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
