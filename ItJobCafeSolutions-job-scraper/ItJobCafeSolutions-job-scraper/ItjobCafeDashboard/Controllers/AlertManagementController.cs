using ItjobCafeDashboard.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Controllers
{
    public class AlertManagementController : Controller
    {
        // GET: AlertManagement
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DiceTracker()
        {
            var model = new DiceTrackModel();
            model.Users = Getusers();
            return View(model);
        }

        public ActionResult EditDiceTracker(int sno)
        {
            var model = new DiceTrackModel();
            model.SNo = sno;
            model.Users = Getusers();
            return View(model);
        }

        [HttpPost]
        public ActionResult DiceTracker(DiceTrackModel model)
        {
            if (ModelState.IsValid)
            {
                var sourceid = 0;
                ApiClient client = new ApiClient();              
                var url1 = GlobalValues.ApiAlertManagmenet+ "/CreateJobPost";                       
                 var result = client.Save<DiceTrackModel>(url1,model);
                if (result.IsSuccessful)
                {
                    // AlertManagement / dicetracklist
                    return RedirectToAction("dicetracklist");

                }
                else
                {
                    model.Users = Getusers();
                    return View(model);
                }

            }
            else
            {
             
                model.Users = Getusers();
                return View(model);
            }
           
        }

        [HttpPost]
        public ActionResult EditDiceTracker(DiceTrackModel model)
        {
            if (ModelState.IsValid)
            {
                var sourceid = 0;
                ApiClient client = new ApiClient();                     
                 var url1 = GlobalValues.ApiAlertManagmenet+ "//UpdateJobPost";
                 var result = client.Save<DiceTrackModel>(url1, model);
                if (result.IsSuccessful)
                {
                    return RedirectToAction("dicetracklist");
                }
                else
                {
                    model.Users = Getusers();
                }             
                return View(model);

            }
            else
            {

                model.Users = Getusers();
                return View(model);
            }

        }

        public ActionResult DiceTracklist()
        {
                var model = new DiceTrackModel();
                ApiClient client = new ApiClient();
                var url = GlobalValues.ApiAlertManagmenet+ "\\GetDiceTracks";
                var models = client.GetAsync(url);
                var jobmaster = JsonConvert.DeserializeObject<List<DiceTrackModel>>(models.Data);
                foreach (var item in jobmaster)
                {
                if (item.Status == "1")
                {
                    item.Status = "Active";
                }
                else
                {
                    item.Status = "IN-Active";
                }

               

            }
          
            model.Models = jobmaster;
                return View(model);
            
        }

        public List<SelectListItem> Getusers()
        {
            List<SelectListItem> Users = new List<SelectListItem>();
            Users.Add(new SelectListItem() { Text = "DILSHAD", Value = "DILSHAD" });
            Users.Add(new SelectListItem() { Text = "KARUNAKAR", Value = "KARUNAKAR" });
            Users.Add(new SelectListItem() { Text = "UMA", Value = "UMA" });
            Users.Add(new SelectListItem() { Text = "SRIKANTH", Value = "SRIKANTH" });
            Users.Add(new SelectListItem() { Text = "CHARAN", Value = "CHARAN" });
            Users.Add(new SelectListItem() { Text = "PRIYANKA", Value = "PRIYANKA" });
            Users.Add(new SelectListItem() { Text = "BHAVANI", Value = "BHAVANI" });
            return Users;
        }

    }
}