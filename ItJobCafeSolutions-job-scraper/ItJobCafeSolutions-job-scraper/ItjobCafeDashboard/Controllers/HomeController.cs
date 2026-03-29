
using ItjobCafeDashboard.Models;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Controllers
{
    public class HomeController : Controller
    {
        private IApiClient _apiClient;       

        public HomeController() 
        {
           // this._apiClient = apiClient;          
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult DirectClicks()
        {
            return View();
        }
        public ActionResult AlertInfo()
        {
            return View();
        }
        public ActionResult Test()
        {
            return View();
        }

        public ActionResult ClicksDtails()
        {
            return View();
        }

        public ActionResult LatestDashboard()
        {
            return View();
        }

        public ActionResult CpcReport()
        {
            return View();
        }

        public ActionResult ResumeSearch()
        {
            return View();
        }

        public ActionResult GetLatestSearch(string v)
        {
            List<JobSource> sourceList = new List<JobSource>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiClickDetails + "?day=Previous");
            var parsed = JsonConvert.DeserializeObject<List<LoggerDetails>>(models.Data);

            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            foreach (var item in parsed)
            {
                
               
                foreach (var s in item.SourceList)
                {
                   
                    String tot = String.Format(culture, "{0:C}", s.Revenue);
                    s.strMargin = tot;

                }

                item.strTotalRevenue = String.Format(culture, "{0:C}", item.TotalRevenue);

            }

            return Json(parsed.OrderByDescending(x => x.TotalRevenue), JsonRequestBehavior.AllowGet);
        }



       

        
         public ActionResult GetCurrentCpcDetails()
        {
            List<cpcgroup> sourceList = new List<cpcgroup>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.Apicpcdetails + "?day=Current");
            var parsed = JsonConvert.DeserializeObject<List<cpcreport>>(models.Data);
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            //var groupedCustomerList = parsed
            //    .GroupBy(u => u.jobboard)
            //    .select new { Name = g.Key, KeyCols = g.ToList() };
            //    .ToList();
            var groupedCustomerList = parsed.GroupBy(x => x.jobboard).ToList();
            List<cpcgroup> list = new List<cpcgroup>();
             
                foreach (var user in groupedCustomerList)
                {
                    var key = user.Key;
                    var obj = user.ToList();
                list.Add(new cpcgroup()
                {
                    source1 = key,
                    sourcelist = obj,
                    totalclicks = obj.Sum(x => x.count),
                    margin = obj.Sum(x => x.total),
                    avgcpc = Math.Round(obj.Sum(x => x.total) / obj.Sum(x => x.count), 2)


                }); ; ; 
                }
                
                

            
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetPreviousCpcClicksDetails()
        {
            List<cpcgroup> sourceList = new List<cpcgroup>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.Apicpcdetails + "?day=Previous");
            var parsed = JsonConvert.DeserializeObject<List<cpcreport>>(models.Data);
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            //var groupedCustomerList = parsed
            //    .GroupBy(u => u.jobboard)
            //    .select new { Name = g.Key, KeyCols = g.ToList() };
            //    .ToList();
            var groupedCustomerList = parsed.GroupBy(x => x.jobboard).ToList();
            List<cpcgroup> list = new List<cpcgroup>();

            foreach (var user in groupedCustomerList)
            {
                var key = user.Key;
                var obj = user.ToList();
                list.Add(new cpcgroup()
                {
                    source1 = key,
                    sourcelist = obj,
                    totalclicks = obj.Sum(x => x.count),
                    margin = Math.Round(obj.Sum(x => x.total)),
                    avgcpc = Math.Round(obj.Sum(x => x.total) / obj.Sum(x => x.count), 2)


                }); ; ;
            }




            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCurrentcpcSearchDetails(string day)
        {
            List<cpcgroup> sourceList = new List<cpcgroup>();
            ApiClient client = new ApiClient();
 
                  var models = client.GetAsync(GlobalValues.Apicpcdetails + "?day=" + day);
            var parsed = JsonConvert.DeserializeObject<List<cpcreport>>(models.Data);
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            //var groupedCustomerList = parsed
            //    .GroupBy(u => u.jobboard)
            //    .select new { Name = g.Key, KeyCols = g.ToList() };
            //    .ToList();
            var groupedCustomerList = parsed.GroupBy(x => x.jobboard).ToList();
            List<cpcgroup> list = new List<cpcgroup>();

            foreach (var user in groupedCustomerList)
            {
                var key = user.Key;
                var obj = user.ToList();
                list.Add(new cpcgroup()
                {
                    source1 = key,
                    sourcelist = obj,
                    totalclicks = obj.Sum(x => x.count),
                    margin = obj.Sum(x => x.total),
                    avgcpc = Math.Round(obj.Sum(x => x.total) / obj.Sum(x => x.count), 2)


                }); ; ;
            }




            return Json(list, JsonRequestBehavior.AllowGet);
        }




        public ActionResult GetCurrentClicksDetails()
        {
            List<JobSource> sourceList = new List<JobSource>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiClickDetails + "?day=Current");
            var parsed = JsonConvert.DeserializeObject<List<LoggerDetails>>(models.Data);
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;

            int totalUnique = 0;

            foreach (var item in parsed)
            {
                var margin = 0.0;
                if (item.JobBoard == "INDEED JOBS")
                {
                    margin = 0.50;
                }

                else if (item.JobBoard == "Job-G8-Non-IT" || item.JobBoard == "JobTarget")
                {
                    margin = 0.30;
                }
                else if (item.JobBoard == "JobTarget")
                {
                    margin = 0.35;
                }

                else if (item.JobBoard == "Jobget-V2" || item.JobBoard == "JobsGet" || item.JobBoard == "Pandalogic_CPC")
                {
                    margin = 0.33;
                }
                else
                {
                    margin = 0.30;
                }

                var totmar = 0.0;
                var totalincome=0.0;
                foreach (var s in item.SourceList)
                {
                    String tot = String.Format(culture, "{0:C}", s.Revenue);
                    s.strMargin = tot;
                    s.Margin = margin;
                    s.Income = margin * s.Unique;
                    s.Revenue = s.Income - s.ActualSpent;
                    s.strMargin = (s.Income - s.TotalSpent).ToString();
                    totmar += s.Income - s.TotalSpent;
                    totalincome = totalincome + s.Income;


                }
               
                item.TotalRevenue = totmar;
                item.ActualRevenue = totmar;
                item.strTotalRevenue = String.Format(culture, "{0:C}", totmar);
                item.TotalIncome = totalincome;

            }
            var total = parsed.Sum(x => x.TotalUnique);
            Glogger logger = new Glogger();
            logger.loggerDetails = parsed;

            logger.totalclicks = total;
            logger.totalbot = parsed.Sum(x => x.TotalBot);
            logger.totalduplicate = parsed.Sum(x => x.TotalDuplicate);
            logger.totalexpiry = parsed.Sum(x => x.TotalExpiry);

       
            return Json(logger, JsonRequestBehavior.AllowGet);


        }


        public ActionResult GetPreviousClicksDetails()
        {
            List<JobSource> sourceList = new List<JobSource>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiClickDetails + "?day=Previous");
            var parsed = JsonConvert.DeserializeObject<List<LoggerDetails>>(models.Data);

            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            //foreach (var item in parsed)
            //{
            //   // var margin = 0.0;
            //    if (item.JobBoard == "INDEED JOBS")
            //    {
            //        foreach (var s in item.SourceList)
            //        {
            //            s.Unique = s.Bot;
            //            s.Bot = 0;
            //        }
            //    }
            //}

                foreach (var item in parsed)
            {
                var margin = 0.0;
                if (item.JobBoard == "INDEED JOBS")
                {
                    margin = 0.50;
                }

                else if (item.JobBoard == "Job-G8-Non-IT" || item.JobBoard == "JobTarget")
                {
                    margin = 0.30;
                }
                else if (item.JobBoard == "JobTarget")
                {
                    margin = 0.35;
                }

                else if (item.JobBoard == "Jobget-V2" || item.JobBoard == "JobsGet" || item.JobBoard == "Pandalogic_CPC")
                {
                    margin = 0.33;
                }
                else
                {
                    margin = 0.30;
                }

                var totmar = 0.0;
                var totalincome = 0.0;
                foreach (var s in item.SourceList)
                {
                    String tot = String.Format(culture, "{0:C}", s.Revenue);
                    s.strMargin = tot;
                    s.Margin =margin;
                    s.Income = margin * s.Unique;
                    s.Revenue = s.Income - s.ActualSpent;
                    s.strMargin = (s.Income - s.TotalSpent).ToString();
                    totmar += s.Income - s.TotalSpent;
                    totalincome = totalincome + s.Income;
                }
                item.TotalRevenue = totmar;
                item.ActualRevenue = totmar;
                item.strTotalRevenue = String.Format(culture, "{0:C}", totmar);
                item.TotalIncome = totalincome;
            }
            var total = parsed.Sum(x => x.TotalUnique);
            Glogger logger = new Glogger();
            logger.loggerDetails = parsed;

            logger.totalclicks = total;
            logger.totalbot = parsed.Sum(x => x.TotalBot);
            logger.totalduplicate = parsed.Sum(x => x.TotalDuplicate);
            logger.totalexpiry = parsed.Sum(x => x.TotalExpiry);
          

            return Json(logger, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCurrentSearchDetails(string day)
        {
            List<JobSource> sourceList = new List<JobSource>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiClickDetails + "?day="+day);
            var parsed = JsonConvert.DeserializeObject<List<LoggerDetails>>(models.Data);
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            foreach (var item in parsed)
            {
                var margin = 0.0;
                if (item.JobBoard == "INDEED JOBS")
                {
                    margin = 0.50;
                }

                else if (item.JobBoard == "Job-G8-Non-IT" )
                {
                    margin = 0.32;
                }

                else if (item.JobBoard == "JobTarget")
                {
                    margin = 0.35;
                }

                else if (item.JobBoard == "Jobget-V2" || item.JobBoard == "JobsGet" || item.JobBoard == "Pandalogic_CPC")
                {
                    margin = 0.33;
                }
                else
                {
                    margin = 0.30;
                }

                var totmar = 0.0;
                foreach (var s in item.SourceList)
                {
                    String tot = String.Format(culture, "{0:C}", s.Revenue);
                    s.strMargin = tot;
                    s.Margin = margin;
                    s.Income = margin * s.Unique;
                    s.Revenue = s.Income - s.ActualSpent;
                    s.strMargin = (s.Income - s.TotalSpent).ToString();
                    totmar += s.Income - s.TotalSpent;



                }
                item.TotalRevenue = totmar;
                item.ActualRevenue = totmar;
                item.strTotalRevenue = String.Format(culture, "{0:C}", totmar);

            }
            var total = parsed.Sum(x => x.TotalUnique);
            Glogger logger = new Glogger();
            logger.loggerDetails = parsed;

            logger.totalclicks = total;
            logger.totalbot = parsed.Sum(x => x.TotalBot);
            logger.totalduplicate = parsed.Sum(x => x.TotalDuplicate);
            logger.totalexpiry = parsed.Sum(x => x.TotalExpiry);


            return Json(logger, JsonRequestBehavior.AllowGet);
        }
        

        public ActionResult GetPreviousTrafficSources()
        {
            List<SourceGroup> sourceList = new List<SourceGroup>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiGetTrafficSource + "?day=Previous");
            var parsed = JsonConvert.DeserializeObject<List<SourceGroup>>(models.Data);

            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            foreach (var item in parsed)
            {
                int totaluniuqe = 0;
                int totalexp = 0;
                int totalbot = 0;
                int totalduplicate = 0;
                foreach (var s in item.SourceList)
                {
                    totaluniuqe = totaluniuqe + s.Unique;
                    totalexp = totalexp + s.Expiry;
                    totalbot = totalbot + s.Bot;
                    totalduplicate = totalduplicate + s.Duplicate;
                        String tot = String.Format(culture, "{0:C}", s.Revenue);
                    s.strMargin = tot;
                   
                }
                item.totalUnique = totaluniuqe;
                item.totalBot = totalbot;
                item.totalExpiry = totalexp;
                item.totalDuplicate = totalduplicate;
                //item.strTotalRevenue = String.Format(culture, "{0:C}", item.TotalRevenue);
            }
            return Json(parsed, JsonRequestBehavior.AllowGet);
        }     


        public ActionResult GetSearchTraffic(string day)
        {
            List<JobSource> sourceList = new List<JobSource>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiGetTrafficSource + "?day="+day);
            var parsed = JsonConvert.DeserializeObject<List<SourceGroup>>(models.Data);
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");

            culture.NumberFormat.CurrencyNegativePattern = 1;
            foreach (var item in parsed)
            {
                foreach (var s in item.SourceList)
                {
                    String tot = String.Format(culture, "{0:C}", s.Revenue);
                    s.strMargin = tot;
                }
            }

            return Json(parsed.OrderBy(x => x.TrafficSource), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetCurrentTrafficSources()
        {
            List<JobSource> sourceList = new List<JobSource>();
            ApiClient client = new ApiClient();
            var models = client.GetAsync(GlobalValues.ApiGetTrafficSource + "?day=Current");
            var parsed = JsonConvert.DeserializeObject<List<SourceGroup>>(models.Data);
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");

            culture.NumberFormat.CurrencyNegativePattern = 1;
            foreach (var item in parsed)
            {
                int totaluniuqe = 0;
                int totalexp = 0;
                int totalbot = 0;
                int totalduplicate = 0;
                foreach (var s in item.SourceList)
                {
                    totaluniuqe = totaluniuqe + s.Unique;
                    totalexp = totalexp + s.Expiry;
                    totalbot = totalbot + s.Bot;
                    totalduplicate = totalduplicate + s.Duplicate;
                    String tot = String.Format(culture, "{0:C}", s.Revenue);
                    s.strMargin = tot;

                }
                item.totalUnique = totaluniuqe;
                item.totalBot = totalbot;
                item.totalExpiry = totalexp;
                item.totalDuplicate = totalduplicate;
                //    item.strTotalRevenue = String.Format(culture, "{0:C}", item.TotalRevenue);

            }

            return Json(parsed.OrderBy(x => x.TrafficSource), JsonRequestBehavior.AllowGet);
        }


        public ActionResult Jobs()
        {
            return View();
        }

        public ActionResult Admin(string day="")
        {
            
            List<JobSource> sourceList = new List<JobSource>();
            ApiClient client = new ApiClient();
            var today = DateTime.Now.ToString();
            
            if (!string.IsNullOrEmpty(day))
            {
                if (day == "Previous")
                {
                    today = "Previous";
                }
                
            }
           

            var models = client.GetAsync(GlobalValues.ApiGetRevenueSource + "?day=" + today + "");


            var parsed = JsonConvert.DeserializeObject<List<RevenueSource>>(models.Data);
            var sourceModel = new SourceModel();
            sourceModel.TransactionDate = DateTime.Now;
            if (!string.IsNullOrEmpty(day))
            {
                if (day == "Previous")
                {
                    sourceModel.TransactionDate = DateTime.Now.AddDays(-1);
                }

            }
            sourceModel.SourceDetails = new List<SourceDetail>();

            foreach (var item in parsed)
            {
                sourceModel.SourceDetails.Add(new SourceDetail() { Source = item.Source, SourceId = item.SourceId, Cost = item.Clickcost, ActualCost=item.actualmargin});
            }

            var tarffic = client.GetAsync(GlobalValues.ApiGetTrafficModels + "?day=" + today + "");
            var trafficModels = JsonConvert.DeserializeObject<List<TrafficModel>>(tarffic.Data);
            sourceModel.TrafficDetails = trafficModels;
            return View(sourceModel);
        }

        


        [HttpPost]
        public ActionResult Admin(FormCollection model)
        {
            List<TempSourceCharges> list = new List<TempSourceCharges>();
            var transDate = Convert.ToDateTime(model["TransactionDate"]).ToShortDateString();
            int i = 0;
            foreach (var item in model)
            {
                if (i > 0)
                {
                    var m = item.ToString();
                    var value = model[m];


                    list.Add(new TempSourceCharges() { Source = m, TransactionDate = Convert.ToDateTime(transDate), Value = Convert.ToDouble(value) });
                }
                i++;

            }

            //list.Add(new RevenueSource() { SourceId = Convert.ToInt16(m), TransactionDate = Convert.ToDateTime(transDate), Clickcost = Convert.ToDouble(value) });


            ApiClient client = new ApiClient();
            var result = client.Save<List<TempSourceCharges>>(GlobalValues.ApiJobboard, list);
            var sourceModel = new SourceModel();
            var today = DateTime.Now.ToShortDateString();
            List<JobSource> sourceList = new List<JobSource>();

            var models = client.GetAsync(GlobalValues.ApiGetRevenueSource + "?day="+today+"");
            var parsed = JsonConvert.DeserializeObject<List<RevenueSource>>(models.Data);

            sourceModel.TransactionDate = DateTime.Now;
            sourceModel.SourceDetails = new List<SourceDetail>();
            //sourceModel.TrafficDetails = trafficModels;
            sourceModel.Message = "Updated Successfully.";

            foreach (var item in parsed)
            {
                sourceModel.SourceDetails.Add(new SourceDetail() { Source = item.Source, SourceId = item.SourceId, Cost = item.Clickcost, ActualCost = item.actualmargin });
            }

            var tarffic = client.GetAsync(GlobalValues.ApiGetTrafficModels + "?day="+today+"");
            var trafficModels = JsonConvert.DeserializeObject<List<TrafficModel>>(tarffic.Data);
            sourceModel.TrafficDetails = trafficModels;
            return View(sourceModel);
        }
        
       
        public ActionResult GetJobBoardDetails()
        {
            List<JobSource> sourceList = new List<JobSource>();
            try
            {
                ApiClient client = new ApiClient();
                var models = client.GetAsync(GlobalValues.ApiJobboard);
                var parsed = JsonConvert.DeserializeObject<List<JobBoardModel>>(models.Data);
                if (parsed != null)
                {
                    return Json(parsed, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("");
                }
            }catch(Exception ex)
            {
                return Json("");
            }
        }

        public JsonResult GetStatistics(string id)
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {

                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiGetPriceRanage + "?source=" + id;
                var models = client.GetAsync(apiUrl);
                var jobModels = JsonConvert.DeserializeObject<List<RangeModel>>(models.Data);
               
                return Json(jobModels, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("");
            }

        }

        public ActionResult GetJobs(string source="",string sort="", string key="",string state="" )
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {

                ApiClient client = new ApiClient();
                var apiUrl=GlobalValues.ApiJobboard+ "/GetCurrentJobs" + "?id="+source+"&sort="+sort+"&key="+key;
                var models = client.GetAsync(apiUrl);
                var jobModels = JsonConvert.DeserializeObject<List<JobMaster>>(models.Data);
                foreach (var item in jobModels)
                {
                    item.PublishedDate = item.PublishedDate!=null? item.PublishedDate.ToString():"";
                    item.PostedDate = item.PostedDate != null ? item.PostedDate.ToString() : "";
                    item.Url = "../Home/jobsDetail?id=" + item.ID+"&source="+source;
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

        public ActionResult Appjobs()
        {
           
                return View();          
        }


        public ActionResult Getxxx()
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                string id = "1";
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobboard + "?id=" + id;
                var models = client.GetAsync(apiUrl);
                var jobModels = JsonConvert.DeserializeObject<List<JobMaster>>(models.Data);
                foreach (var item in jobModels)
                {
                    item.PublishedDate = item.PublishedDate != null ? item.PublishedDate.ToString() : "";
                    item.PostedDate = item.PostedDate != null ? item.PublishedDate.ToString() : "";
                    item.Url = "../Home/jobsDetail?id=" + item.ID + "&source=" + id;
                }
                return Json(jobModels, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("");
            }
        }
        public ActionResult GetAppJobs()
        {
            string id = "1";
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
                    
                }
                //return Json(jobModels, JsonRequestBehavior.AllowGet);
                var page = 10;
                var jsonData = new
                {
                    total = 10,
                    page,
                    records = 10,
                    rows = jobModels
                };
                return Json(jsonData, JsonRequestBehavior.AllowGet);


            }
            catch (Exception ex)
            {
                return Json("");
            }
        }


        public ActionResult jobsDetail(string id,string source)
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                var sourceid=1;
                ApiClient client = new ApiClient();
                var url = GlobalValues.ApiJobsDetail;
                url = url + "?id=" + id+"&source="+source;
                var models = client.GetAsync(url);
                var jobmaster = JsonConvert.DeserializeObject<JobMaster>(models.Data);
                if (source == "50")
                {
                    jobmaster.link = "https://itjobcafe.com/jobprocess/getnlc/"+jobmaster.ID;
                    jobmaster.MLINK = "https://itjobcafe.com/jobprocess/getmsc/" + jobmaster.ID;
                    jobmaster.ILINK = "https://itjobcafe.com/jobprocess/JobDetail?id=" + jobmaster.ID;
                }
                else
                {
                    jobmaster.link = "https://jobs4all.us/jobprocess/getnlc/"+jobmaster.ID;
                    jobmaster.MLINK = "https://jobs4all.us/jobprocess/getmsc/"+jobmaster.ID;
                    jobmaster.ILINK = "https://itjobcafe.com/jobprocess/JobDetail?id=" + jobmaster.ID;
                }

                // return Json(jobmaster, JsonRequestBehavior.AllowGet); 
                jobmaster.SourceID = source;
                return View(jobmaster);

            }
            catch (Exception ex)
            {
                return View(new JobMaster());
            }
        }

        public ActionResult ClickInfo(string source, string day)
        {
            ClickInfoModel model = new ClickInfoModel();
            return View(model);
        }
        public ActionResult GetJobsLog(string day)
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {                
                ApiClient client = new ApiClient();
                var models = client.GetAsync(GlobalValues.ApiJobsLog+"?day="+day);
                var joblogsmodels = JsonConvert.DeserializeObject<List<JoblogModel>>(models.Data);
                foreach (var item in joblogsmodels)
                {
                    item.url = "\\Home\\ClickInfo?source=" + item.Source + "&day=" + day;
                }
                return Json(joblogsmodels, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json("");
            }
        }

        public ActionResult GetRightClicks(string source, string flag)
        {
            return Json("");
        }


      
    }

    public class Country
    {
        public string id { get; set; }
        public string name { get; set; }
    }
}