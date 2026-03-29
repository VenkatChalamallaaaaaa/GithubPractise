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
    [RoutePrefix("api/JobSeeker")]
    public class JobSeekerController : ApiController
    {
        private IJobSeekerProvider _provider;
        public JobSeekerController(IJobSeekerProvider provider)
        {
            _provider = provider;
        }

        [Route("CreateContact")]
        [HttpPost]
        public HttpResponseMessage CreateContact(ContactModel contactModel)
        {
            try
            {
                var result = _provider.CreateContact(contactModel);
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

        // [Route("CreateJobSeeker")]
        [HttpPost]
        public HttpResponseMessage Post([FromBody]JobSeekerModel value)
        {
            try
            {
                var result = _provider.CreateJobSeeker(value);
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

        [Route("Register")]
        public HttpResponseMessage Post([FromBody]JobseekerRegistration values)
        {

            try
            {
                var result = _provider.CreateJobSeekerReg(values);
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




        [HttpGet]
        [Route("EditJsDetails")]
        public HttpResponseMessage GetJobseekerDetails(string userid)
        {

            try
            {
                var jsDetail = _provider.GetJobseekerDetails(userid);
                if (jsDetail != null)
                {
                    return Request.CreateResponse<JobseekerRegistration>(HttpStatusCode.OK, jsDetail);
                }
                else
                {
                    return Request.CreateResponse<JobseekerRegistration>(HttpStatusCode.OK, new JobseekerRegistration());

                }

            }
            catch (Exception ex)
            {
                return Request.CreateResponse<JobseekerRegistration>(HttpStatusCode.OK, new JobseekerRegistration());
            }
        }


        [HttpGet]
        [Route("GetDashboard")]
        public HttpResponseMessage GetDashboard(string userid)
        {

            try
            {
                var jsDetail = _provider.GetDashboard(userid);
                if (jsDetail != null)
                {
                    return Request.CreateResponse<DashboardModel>(HttpStatusCode.OK, jsDetail);
                }
                else
                {
                    return Request.CreateResponse<DashboardModel>(HttpStatusCode.OK, new DashboardModel());

                }

            }
            catch (Exception ex)
            {
                return Request.CreateResponse<JobseekerRegistration>(HttpStatusCode.OK, new JobseekerRegistration());
            }
        }

        [Route("EditsDetails")]
        [HttpPut]
        public HttpResponseMessage ModifyResumeDetails(ResumeDetail values)
        {

            try
            {
                var result = _provider.ModifyResumeDetails(values);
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


        [Route("DelteteResumeDetail")]
        public HttpResponseMessage DelteteResumeDetail(ResumeDetail values)
        {

            try
            {
                var result = _provider.DelteteResumeDetail(values.RefId);
                if (result != null)
                {
                    return Request.CreateResponse<ResumeDetail>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }









        [Route("AddResume")]
        public HttpResponseMessage Addresume(ResumeDetail values)
        {

            try
            {
                var result = _provider.Addresume(values);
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



        [Route("UpdateJsDetails")]
        [HttpPut]
        public HttpResponseMessage UpdateJSDetails(JobseekerRegistration values)
        {

            try
            {
                var result = _provider.UpdateJSDetails(values);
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


        [Route("UpdateResDetails")]
        [HttpGet]
        public HttpResponseMessage UpdateResumeDetails(string RefId)
        {

            try
            {
                var result = _provider.GetResumeDetail(RefId);
                if (result != null)
                {
                    return Request.CreateResponse<ResumeDetail>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }



      






        [Route("DelteteResumeDetail")]
        public HttpResponseMessage Put(string RefId)
        {

            try
            {
                var result = _provider.DelteteResumeDetail(RefId);
                if (result != null)
                {
                    return Request.CreateResponse<ResumeDetail>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }





        [Route("DownloadResume")]
        [HttpGet]
        public HttpResponseMessage DownloadResume(string  JobRefId)
        {

            try
            {
                var result = _provider.GetResumeDetail(JobRefId);
                if (result != null)
                {
                    return Request.CreateResponse<ResumeDetail>(HttpStatusCode.OK, result);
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
    