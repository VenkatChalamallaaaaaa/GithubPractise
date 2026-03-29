using Jobs4AllApp.Models.Jobs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Controllers
{
    public class JobsController : Controller
    {
        // GET: Jobs
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Transportation()
        {
            return View(new JobSearchModel() { keywords = "Transportation", Location = "", ClickType = "Category" });
        }
        public ActionResult Accounting()
        {
            return View(new JobSearchModel() { keywords = "Accounting", Location = "", ClickType = "Category" });
        }
        public ActionResult HealthCare()
        {
            return View(new JobSearchModel() { keywords = "HealthCare", Location = "", ClickType = "Category" });
        }
        public ActionResult MarketingandSales()
        {
            return View(new JobSearchModel() { keywords = "Marketing and Sales", Location = "", ClickType = "Category" });
        }
        public ActionResult CustomerSupport()
        {
            return View(new JobSearchModel() { keywords = "Customer Support", Location = "", ClickType = "Category" });
        }
        public ActionResult FoodAndRestaurants()
        {
            return View(new JobSearchModel() { keywords = "Food and Restaurants", Location = "", ClickType = "Category" });
        }
        public ActionResult EngineeringAndMaintenance()
        {
            return View(new JobSearchModel() { keywords = "Engineering and Maintenance", Location = "", ClickType = "Category" });
        }
        public ActionResult InformationTechnology()
        {
            return View(new JobSearchModel() { keywords = "IT", Location = "", ClickType = "Category" });
        }

        


    }
}