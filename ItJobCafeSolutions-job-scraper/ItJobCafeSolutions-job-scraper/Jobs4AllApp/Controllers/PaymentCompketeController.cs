using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobs4AllApp.Models;
using Jobs4AllApp.Models.PaymentManagement;
using Newtonsoft.Json;

namespace Jobs4AllApp.Controllers
{
    public class PaymentCompketeController : Controller
    {
        // GET: PaymentCompkete
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult PaymentComplete(string @TransactionID)
        {

           
            //try
            //{
            //    PaymentModel pm = new PaymentModel();
            //    List<TrasactionDetails> sourceList = new List<TrasactionDetails>();

            //    ApiClient client = new ApiClient();
            //    var apiUrl = GlobalValues.ApiPaymentComp + "?@TransactionID=" + 1;
            //    var models = client.GetAsync(apiUrl);
            //    if (models.Data != null)
            //    {
            //        var transModels = JsonConvert.DeserializeObject<List<PaymentModel>>(models.Data);
            //        foreach (var item in transModels)
            //        {
            //            item.PackageName = item.PackageName;
            //            item.PackageTitle = item.PackageTitle;
            //            item.J4ATransactionID = item.J4ATransactionID;
            //            item.AmoutPaid = item.AmoutPaid;
            //            item.ComapnyName = item.ComapnyName;
            //            item.UserfullName = item.UserfullName;
            //            item.JobPostdate = item.JobPostdate;
            //            item.JobExpirydate = item.JobExpirydate;
            //        }
            //        return View(transModels);

            //    }
            //   //return Json(transModels, JsonRequestBehavior.AllowGet);

            //}
            //catch (Exception ex)
            //{
            //    ErrorLog.LogError(ex.Message);
            //}

            return View();
        }
      
    }
  
}