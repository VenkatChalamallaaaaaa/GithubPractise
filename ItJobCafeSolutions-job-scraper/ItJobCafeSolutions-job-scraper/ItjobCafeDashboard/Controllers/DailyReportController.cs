using ItjobCafeDashboard.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Controllers
{
    public class DailyReportController : Controller
    {
        // GET: DailyReport
        public ActionResult Index()
        {
            var model = new MyViewModel
            {
                Options = new List<SelectListItem>
            {
                new SelectListItem { Value = "1", Text = "January" },
                new SelectListItem { Value = "2", Text = "February" },
                new SelectListItem { Value = "3", Text = "March" },
                new SelectListItem { Value = "4", Text = "Aprial" },
                new SelectListItem { Value = "5", Text = "May" },
                new SelectListItem { Value = "6", Text = "June" },
                new SelectListItem { Value = "7", Text = "July" },
                new SelectListItem { Value = "8", Text = "Aug" },
                new SelectListItem { Value = "9", Text = "September" },
                new SelectListItem { Value = "10", Text = "October" },
                new SelectListItem { Value = "11", Text = "November" },
                new SelectListItem { Value = "12", Text = "December" }
            },
                SelectedValue = 3 // Default selected value
            };
            model.Sources = new List<SelectListItem>
            {
                new SelectListItem { Value = "j2c", Text = "J2C" },
                new SelectListItem { Value = "jcs", Text = "JCS" },
               
            };
            model.SelectedSource = "j2c";
            model.OptionsList = new List<DailyReportModel>();
            return View(model);
        }




        [HttpPost]
        public ActionResult Index(MyViewModel model)
        {
            var model1 = new MyViewModel()
            {
                Options = new List<SelectListItem>
            {
                new SelectListItem { Value = "1", Text = "January" },
                new SelectListItem { Value = "2", Text = "February" },
                new SelectListItem { Value = "3", Text = "March" },
                new SelectListItem { Value = "4", Text = "Aprial" },
                new SelectListItem { Value = "5", Text = "May" },
                new SelectListItem { Value = "6", Text = "June" },
                new SelectListItem { Value = "7", Text = "July" },
                new SelectListItem { Value = "8", Text = "Aug" },
                new SelectListItem { Value = "9", Text = "September" },
                new SelectListItem { Value = "10", Text = "October" },
                new SelectListItem { Value = "11", Text = "November" },
                new SelectListItem { Value = "12", Text = "December" }
            },
                SelectedValue = 3 // Default selected value
            };

            model1.Sources = new List<SelectListItem>
            {
              
                new SelectListItem { Value = "jcs", Text = "JCS" },
                  new SelectListItem { Value = "j2c", Text = "J2C" },

            };
            model1.SelectedSource = "jcs";

            var source = model.SelectedSource;
            var month=model.SelectedValue;

            List<JobSource> sourceList = new List<JobSource>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiDailyReport + "?month="+month+"&source="+source);
            var parsed = JsonConvert.DeserializeObject<List<DailyReportModel>>(models.Data);

            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            var reportlist=new List<DailyReportModel>();
            foreach (var item in parsed.OrderByDescending(x=>x.TransDate))
            { 
             reportlist.Add(item);
            
            }
            model1.OptionsList = reportlist;

            //foreach (var item in parsed)
            //{
            //    foreach (var s in item.SourceList)
            //    {
            //        String tot = String.Format(culture, "{0:C}", s.Revenue);
            //        s.strMargin = tot;

            //    }

            //    item.strTotalRevenue = String.Format(culture, "{0:C}", item.TotalRevenue);

            //}

         



            return View(model1);
        }
    }
}
