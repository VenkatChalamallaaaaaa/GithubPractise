using Jobs4AllApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Controllers
{
    public class SoftProController : Controller
    {
        // GET: SoftPro
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Jobs()
        {
            return View();
        }

        public ActionResult GetJobs(string id)
        {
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
                    item.Url = "../SoftPro/jobsDetail?id=" + item.ID + "&source=" + id;
                    if (item.CPA == "0.00")
                    {
                        item.CPA = item.CPC;
                    }

                }
                return Json(jobModels, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("");
            }
        }


        public ActionResult jobsDetail(string id, string source)
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                var sourceid = 1;
                ApiClient client = new ApiClient();
                var url = GlobalValues.ApiJobsDetail;
                url = url + "?id=" + id + "&source=" + source;
                var models = client.GetAsync(url);
                var jobmaster = JsonConvert.DeserializeObject<JobMaster>(models.Data);

                jobmaster.link = "https://www.jobs4all.us/directjob/jobsearch?JobId=" + jobmaster.ID;
                jobmaster.PostLink = "../SoftPro/JobPost?JobId=" + jobmaster.ID;

                // return Json(jobmaster, JsonRequestBehavior.AllowGet); 
                return View(jobmaster);

            }
            catch (Exception ex)
            {
                return View(new JobMaster());
            }
        }

        public ActionResult JobPost(string id)
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                var sourceid = 1;
                ApiClient client = new ApiClient();
                var url = GlobalValues.ApiJobsDetail;
                url = url + "?id=" + id + "&source=" + sourceid;
                var models = client.GetAsync(url);
                var jobmaster = JsonConvert.DeserializeObject<JobMaster>(models.Data);
                var jobpost = new JobPostModel();
              
                return View(jobmaster);

            }
            catch (Exception ex)
            {
                return View(new JobMaster());
            }
        }


    }
}