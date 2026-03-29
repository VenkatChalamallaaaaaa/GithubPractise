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
    [RoutePrefix("api/ProfileSearch")]
    public class ProfileSearchController : ApiController
    {
        private IProfileSearchProvider _provider;
        public ProfileSearchController(IProfileSearchProvider provider)
        {
            _provider = provider;
        }

        [HttpGet]
        [Route("GetResumes")]        
        public HttpResponseMessage GetResumes(string Keyword, string Location)
        {

            try
            {
                var Resumes = _provider.GetResumes(Keyword, Location);
                if (Resumes != null)
                {
                    if (Resumes.Count == 0)
                    {
                        return Request.CreateResponse<List<ProfilesSearchModel>>(HttpStatusCode.OK, new List<ProfilesSearchModel>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<ProfilesSearchModel>>(HttpStatusCode.OK, Resumes);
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


        [Route("DownloadResume")]
        [HttpGet]
        public HttpResponseMessage DownloadResume(string ResumeIdentity)
        {

            try
            {
                var result = _provider.GetDetailResume(ResumeIdentity);
                if (result != null)
                {
                    return Request.CreateResponse<ProfilesSearchModel>(HttpStatusCode.OK, result);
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
