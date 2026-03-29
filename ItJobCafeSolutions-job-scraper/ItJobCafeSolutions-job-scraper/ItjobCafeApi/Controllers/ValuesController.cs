using ItjobCafeApi.FeedsData.Repositories;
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
    public class ValuesController : ApiController
    {
        private IDashBoardProvider _provider;

        public ValuesController(IDashBoardProvider provider)
        {
            _provider = provider;
        }
        public IHttpActionResult Get()
        {
            try
            {
               var livejobs = _provider.GetLiveJobs();
                if (livejobs != null)
                {
                    
                    return Ok(livejobs);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }  
      
    
     
    }
}
