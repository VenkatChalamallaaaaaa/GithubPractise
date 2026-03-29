using ItjobCafeDashboard.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Controllers
{
    public class UtilityController : Controller
    {
        // GET: Utility
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult EmailAlert()
        {
            var model = new EmailModel();
            model.UsersList = new List<SelectListItem>();
           
            return View(model);

        }

        public ActionResult AppcastCpa()
        {
            var model = new AppcastCPAModel();
            model.filters = new List<SelectListItem>();
            return View(model);
        }


        public ActionResult GetJobs(string id)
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
                return Json(jobModels, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("");
            }
        }

    }
}