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
    [RoutePrefix("api/JobSearch")]
    public class JobSearchController : ApiController
    {
        private IJobSearchProvider _provider;
        public JobSearchController(IJobSearchProvider provider)
        {
            _provider = provider;
        }
        public HttpResponseMessage Get(string jobcategory="",string keywords = "", string location = "")
        {
            try
            { location = "All";
                var livejobs = _provider.GetSearchJobs(!string.IsNullOrEmpty(jobcategory)?jobcategory:"", keywords, location);
                if (livejobs != null)
                {
                    if (livejobs.Count == 0)
                    {
                        return Request.CreateResponse<List<JobMaster>>(HttpStatusCode.OK, new List<JobMaster>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<JobMaster>>(HttpStatusCode.OK, livejobs);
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
        [Route("GetJobTitle")]
        public HttpResponseMessage GetJobTitle(string KeyWord)
        {

            try
            {
                var States = _provider.GetJobTitles(KeyWord);
                if (States != null)
                {
                    if (States.Count == 0)
                    {
                        return Request.CreateResponse<List<JobTitleModel>>(HttpStatusCode.OK, new List<JobTitleModel>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<JobTitleModel>>(HttpStatusCode.OK, States);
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

        [Route("GetJobDetail")]
        public HttpResponseMessage GetJobDetail(string JobId)
        {

            try
            {
                var jobDetail = _provider.GetJobDetail(JobId);
                if (jobDetail != null)
                {
                    return Request.CreateResponse<JobDetail>(HttpStatusCode.OK, jobDetail);
                }
                else
                {
                    return Request.CreateResponse<JobDetail>(HttpStatusCode.OK, new JobDetail());

                }
                
            }
            catch (Exception ex)
            {
                return Request.CreateResponse<JobDetail>(HttpStatusCode.OK, new JobDetail());
            }
        }

    }


}
