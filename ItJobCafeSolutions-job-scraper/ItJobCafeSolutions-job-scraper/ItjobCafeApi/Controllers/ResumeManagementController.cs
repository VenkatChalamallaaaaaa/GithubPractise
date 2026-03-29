using ItjobCafeApi.Models.ResumeManagement;
using ItjobCafeApi.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ItjobCafeApi.Controllers
{
    [RoutePrefix("api/ResumeManagement")]
    public class ResumeManagementController : ApiController
    {
        private IResumeManagementProvider _provider;
        public ResumeManagementController(IResumeManagementProvider provider)
        {
            _provider = provider;
        }

        public HttpResponseMessage Get(string username)
        {
            try
            {
                var livejobs = _provider.PendingResumes(username);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<ResumeUploadModel>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }
        [Route("GetResumeDetails")]
        public HttpResponseMessage GetResumeDetails(int sno)
        {
            try
            {
                var resumeInfo = _provider.GetResumeInfo(sno);
                if (resumeInfo != null)
                {
                    return Request.CreateResponse<ResumeTextModel>(HttpStatusCode.OK, resumeInfo);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetUploadCount")]
        public HttpResponseMessage GetUploadCount(string user)
        {
            try
            {
                var resumeInfo = _provider.GetUploadCount(user);               
                return Request.CreateResponse<int>(HttpStatusCode.OK, resumeInfo);             

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        public HttpResponseMessage Post(ResumeUploadModel resume)
        {
            try
            { 
                var resumeInfo = _provider.UpdateResume(resume);                
                return Request.CreateResponse<bool>(HttpStatusCode.OK, resumeInfo);
                
                //else

                //    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

    }
}
