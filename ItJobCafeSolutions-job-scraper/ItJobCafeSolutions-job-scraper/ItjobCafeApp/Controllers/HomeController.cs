using ItjobCafeApp.DataLayer;
using ItjobCafeApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.PeerToPeer;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeApp.Controllers
{
    [CustomAuthfilter]
    public class HomeController : BASEController
    {
        public ActionResult Index()
        {
            List<JoblogModel> sourceList = new List<JoblogModel>();
            try
            {
                WebApiClient client = new WebApiClient();
                var apiUrl = "/api/ResumeManagement";
                var models = client.GetAsync(apiUrl);
                if (models != null)
                {
                    var jobModels = JsonConvert.DeserializeObject<List<ResumeUploadModel>>(models.Data);

                    return View();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

           // return Json(new List<JobMaster>());

            return View();
        }

        public ActionResult Report()
        {  var report=new ReportModel();
            var sql = "SELECT UploadDate, uploadby, count(*) as count FROM [SONU2024].[dbo].[MON_RESUMES]  where flag1=3  group by UploadDate,UPLOADBY order by uploadBY,uploaddate";
            var ds = new SqlHelper().Getreport(sql);
            ReportModel reportModel=new ReportModel();
            
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var uploaddate = row["UploadDate"].ToString();
                var uploadby = row["uploadby"].ToString();
                var count1 = row["count"].ToString();
                var report1 = new report()
                {
                    UploadDate = uploaddate,
                    Uploader = uploadby,
                    count = Convert.ToInt16(count1)

                };
                reportModel.reportlist.Add(report1);
            }
                return View(reportModel);
        
        }

        public ActionResult CitizenUpdate()
        {
            try
            {
              //  WebApiClient client = new WebApiClient();
                var username = Session["UserName"];
                if (username != null && !string.IsNullOrEmpty(username.ToString()))
                {


                    //var apiUrl1 = "/api/ResumeManagement/GetUploadCount?user=" + username;
                    //var upcount = client.GetAsync(apiUrl1);
                    //var counter = JsonConvert.DeserializeObject<int>(upcount.Data);
                    var counter = new SqlHelper().GetUploadCountcitizen(username.ToString());
                    ViewBag.count = counter;

                    var counter1 = new SqlHelper().GetPendingCountcitizen(username.ToString());
                    ViewBag.count1 = counter1; 



                    //var apiUrl = "/api/ResumeManagement?username=" + username;
                    //var models = client.GetAsync(apiUrl);
                    //if (models != null)
                    //{
                    var jobModels = new SqlHelper().GetPendingCitizenUpload(username.ToString());
                    ViewBag.Username = Session["UserName"].ToString();
                    return View(jobModels);
                    // }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            // return Json(new List<JobMaster>());

            return View();

        }

        public ActionResult ResumeUpdate()
        {
            try
            {
                WebApiClient client = new WebApiClient();
                var username = Session["UserName"];
                if (username != null && !string.IsNullOrEmpty(username.ToString()))
                {


                    //var apiUrl1 = "/api/ResumeManagement/GetUploadCount?user=" + username;
                    //var upcount = client.GetAsync(apiUrl1);
                    //var counter = JsonConvert.DeserializeObject<int>(upcount.Data);
                    var counter = new SqlHelper().GetUploadCountcb(username.ToString());
                    ViewBag.count = counter;

                    var counter1 = new SqlHelper().GetPendingCountcb1(username.ToString());
                    ViewBag.pendingCount = counter1;
                    //var apiUrl = "/api/ResumeManagement?username=" + username;
                    //var models = client.GetAsync(apiUrl);
                    //if (models != null)
                    //{
                    var jobModels = new SqlHelper().GetPendingResumescb(username.ToString());
                    ViewBag.Username = Session["UserName"].ToString();
                        return View(jobModels);
                   // }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

                // return Json(new List<JobMaster>());

                return View();      
           
        }


        [HttpPost, ValidateInput(false)]
        [ValidateAntiForgeryToken]

        public ActionResult CitizenUpdateDetail(CitizenUploadDetail model)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    //  sno = 100;
                     model.UpdatedBy = Session["UserName"].ToString();
                    //WebApiClient client = new WebApiClient();
                    //var apiUrl = "/api/ResumeManagement";
                    //var result = client.Save(apiUrl,model); 

                  

                    var result = new SqlHelper().UpdateCitizen(model);
                    //var skills = model.JobTitle + ", " + model.Skills;
                    //new SqlHelper().SendEmail(model.EmailID, model.FullName,skills, "", "");


                    //var apiUrl = GlobalValues.ApiJobSeekerHotjobs + "?skills=" + Title;
                    //   var models = _apiClient.GetAsync(apiUrl);
                    //   model.JobMaster = JsonConvert.DeserializeObject<List<JobMaster>>(models.Data);




                    if (result != 0)
                    {

                        ViewBag.Username = Session["UserName"].ToString();
                        return RedirectToAction("CitizenUpdate");


                    }
                }
                catch (Exception ex)
                {
                    ErrorLog.LogError(ex.Message);
                }
            }
            var resumeTextModel = new SqlHelper().GetResumeDetailCBCitizen(model.Sno);
            model.TextResume = resumeTextModel.Text_Resume;

            var citizens = new List<SelectListItem>();
            citizens.Add(new SelectListItem() { Value = "", Text = "SELECT CITIZEN" });
            citizens.Add(new SelectListItem() { Value = "INDIAN", Text = "INDIAN" });
            citizens.Add(new SelectListItem() { Value = "US", Text = "US" });
            citizens.Add(new SelectListItem() { Value = "OTHERS", Text = "OTHERS" });
            model.Citizens = citizens;




            return View(model);
        }




        public ActionResult CitizenUpdateDetail(int sno)
        {
            var model = new CitizenUploadDetail();
            var reasons = new List<SelectListItem>();
            var citizens = new List<SelectListItem>();
            try
            {


                var resumeTextModel = new SqlHelper().GetResumeDetailCBCitizen(sno);
                model.TextResume = resumeTextModel.Text_Resume;

               
                model.EmailID = resumeTextModel.Emailid;
                // model.CitizenID = string.Empty;
                model.Sno = sno;
                //if (string.IsNullOrEmpty(resumeTextModel.jobCategory) || resumeTextModel.jobCategory=="IT")
                //{
                //    model.JobCategory = "IT";
                //}
                //else
                //{
                //    model.JobCategory = "NON-IT";
                //}

               


                citizens.Add(new SelectListItem() { Value = "", Text = "SELECT CITIZEN" });
                citizens.Add(new SelectListItem() { Value = "INDIAN", Text = "INDIAN" });
                citizens.Add(new SelectListItem() { Value = "US", Text = "US" });
                citizens.Add(new SelectListItem() { Value = "OTHERS", Text = "OTHERS" });
                model.Citizens = citizens;

                return View(model);

                // GetStateAndCity(model.TextResume,  "Birmingham, AL");

                //VGetStateAndCity(string textfile)

            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }
           


            citizens.Add(new SelectListItem() { Value = "", Text = "SELECT CITIZEN" });
            citizens.Add(new SelectListItem() { Value = "INDIAN", Text = "INDIAN" });
            citizens.Add(new SelectListItem() { Value = "US", Text = "US" });
            citizens.Add(new SelectListItem() { Value = "OTHERS", Text = "OTHERS" });
            model.Citizens = citizens;

          

            
            return View(model);
        }



        public ActionResult ResumeUploadDetail(int sno)
        {
            var model = new ResumeUploadDetail();
            var reasons = new List<SelectListItem>();
            var citizens = new List<SelectListItem>();
            try
            {
                
             
                    var resumeTextModel = new SqlHelper().GetResumeDetailCB(sno);
                    model.TextResume = resumeTextModel.Text_Resume;

                if (Session["UserName"] == "Laxman")
                {
                    model.Skills = new SqlHelper().GetSkillSet(resumeTextModel.Text_Resume, "");
                }
                else
                {
                    model.Skills = "";
                }
                    model.EmailID = resumeTextModel.Emailid;
                  // model.CitizenID = string.Empty;
                    model.Sno = sno;
                    //if (string.IsNullOrEmpty(resumeTextModel.jobCategory) || resumeTextModel.jobCategory=="IT")
                    //{
                    //    model.JobCategory = "IT";
                    //}
                    //else
                    //{
                    //    model.JobCategory = "NON-IT";
                    //}
                   
                    var phonenumber = GetPhoneNumber(resumeTextModel.Text_Resume);
                    model.Phone = phonenumber;
                    model.StateList = new StatesClass().GetStates();
                    var categories=new List<SelectListItem>();
                     categories.Add(new SelectListItem() { Value = "", Text = "SELECT CATEGORY" });
                     categories.Add(new SelectListItem() { Value = "IT", Text = "IT" });
                    categories.Add(new SelectListItem() { Value = "NON-IT", Text = "NON-IT" });


                model.JobCategories = categories;
               

                reasons.Add(new SelectListItem() { Value = "VALID", Text = "VALID" });
                reasons.Add(new SelectListItem() { Value = "NON-VALID", Text = "NON-VALID" });
                

                model.Reasons = reasons;

        
                citizens.Add(new SelectListItem() { Value = "", Text = "SELECT CITIZEN" });
                citizens.Add(new SelectListItem() { Value = "INDIAN", Text = "INDIAN" });
                citizens.Add(new SelectListItem() { Value = "US", Text = "US" });
                citizens.Add(new SelectListItem() { Value = "OTHERS", Text = "OTHERS" });
                model.Citizens = citizens;

                return View(model);

                // GetStateAndCity(model.TextResume,  "Birmingham, AL");

                //VGetStateAndCity(string textfile)

            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }
            model.StateList = new StatesClass().GetStates();
            var categories1 = new List<SelectListItem>();
            categories1.Add(new SelectListItem() { Value = "IT", Text = "IT" });
            categories1.Add(new SelectListItem() { Value = "NON-IT", Text = "NON-IT" });

          
            citizens.Add(new SelectListItem() { Value = "", Text = "SELECT CITIZEN" });
            citizens.Add(new SelectListItem() { Value = "INDIAN", Text = "INDIAN" });
            citizens.Add(new SelectListItem() { Value = "US", Text = "US" });
            citizens.Add(new SelectListItem() { Value = "OTHERS", Text = "OTHERS" });
            model.Citizens = citizens;
            
            reasons.Add(new SelectListItem() { Value = "VALID", Text = "VALID" });
            reasons.Add(new SelectListItem() { Value = "NON-VALID", Text = "NON-VALID" });

            model.Reasons = reasons;

            model.JobCategories = categories1;
            return View(model);
        }
        [HttpPost, ValidateInput(false)]
        [ValidateAntiForgeryToken]
    
        public ActionResult ResumeUploadDetail(ResumeUploadDetail model)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    if (model.JobCategory == "IT")
                    {
                        if (string.IsNullOrEmpty(model.Skills))
                        {
                            model.Skills = "";
                            ModelState.AddModelError("Skills", "Skills Required");
                            model.StateList = new StatesClass().GetStates();
                            var categories1 = new List<SelectListItem>();
                            categories1.Add(new SelectListItem() { Value = "IT", Text = "IT" });
                            categories1.Add(new SelectListItem() { Value = "NON-IT", Text = "NON-IT" });
                            model.JobCategories = categories1;


                          

                            return View(model);

                        }
                    }
                  //  sno = 100;
                    model.UpdatedBy= Session["UserName"].ToString();
                    //WebApiClient client = new WebApiClient();
                    //var apiUrl = "/api/ResumeManagement";
                    //var result = client.Save(apiUrl,model); 

                    if (model.Reason == "NON-VALID")
                    {
                        model.Flag1 = 10;
                    }
                    else
                    {
                        model.Flag1 = 3;
                    }
                    
                    model.UploadDate = DateTime.Today;


                    var result = new SqlHelper().UpdateResumeCbResumes(model);
                    //var skills = model.JobTitle + ", " + model.Skills;
                    //new SqlHelper().SendEmail(model.EmailID, model.FullName,skills, "", "");


                    //var apiUrl = GlobalValues.ApiJobSeekerHotjobs + "?skills=" + Title;
                    //   var models = _apiClient.GetAsync(apiUrl);
                    //   model.JobMaster = JsonConvert.DeserializeObject<List<JobMaster>>(models.Data);




                    if (result != 0)
                    {

                        ViewBag.Username = Session["UserName"].ToString();
                        return RedirectToAction("ResumeUpdate");


                    }
                }
                catch (Exception ex)
                {
                    ErrorLog.LogError(ex.Message);
                }
            }
          
            model.StateList = new StatesClass().GetStates();
            var categories = new List<SelectListItem>();
            categories.Add(new SelectListItem() { Value = "IT", Text = "IT" });
            categories.Add(new SelectListItem() { Value = "NON-IT", Text = "NON-IT" });
            model.JobCategories = categories;
            var reasons = new List<SelectListItem>();

            reasons.Add(new SelectListItem() { Value = "VALID", Text = "VALID" });
            reasons.Add(new SelectListItem() { Value = "NON-VALID", Text = "NON-VALID" });

            model.Reasons = reasons;

            var citizens = new List<SelectListItem>();
            citizens.Add(new SelectListItem() { Value = "", Text = "SELECT CITIZEN" });
            citizens.Add(new SelectListItem() { Value = "INDIAN", Text = "INDIAN" });
            citizens.Add(new SelectListItem() { Value = "US", Text = "US" });
            citizens.Add(new SelectListItem() { Value = "OTHERS", Text = "OTHERS" });
            model.Citizens = citizens;




            return View(model);
        }


        public string GetPhoneNumber(string textfile)
        {
            try
            {
                List<string> phoneList = new List<string>();
                Regex rg = new Regex(@"\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})");
                MatchCollection m = rg.Matches(textfile);
                foreach (Match g in m)
                {
                    if (g.Groups[0].Value.Length > 0)
                        phoneList.Add(g.Groups[0].Value);
                }
                if (phoneList != null)
                {
                    if (phoneList.Count > 0)
                        return phoneList.FirstOrDefault().ToString();
                    else
                        return "";
                }
            }
            catch (Exception ex)
            {

            }
            return "";

        }

        public void GetStateAndCity(string textfile,string filtertext= "Birmingham, AL")
        {
            string str = textfile;
            Regex reg = new Regex(filtertext);
            Match mat = reg.Match(str);
            while (mat.Success)
            {
                Response.Write(mat.Index.ToString() + "<br/>");//display world position in text file
                Response.Write(mat.Value);
                mat = reg.Match(str, mat.Index + mat.Length);
            }

        }


    public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}