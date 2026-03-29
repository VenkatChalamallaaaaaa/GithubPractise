
using Jobs4AllApp.Models;
using Jobs4AllApp.Models.Jobs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Controllers
{
    public class DirectJobController : Controller
    {
        // GET: DirectJob
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Jobsearch(string JobId)
        {
            var redirect = @"https://jobs4all.us/Jobs/InformationTechnology?utm_campaign=ED-Alert1&utm_medium=Email&utm_source=ED-Alert1";
            try
            {

                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobSearch + "/GetJobDetail?JobId=" + JobId;
                var models = client.GetAsync(apiUrl);
                string loc = string.Empty;
                string keywords = string.Empty;

                if (models.Data != null)
                {
                    var jobModel = JsonConvert.DeserializeObject<JobDetail>(models.Data);
                    if (jobModel != null)
                    {
                        if (jobModel.StatusID == 1)
                        {
                           // if(jobModel.r)
                            Joblog(jobModel.ID, "Dice-Track", "Direct-Click");                         
                            return new RedirectResult(jobModel.url);
                        }
                        else
                        {
                            Joblog(jobModel.ID, "Dice-Track", jobModel.ID + "-EXP");
                            keywords = jobModel.Title;                         

                            string newurl = @"/JobSearch/Jobs?q=" + keywords + "&l=" + loc + "&typ=&utm_campaign=ED-Alert&utm_medium=Email&utm_source=ED-Alert";
                            return new RedirectResult(newurl);
                        }
                    }
                }

                return new RedirectResult(redirect);

            }
            catch (Exception ex)
            {
                return new RedirectResult(redirect);
            }
        }
        public void Joblog(string JobId, string Source, string notes)
        {
            var model = new LogModel();
            try
            {
                model.IpAddress = Request.UserHostAddress;
                model.Id = JobId;
                model.Source = Source;
                model.Notes = "Direct-Click";
                var result = new ApiClient().Save<LogModel>(GlobalValues.ApiJobLogger, model);
            }
            catch (Exception ex)
            {

            }
        }
    }
}