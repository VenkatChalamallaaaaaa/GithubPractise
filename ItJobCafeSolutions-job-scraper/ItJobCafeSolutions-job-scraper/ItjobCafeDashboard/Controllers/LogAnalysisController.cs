using ItjobCafeDashboard.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Controllers
{
    public class LogAnalysisController : Controller
    {
        // GET: LogAnalysis
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetPreviousLogDetails(string day)
        {
            day = "Previous";
            List<LogDetail> sourceList = new List<LogDetail>();
            List<CompanyLogDetail> IpModelList = new List<CompanyLogDetail>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiLogCompanyAnalysis + "?day=" + day);
            var parsed = JsonConvert.DeserializeObject<List<CompanyLogDetail>>(models.Data);
            //var GroupByID = from MyObjs in parsed
            //                group MyObjs by new { MyObjs.Ip } into g
            //                select new { g.Key.Ip, count = g.Count() };
            //foreach (var item in GroupByID.OrderByDescending(x => x.count))
            //{
            //    IpModelList.Add(new IPModel() { Ip = item.Ip, Count = item.count });
            //}

            return Json(parsed, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCurrentLogDetails(string day)
        {
            day = "Current";
            List<LogDetail> sourceList = new List<LogDetail>();
            List<CompanyLogDetail> IpModelList = new List<CompanyLogDetail>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiLogCompanyAnalysis + "?day=" + day);
            var parsed = JsonConvert.DeserializeObject<List<CompanyLogDetail>>(models.Data);
            //var GroupByID = from MyObjs in parsed
            //                group MyObjs by new { MyObjs.Ip } into g
            //                select new { g.Key.Ip, count = g.Count() };
            //foreach (var item in GroupByID.OrderByDescending(x => x.count))
            //{
            //    IpModelList.Add(new IPModel() { Ip = item.Ip, Count = item.count });
            //}

            return Json(parsed, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetLogDetails1(string day)
        {
            day = "Previous";
            List<LogDetail> sourceList = new List<LogDetail>();
            List<IPModel> IpModelList = new List<IPModel>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiLogAnalysis + "?day=" + day);
            var parsed = JsonConvert.DeserializeObject<List<LogDetail>>(models.Data);
            var GroupByID = from MyObjs in parsed
                                                   group MyObjs by new { MyObjs.Ip } into g
                                                    select new { g.Key.Ip, count = g.Count() };
            foreach (var item in GroupByID.OrderByDescending(x=>x.count))
            {
                IpModelList.Add(new IPModel() { Ip = item.Ip, Count = item.count });
            }

            return Json(IpModelList, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AppcastCpa()
        {
            var model = new AppcastCPAModel();
            model.filters = new List<SelectListItem>();
            return View(model);
        }

        public JsonResult GetJobs(string id="")
        {
            id = "1";
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {

                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobboard + "?id=" + id;
                var models = client.GetAsync(apiUrl);
                var jobModels = JsonConvert.DeserializeObject<List<JobMaster>>(models.Data);
                foreach (var item in jobModels)
                {
                    item.PublishedDate = item.PublishedDate != null ? item.PublishedDate.ToString() : "";
                    item.PostedDate = item.PostedDate != null ? item.PublishedDate.ToString() : "";
                    item.Url = "../Home/jobsDetail?id=" + item.ID + "&source=" + id;
                    if (item.CPA == "0.00")
                    {
                        item.CPA = item.CPC;
                    }

                }

                return Json(new
                {

                    iTotalRecords = jobModels.Count,
                    iTotalDisplayRecords = jobModels.Count,
                    jobModels
                }, JsonRequestBehavior.AllowGet);


              //  return Json(jobModels, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("");
            }
        }


        public ActionResult GetEmailTrackDetails(string day)
        {
            day = "Previous";
            List<LogDetail> sourceList = new List<LogDetail>();
            List<IPModel> IpModelList = new List<IPModel>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiLogAnalysis + "?day=" + day);
            var parsed = JsonConvert.DeserializeObject<List<LogDetail>>(models.Data);
            var GroupByID = from MyObjs in parsed
                            group MyObjs by new { MyObjs.Ip } into g
                            select new { g.Key.Ip, count = g.Count() };
            foreach (var item in GroupByID.OrderByDescending(x => x.count))
            {
                IpModelList.Add(new IPModel() { Ip = item.Ip, Count = item.count });
            }

            return Json(IpModelList, JsonRequestBehavior.AllowGet);
        }


        //public ActionResult GetLogDetails(string day)
        //{
        //    day = "Previous";
        //    List<LogDetail> sourceList = new List<LogDetail>();
        //    List<IPModel> IpModelList = new List<IPModel>();
        //    ApiClient client = new ApiClient();
        //    var models = client.GetAsync(GlobalValues.ApiLogAnalysis + "?day=" + day);
        //    var parsed = JsonConvert.DeserializeObject<List<LogDetail>>(models.Data);
        //    var GroupByID = from MyObjs in parsed
        //                    group MyObjs by new { MyObjs.Ip } into g
        //                    select new { g.Key.Ip, count = g.Count() };
        //    foreach (var item in GroupByID.OrderByDescending(x => x.count))
        //    {
        //        IpModelList.Add(new IPModel() { Ip = item.Ip, Count = item.count });
        //    }

        //    return Json(IpModelList, JsonRequestBehavior.AllowGet);
        //}


    }
}