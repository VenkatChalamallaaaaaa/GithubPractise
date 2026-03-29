using ItjobCafeApi.FeedsData.Entities;
using ItjobCafeApi.Models;
using ItjobCafeApi.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ItjobCafeApi.Controllers
{
    [RoutePrefix("api/Jobboard")]
    public class JobboardController : ApiController
    {
        private IDashBoardProvider _provider;
        public JobboardController(IDashBoardProvider provider)
        {
            _provider = provider;
        }


        public HttpResponseMessage Get()
        {
            try
            {
                var livejobs = _provider.GetLiveJobs();
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<JobStats>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
            
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound,ex.Message);
            }
        }


        [Route("GetDailyReport")]
        public HttpResponseMessage GetDailyReport(string month,string source)
        {
            try
            {
                var dailyReport =  _provider.GetDailyReports(month, source);
                if (dailyReport != null)
                {
                    return Request.CreateResponse<List<DailyReportModel>>(HttpStatusCode.OK, dailyReport);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


        [Route("GetClicksInfo")]
        public async Task<HttpResponseMessage> GetClicksInfo(string day)
        {
            try
            {
                var livejobs =await _provider.GetJobLogDetails(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<LoggerDetails>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetcpcInfo")]
        public  HttpResponseMessage GetcpcInfo(string day)
        {
            try
            {
                var livejobs =  _provider.GetCPCReport(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<CpcReport>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetClickInfo")]
        public HttpResponseMessage GetClickInfo(string day)
        {
            try
            {
                var livejobs = _provider.GetCPCReport(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<CpcReport>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


        [Route("GetCompanyClicksInfo")]
        public async Task<HttpResponseMessage> GetCompanyClicksInfo(string day)
        {
            try
            {
                var livejobs = await _provider.GetCompanyLogDetails(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<LogCompany>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetTrafficSource")]
        public HttpResponseMessage GetTrafficSource(string day)
        {
            try
            {
                var livejobs = _provider.GetJobsClicksInformation(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<SourceGroup>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetRevenueSources")]
        public HttpResponseMessage GetRevenueSources(string day)
        {
            try
            {
                var livejobs = _provider.RevenueSources(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<RevenueSource>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [Route("GetTrafficModels")]
        public HttpResponseMessage GetTrafficModels(string day)
        {
            try
            {
                var livejobs = _provider.GetTrafficModels(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<TrafficModel>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


        [Route("GetLogDetails")]
        public HttpResponseMessage GetLogDetails(string day)
        {
            try
            {
                var livejobs = _provider.GetLogDetails(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<LogDetail>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


        [Route("GetLogStats")]
        public HttpResponseMessage GetLogStats(string day)
        {
            try
            {
                var livejobs = _provider.GetLogAnalysis(day);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<LogDetail>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }



        [Route("GetPriceRange")]
        public HttpResponseMessage GetPriceRange(int source)
        {
            try
            {
                var livejobs = _provider.GetRangeDetail(source);
                if (livejobs != null)
                {
                    return Request.CreateResponse<List<RangeModel>>(HttpStatusCode.OK, livejobs);
                }
                else

                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
            }
            
            catch (Exception ex) { 
            
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }



        public HttpResponseMessage Post(List<TempSourceCharges> revenueSources)
        {           
       
            try
            {
                var result = _provider.InsertRevenueSource(revenueSources);
                if (result)
                {
                    return Request.CreateResponse<List<JobMaster>>(HttpStatusCode.OK, new List<JobMaster>());
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Success");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
            
        }

        [Route("GetPriceRange")]
        public HttpResponseMessage Get(string id,string sort="")
        {
            try
            {
                var livejobs = _provider.GetCurrentJobs(Convert.ToInt16(id));
                if (livejobs != null)
                {
                    if (livejobs.Count == 0)
                    {
                        return Request.CreateResponse<string>(HttpStatusCode.OK, "No Jobs Avalible ");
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




        [Route("GetCurrentJobs")]
        public HttpResponseMessage GetCurrentJobs(string id, string sort = "",string key="")
        {
            try
            {
                var livejobs = _provider.GetCurrentJobs(Convert.ToInt16(id),sort,key);
                if (livejobs != null)
                {
                    if (livejobs.Count == 0)
                    {
                        return Request.CreateResponse<string>(HttpStatusCode.OK, "No Jobs Avalible ");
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


        [Route("GetCurrentAppcastJobs")]
        public HttpResponseMessage GetCurrentAppcastJobs(string id, string sort = "", string key = "",string state="")
        {
            try
            {
                var livejobs = _provider.GetCurrentAppcastJobs(Convert.ToInt16(id), sort, key,state);
                if (livejobs != null)
                {
                    if (livejobs.Count == 0)
                    {
                        return Request.CreateResponse<string>(HttpStatusCode.OK, "No Jobs Avalible ");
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


    }
}
