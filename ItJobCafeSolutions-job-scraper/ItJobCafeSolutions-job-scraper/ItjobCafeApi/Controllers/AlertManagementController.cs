using ItjobCafeApi.FeedsData.Entities;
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
    [RoutePrefix("api/AlertManagement")]
    public class AlertManagementController : ApiController
    {
        private IDashBoardProvider _provider;
        public AlertManagementController(IDashBoardProvider provider)
        {
            _provider = provider;
        }


        [Route("CreateJobPost")]
        [HttpPost]
        public HttpResponseMessage CreateJobPost(DiceTrackerModel diceTrackModel)
        {
            try
            {

                var result = _provider.AddDicePost(diceTrackModel);
                if (result)
                {
                    return Request.CreateResponse<bool>(HttpStatusCode.OK, result);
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
        public HttpResponseMessage UpdateJobPost(DiceTrackerModel jobPostModel)
        {
            try
            {
                
                var result = _provider.EditDicePost(jobPostModel);
                if (result)
                {
                    return Request.CreateResponse<bool>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetDicePost")]
       
        public HttpResponseMessage Get(int sno)
        {
            try
            {
                var liveClicks = _provider.GetDiceJobPost(sno);
                if (liveClicks != null)
                {
                    return Request.CreateResponse<DiceTrackerModel>(HttpStatusCode.OK, liveClicks);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetDiceTracks")]       
        public HttpResponseMessage Get()
        {
            try
            {
                var liveClicks = _provider.GetDiceJobPosts();
                if (liveClicks != null)
                {
                    return Request.CreateResponse<List<DiceTrackerModel>>(HttpStatusCode.OK, liveClicks);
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
