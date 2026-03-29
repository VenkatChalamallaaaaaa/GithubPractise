using ItjobCafeApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeApp.Controllers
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

                WebApiClient client = new WebApiClient();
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
                WebApiClient client = new WebApiClient();
                var url = GlobalValues.ApiJobsDetail;
                url = url + "?id=" + id + "&source=" + source;
                var models = client.GetAsync(url);
                var jobmaster = JsonConvert.DeserializeObject<JobMaster>(models.Data);

                jobmaster.link = "https://www.jobs4all.us/directjob/jobsearch?JobId=" + jobmaster.ID;
                jobmaster.PostLink = "../SoftPro/JobPost?JobId=" + jobmaster.ID+"&sourcid="+source;

                // return Json(jobmaster, JsonRequestBehavior.AllowGet); 
                return View(jobmaster);

            }
            catch (Exception ex)
            {
                return View(new JobMaster());
            }
        }

        public ActionResult JobPost(string JobId, string sourceid)
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
               // var sourceid = 1;
                WebApiClient client = new WebApiClient();
                var url = GlobalValues.ApiJobsDetail;
                url = url + "?id=" + JobId + "&source=" + sourceid;
                var models = client.GetAsync(url);
                var jobmaster = JsonConvert.DeserializeObject<JobMaster>(models.Data);           
              
                return View(jobmaster);

            }
            catch (Exception ex)
            {
                return View(new JobMaster());
            }
        }

        [HttpGet]
        public ActionResult Thankyou()
        {
            return View();
        }


        [HttpPost]
        [ValidateInput(false)]
        public ActionResult JobPost(JobMaster master)
        {
          
            try
            {

                if (string.IsNullOrEmpty(master.Company))
                {
                  
                    ModelState.AddModelError("Company", "Company name is Required");
                }

                if (string.IsNullOrEmpty(master.Title))
                {
                    ModelState.AddModelError("Title", "Title name is Required");
                }

                if (string.IsNullOrEmpty(master.City))
                {
                    ModelState.AddModelError("City", "City name is Required");
                }

                if (string.IsNullOrEmpty(master.State))
                {
                    ModelState.AddModelError("State", "State name is Required");
                }

                if (ModelState.IsValid)
                {
                   

                    var result = new WebApiClient().Save<JobMaster>(GlobalValues.ApiDirectjobPost, master);
                    if (result.IsSuccessful)
                    {
                        return Redirect("Thankyou");
                    }
                    else
                    {
                        return View(master);

                    }
                }
                else
                {
                    return View(master);
                }
            }
            catch (Exception ex)
            {
                return View(new JobMaster());
            }
        }

    }
}