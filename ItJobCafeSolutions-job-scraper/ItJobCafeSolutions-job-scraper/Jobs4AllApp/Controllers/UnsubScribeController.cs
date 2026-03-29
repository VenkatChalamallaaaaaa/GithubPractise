using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobs4AllApp.Models;
using Newtonsoft.Json;
using System.IO;
using System.Configuration;
using System.Net;
using Jobs4AllApp.Utilities;

namespace Jobs4AllApp.Controllers
{
    public class UnsubScribeController : BaseController
    {
        // GET: UnsubScribe
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Unsubscribe()
        {
            GetReasons();
            UnsubscribeModel model = new UnsubscribeModel();            
            var UnsubEmaildataModel = new UnsubscribeModel();
            
            if (Request.QueryString["Emailid"] == null)
            {
           
                UnsubEmaildataModel.Emailid = model.Emailid;
                UnsubEmaildataModel.ResponsCode = MasterDetails.GetReasons();  
            }
            else
            {
                UnsubEmaildataModel.Emailid = Request.QueryString["Emailid"].ToString();
                UnsubEmaildataModel.ResponsCode = MasterDetails.GetReasons();
                UnsubEmaildataModel.Type = Request.QueryString["Type"].ToString();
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
                        UnsubEmaildataModel.SelectedResponsCode   = reason;
                        UnsubEmaildataModel.Type = model.Type; 
                        var result = UnsubEmaildata.Save<UnsubscribeModel>(apiUrl, UnsubEmaildataModel);
                        if (result.IsSuccessful)
                        {

                            AddAlert(Utilities.AlertStyles.Success, "UnSubscribed Sucessfully");
                            ModelState.Clear();
                            UnsubEmaildataModel.ResponsCode = MasterDetails.GetReasons();
                        
                        //return View(new UnsubscribeModel());
                        return View(UnsubEmaildataModel);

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
    }
}