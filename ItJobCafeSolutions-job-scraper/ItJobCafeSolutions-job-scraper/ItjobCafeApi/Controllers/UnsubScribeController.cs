using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ItjobCafeApi.Providers;
using ItjobCafeApi.Models;
using System.IO;
using System.Configuration;
namespace ItjobCafeApi.Controllers
{
    [RoutePrefix("api/Home")]
    public class UnsubScribeController : ApiController
    {
        private readonly IUnSubScribeProvider  _provider;
        public UnsubScribeController(IUnSubScribeProvider  provider)
        {
            _provider = provider;
        }
        [HttpPost]
        [Route("Unsubscribe")]
        public HttpResponseMessage UnsubscibeEmailInsert(UnsubscribeModel unsubscribeModel)
        {
            try
            {

                var result = _provider.UnsubscibeEmailInsert(unsubscribeModel);
                if (result != 0)
                {
                    return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);

            }

        }

        [Route("GetReasons")]
        public HttpResponseMessage GetReasons()
        {
            try
            {
                var Reasons = _provider.GetReasons();
                if (Reasons != null)
                {
                    if (Reasons.Count == 0)
                    {
                        return Request.CreateResponse<List<UnSubReasonsModel>>(HttpStatusCode.OK, new List<UnSubReasonsModel>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<UnSubReasonsModel>>(HttpStatusCode.OK, Reasons);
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
