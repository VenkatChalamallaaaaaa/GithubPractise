using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ItjobCafeDashboard.Models;
using Newtonsoft.Json;

namespace ItjobCafeDashboard.Controllers
{
    public class AppcastController :Controller

    {
        // GET: ProfileSearch
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult GetJobs(string source = "", string sort = "", string key = "", string state = "")
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                if (source == "undefined")
                    source = "0";
                if (sort == "")
                    sort = "0";
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobboard + "/GetCurrentAppcastJobs" + "?id=" + source + "&sort=" + sort + "&key=" + key+"&state="+state;
                var models = client.GetAsync(apiUrl);
                var jobModels = JsonConvert.DeserializeObject<List<JobMaster>>(models.Data);
                foreach (var item in jobModels)
                {
                    item.PublishedDate = item.PublishedDate != null ? item.PublishedDate.ToString() : "";
                    item.PostedDate = item.PostedDate != null ? item.PostedDate.ToString() : "";
                    item.Url = "../Home/jobsDetail?id=" + item.ID + "&source=" + source;
                    item.SourceID = source;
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



        public ActionResult ResumesList()
        {
           
            return View();
        }

        public ActionResult Resumes(string keywords, string Location)
        {
            List<ProfilesSearchModel> sourceList = new List<ProfilesSearchModel>();
            try
            {

                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiProfileSearch + "?keyword=" + keywords + "&Location=" + Location;
                var models = client.GetAsync(apiUrl);
                var resModels = JsonConvert.DeserializeObject<List<ProfilesSearchModel>>(models.Data);
                foreach (var item in resModels)
                {
                    item.FullName = item.FullName;
                    item.Jobtitle = item.Jobtitle;
                    item.Skills = item.Skills;
                    item.Location = item.Location;
                    //string location = item.Stateid = item.Stateid;
                    //item.City = item.City + "," + location;
                    item.Resume = item.Resume;
                    item.docType = item.docType;
                    item.ResumeIdentity = item.ResumeIdentity;
                    item.CreatedDate = item.CreatedDate;

                }
                return Json(resModels, JsonRequestBehavior.AllowGet);


            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }
            //return Json(new List<ProfilesSearchModel>());
            return Json("");
        }


        public FileResult DownloadResume(string ResumeIdentity)
        {

            //if (IsAuthonticate())
            //{
                string getpath = GlobalValues.ApiDownloadResume + "?ResumeIdentity=" + ResumeIdentity;
                var result = new ApiClient().GetAsync(getpath);
                ProfilesSearchModel model = JsonConvert.DeserializeObject<ProfilesSearchModel>(result.Data);
                FileContentResult resultContent = File(model.Resume, System.Net.Mime.MediaTypeNames.Application.Octet, model.ResumeIdentity);
                return resultContent;
            //}
            //else

            //{
            //    return null;

            //}
        }




    }
}