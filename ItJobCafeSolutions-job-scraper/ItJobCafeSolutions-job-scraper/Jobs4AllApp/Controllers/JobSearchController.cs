using Jobs4AllApp.Models;
using Jobs4AllApp.Models.Jobs;
using Jobs4AllApp.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ErrorLog = Jobs4AllApp.Utilities.ErrorLog;

namespace Jobs4AllApp.Controllers
{
    public class JobSearchController : Controller
    {
        // GET: JobSearch
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult search (string Id)
        {

            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;

            //var joburl = GetLatestJobDetail(new LogModel()
            //{
            //    Source = "itj1",
            //    Id = Id,
            //    IpAddress = IpAddress,
            //    userid = string.Empty,
            //    Notes = "",
            //    Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
            //    userAgent = System.Web.HttpContext.Current.Request.UserAgent

            //});


            //if (string.IsNullOrEmpty(joburl))
            //{

            //    return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            //}
            //else
            //{
            //    return Redirect(joburl);
            //}
            var model = new JobDetail();
            model.ID = Id;
            return View(model);
        }
        private string GetIp()
        {
            string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            return ip;
        }
        private string GetLatestJobDetail(LogModel logModel)
        {
            if (logModel.Source.Length > 15)
            {
                return "https://www.itjobbcafe.com";
            }

            return SqlHelper.GetJobDetails(logModel);


            //var apiUrl = GlobalValues.ApiGetLatestJobDetails;
            //try
            //{
            //    var models = _apiClient.Save<LogModel>(apiUrl,logModel);
            //    if (models != null)
            //    {
            //        var jobDetail = JsonConvert.DeserializeObject<string>(models.Data);
            //        return jobDetail;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    return "";

            //}
            //return "";
        }

        public ActionResult Jobs()
        {
            
            return View(new JobSearchModel() );
        }

        public ActionResult PartTimeJobs()
        {
            return View(new JobSearchModel() { SearchType = "Parttime" });
        }

        public ActionResult EntryLevelJobs()
        {
            return View(new JobSearchModel() { SearchType = "EntryLevel" });
        }


        public ActionResult TheBestTelecommutingJobs()
        {
            return View(new JobSearchModel() { SearchType = "RemoteJobs" });
        }

        public ActionResult RemoteJobs()
        {
            return View(new JobSearchModel() { SearchType = "RemoteJobs" });
        }       

        // [RequireHttps]
        [HttpGet]
        public ActionResult Jobs(string q,string l,string typ)
        {           

            if (typ == "Category")
            {
                
                return View(new JobSearchModel() { keywords = q, Location = l, ClickType = "Category" });
            }            
            else
            {
                StringBuilder builder = new StringBuilder();
                if (!string.IsNullOrEmpty(q))
                {
                    string[] words = q.Split();
                    var twoWords = words.Take(2);
                    foreach (var w in twoWords)
                    {
                        var word = w + ",";
                        builder.Append(word);
                    }

                }
                var neqquery = builder.ToString();

                return View(new JobSearchModel() { keywords = neqquery, Location = l, ClickType = typ });
            }
        }

     

        [HttpPost]
        public ActionResult Jobs(FormCollection collection)
        {
            String title = collection.Get("Title");
           // String location = collection.Get("State");
            var location= collection["states"];
            return View(new JobSearchModel() { keywords=title,Location=location, ClickType="Jobs4all"});
        }

        public ActionResult JobsCategory(string jobCategory)
        {
            
            return View(new JobSearchModel() { keywords = "", Location = "", ClickType = "Jobs4all" });
        }

    
        public ActionResult Joblog(string JobId, string Source)
        {
            var model = new LogModel();
            try
            {
                model.IpAddress = Request.UserHostAddress;
                model.Id = JobId;
                model.Source = Source;
                model.Notes = "Direct-Click";
                var result = new ApiClient().Save<LogModel>(GlobalValues.ApiJobLogger, model);
                if (result.IsSuccessful)
                {
                    return Json("data:Success", JsonRequestBehavior.AllowGet);
                }               
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message, "JobSearch");
            }
            return Json("data:Exception", JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetJobsByCategory(string keywords = "", string location = "")
        {

            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobSearch + "?jobcategory=" + keywords + "&location=" + location;
                var models = client.GetAsync(apiUrl);
                if (models != null)
                {
                    var jobModels = JsonConvert.DeserializeObject<List<JobMaster>>(models.Data);
                    int i = 0;
                    foreach (var item in jobModels)
                    {
                        item.PublishedDate = item.PublishedDate != null ? item.PublishedDate.ToString() : "";
                        item.PostedDate = item.PostedDate != null ? item.PublishedDate.ToString() : "";
                        item.TitleMatch = i++;
                    }
                    return Json(jobModels, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Json(new List<JobMaster>());
        }

        public ActionResult GetLatestJobs(string keywords="",string location="")
        {         
            try
            {

                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobSearch + "?keywords=" + keywords + "&location=" + location;
                var models = client.GetAsync(apiUrl);
                return models.Data != null ? Content(models.Data) : Content("");

            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Content("");
        }

        public ActionResult GetEntryLevelJobs(string keywords = "", string location = "")
        {

            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {

                string keywordsKey = string.Empty;
                if (!string.IsNullOrEmpty(keywords))
                {
                    keywordsKey = "Entry,trainee," + "  " + keywords;

                }
                else
                {
                    keywordsKey = "Entry,trainee,assistance";
                }

               
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobSearch + "?keywords=" + keywords + "&location=" + location;
                var models = client.GetAsync(apiUrl);
                return models.Data != null ? Content(models.Data) : Content("");
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Content("");
        }

        public ActionResult GetRemoteJobs(string keywords = "", string location = "")
        {


            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                string keywordsKey = string.Empty;
                if (!string.IsNullOrEmpty(keywords))
                {
                    keywordsKey = "remote" + "  " + keywords;

                }
                else
                {
                    keywordsKey = "Remote,work from home,TeleCommuting";
                }

            
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobSearch + "?keywords=" + keywordsKey + "&location=" + location;
                var models = client.GetAsync(apiUrl);               
                return models.Data != null ? Content(models.Data) : Content("");
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Json(new List<JobMaster>());
        }


        public ActionResult GetParttimeJobs(string keywords = "", string location = "")
        {


            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                string keywordsKey = string.Empty;
                if (!string.IsNullOrEmpty(keywords))
                {
                    keywordsKey = "Part" + "  " + keywords;

                }
                else
                {
                    keywordsKey = "Part,hourly";
                }


                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobSearch + "?keywords=" + keywordsKey + "&location=" + location;
                var models = client.GetAsync(apiUrl);
                return models.Data != null ? Content(models.Data) : Content("");
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Json(new List<JobMaster>());
        }

            public ActionResult GetStates()
        {            
            try
            {                            
                var models = new ApiClient().GetAsync(GlobalValues.ApiJobSearchGetStates);
                if (models != null)
                {
                    var StateModel = JsonConvert.DeserializeObject<List<StateModel>>(models.Data);                   
                    return Json(StateModel, JsonRequestBehavior.AllowGet);
                }               
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }
            return Json(new List<StateModel>());
        }

        public ActionResult GetTitles(string keyword)
        {
            try
            {   if (keyword.Length > 3)
                {
                    var models = new ApiClient().GetAsync(GlobalValues.ApiJobSearchGetTitles + "?KeyWord=" + keyword);
                    if (models != null)
                    {
                        var StateModel = JsonConvert.DeserializeObject<List<JobTitleModel>>(models.Data);
                        return Json(StateModel, JsonRequestBehavior.AllowGet);
                    }
                    return Json(new List<JobTitleModel>());
                }        

            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }
            return Json(new List<JobTitleModel>());
        }

        public ActionResult JobDetail(string JobRefid)
        {

            ApiClient client = new ApiClient();
            var getJobPostUrl = GlobalValues.ApiJobDetails + "?JobRefId=" + JobRefid;
            var models = client.GetAsync(getJobPostUrl);
            if (models != null)
            {

                var jobModel = JsonConvert.DeserializeObject<JobPostModel>(models.Data);
                if (jobModel.Redirect == "Y")
                {
                    return Redirect(jobModel.JobUrl);
                }
                
                jobModel.JobCategories = MasterDetails.JobsCategories();
                jobModel.JobPostRefId = JobRefid;
                jobModel.StateList = MasterDetails.GetStates();
                jobModel.JobTitle = jobModel.Title;
                jobModel.EmailOrUrl = jobModel.JobUrl;
                jobModel.JobLocation = jobModel.JobLocation;
                

                return View(jobModel);


            }
            else
            {
                return RedirectToAction("JobSearch");
            }

            //  return View(model);

        }


        private List<string> JobsCategories()
        {
            var categories = new List<string>();
            categories.Add("Accounting");
            categories.Add("Transportation");
            categories.Add("HealthCare");
            categories.Add("Marketing and Sales");
            categories.Add("Customer Support");
            categories.Add("Food and Restarents");
            categories.Add("Customer Support");
            categories.Add("Engineering and Maintenance");
            categories.Add("Constructions");

            return categories;
        }

        
    }
}