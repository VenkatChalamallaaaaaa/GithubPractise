using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobs4AllApp.Models;
using Jobs4AllApp.Models.PaymentManagement;
using System.Net;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Newtonsoft.Json; 


namespace Jobs4AllApp.Controllers
{
    public class PackagesController : BaseController
    {
        // GET: Packages
        public ActionResult Index()
        {
            return View();
        }

        //public ActionResult PackagesList()
        //{
        //   return View();
        //}

        [HttpGet]
        public ActionResult PackagesList(string Type)
        {

            List<PackagesModel> sourceList = new List<PackagesModel>();
            try
            {
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiPackagesList + "?Type=" + "Job";
                var models = client.GetAsync(apiUrl);
                var packages = JsonConvert.DeserializeObject<List<PackagesModel>>(models.Data);
                foreach (var item in packages)
                {

                    //item.PID   = item.PID;
                    //item.PackageTitle = item.PackageTitle;
                    //item.Price = item.Price;
                    //item.Description = item.Description;
                    //item.BriefNotes  = item.BriefNotes;  
                }
                //return Json(packages, JsonRequestBehavior.AllowGet);
                return View(packages);

            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            //return Json("");
            return View();
 
        }





    }
}