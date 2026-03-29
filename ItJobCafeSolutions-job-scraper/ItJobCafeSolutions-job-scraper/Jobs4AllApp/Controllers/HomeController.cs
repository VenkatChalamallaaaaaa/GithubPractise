using Jobs4AllApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Data;
using Jobs4AllApp.Utilities;

namespace Jobs4AllApp.Controllers
{
    public class HomeController : BaseController
    {
        //Tested  by uma in venkatesh machine
        [HttpGet]
        public ActionResult Index()
        {
            
            return View();
        }



        [HttpGet]
        public ActionResult Index1()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(FormCollection collection)
        {
            String title = collection.Get("Title");
            String location = collection.Get("Location");
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        

        public ActionResult PrivacyPolicy()
        {
            ViewBag.Message = "Jobs4all-Privacy Page";

            return View();
        }

        public ActionResult TermsAndConditions()
        {
            ViewBag.Message = "Jobs4all-TermsAndConditions";

            return View();
        }



        public ActionResult ThankYou()
        {
            ViewBag.Message = "Unsubscribe-Thank You Page";

            return View();
        }



        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        [HttpPost]
        public ActionResult Contact(ContactModel model)
        {
            if (ModelState.IsValid)
            {

               
                try
                {
                    ApiClient client = new ApiClient();
                    var apiUrl = GlobalValues.ApiJobCreateContact;
                    var result = client.Save<ContactModel>(apiUrl,model);
                    if (result.IsSuccessful)
                    {
                        AddAlert(Utilities.AlertStyles.Success, "Thank you for Contacting us. Our support team will contact you soon..");
                        ModelState.Clear();
                        return View(new ContactModel());
                    }
                }
                
                catch (Exception ex)
                {
                    Utilities.ErrorLog.LogError(ex.Message);
                }

                return View(model);
            }
            return View();
        }


        //Unsubscribe Functionality

        public ActionResult Unsubscribe()
        {
            GetReasons();
            UnsubscribeModel model = new UnsubscribeModel();
            var UnsubEmaildataModel = new UnsubscribeModel();

            if (Request.QueryString["Emailid"] == null)
            {

                UnsubEmaildataModel.Emailid = model.Emailid;
                UnsubEmaildataModel.ResponsCode = MasterDetails.GetReasons();
                UnsubEmaildataModel.Type = "NewsLetter";
            }
            else
            {
                UnsubEmaildataModel.Emailid = Request.QueryString["Emailid"].ToString();
                UnsubEmaildataModel.ResponsCode = MasterDetails.GetReasons();
                UnsubEmaildataModel.Type = "NewsLetter";
                if(Request.QueryString["Type"].ToString() != "NewsLetter")
                {
                    UnsubEmaildataModel.Type = Request.QueryString["Type"].ToString();
                } 
                if(Request.QueryString["Type"].ToString() == "")
                {
                    UnsubEmaildataModel.Type = "NewsLetter";
                }

            }

            UnsubEmaildataModel.ResponsCode = MasterDetails.GetReasons();
            return View(UnsubEmaildataModel);
        }

        public ActionResult GetReasons()
        {
            try
            {
                var models = new ApiClient().GetAsync(GlobalValues.ApiUnsubGetReasons);
                if (models != null)
                {
                    var UnsbreasonModel = JsonConvert.DeserializeObject<List<UnSubReasonsModel>>(models.Data);
                    return Json(UnsbreasonModel, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Models.ErrorLog.LogError(ex.Message);
            }
            return Json(new List<UnSubReasonsModel>());
        }

        [HttpPost]
        public ActionResult Unsubscribe(UnsubscribeModel model)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var reason = model.SelectedResponsCode;
                    ApiClient UnsubEmaildata = new ApiClient();
                    var apiUrl = GlobalValues.ApiUnsubEmailsInsert;
                    var UnsubEmaildataModel = new UnsubscribeModel();
                    UnsubEmaildataModel.Emailid = model.Emailid;
                    UnsubEmaildataModel.SelectedResponsCode = reason;
                    UnsubEmaildataModel.Type = model.Type;
                    var result = UnsubEmaildata.Save<UnsubscribeModel>(apiUrl, UnsubEmaildataModel);
                    if (result.IsSuccessful)
                    {


                       // AddAlert(Utilities.AlertStyles.Warning, "Your Email has been UnSubscribed Sucessfully");
                        ModelState.Clear();
                        UnsubEmaildataModel.ResponsCode = MasterDetails.GetReasons();
                        var models = new UnsubscribeModel();
                        models.ResponsCode = MasterDetails.GetReasons();
                        // return View(models);
                        //return View(UnsubEmaildataModel);
                        return RedirectToAction("ThankYou", "Home");
                        

                    }

                }
                catch (Exception ex)
                {
                    Models.ErrorLog.LogError(ex.Message);

                }
                model.ResponsCode = MasterDetails.GetReasons();
                return View(model);

            }
            model.ResponsCode = MasterDetails.GetReasons();
            return View();
        }
        
        public ActionResult Test()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

    }
}