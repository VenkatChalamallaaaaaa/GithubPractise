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
    [RoutePrefix("api/JobPost")] 
    public class JobPostController : ApiController
    {
        private IJobPostProvider _provider;
        public JobPostController(IJobPostProvider provider)
        {
            _provider = provider;
        }

        [Route("CreateJobPost")]
        [HttpPost]
      
        public HttpResponseMessage CreateJobPost(JobPostModel jobPostModel)
        {
            try
            {
                
                var result = _provider.CreateJobPost(jobPostModel);
                if (result != 0)
                {
                    return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("SoftPropost")]
        [HttpPost]

        public HttpResponseMessage SoftPropost(JobMaster jobPostModel)
        {
            try
            {

                var result = _provider.DirectjobPost(jobPostModel);
                if (result != 0)
                {
                    return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


        [Route("UpdateJobPost")]
        [HttpPost]
        public HttpResponseMessage UpdateJobPost(JobPostModel jobPostModel)
        {
            try
            {

                var result = _provider.UpdateJobPost(jobPostModel);
                if (result != 0)
                {
                    return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetPostingJobs")]
        [HttpGet]

        public HttpResponseMessage GetPostingJobs(string userid)
        {
            try
            {
                var result = _provider.GetJobPosts(userid);
                if (result!=null)
                {
                    return Request.CreateResponse<List<JobPostModel>>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Exception in Getting Records");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetJobDetail")]
        [HttpGet]

        public HttpResponseMessage GetJobDetail(string jobRefId)
        {
            try
            {
                var result = _provider.GetJobDetail(jobRefId);
                if (result != null)
                {
                    return Request.CreateResponse<JobPostModel>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Exception in Getting Records");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }
        


    }
}
