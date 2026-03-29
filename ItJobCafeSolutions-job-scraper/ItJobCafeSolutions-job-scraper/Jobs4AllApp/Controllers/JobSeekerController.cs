using Jobs4AllApp.Models;
using Jobs4AllApp.Models.Jobs;
using Jobs4AllApp.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Text;
using ErrorLog = Jobs4AllApp.Models.ErrorLog;
using Newtonsoft.Json;
using System.Security.Cryptography;

namespace Jobs4AllApp.Controllers
{
    public class JobSeekerController : BaseController
    {
        // GET: JobSeeker
        private BaseModel basemodel;
        public JobSeekerController() : base()
        {
            basemodel = getPermissions();
        }

        public ActionResult Index()
        {
            return View();
        }
        
        public ActionResult Login()
        {
            return View(new LoginModel());
        }

        public ActionResult Registration()
        {
            return View(new RegisterModel());
        }

        public ActionResult UpdateResumeDetails()
        {
            return View(new EditResume());
        }
        
        public ActionResult AddResume()
        {
            return View(new ResumeDetail());
        }
        
        public ActionResult ResumeUpload1()
        {
            return View(new JobSeekerModel() { StateListItems = GetStates() });
        }
        public ActionResult Thankyou()
        {
            return View();
        }
        public ActionResult dashboard()
        {
            if (IsAuthonticate())
            {

                ApiClient client = new ApiClient();
                var urlDashboard = GlobalValues.ApiJobseekerDashboard + "?userid=" + basemodel.BaseUserId;
                var models = client.GetAsync(urlDashboard);
                if (models.Data != null)
                {
                    var jobModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DashboardModel>(models.Data);
                    if (jobModel != null)
                    {
                        if (jobModel.Profile == null)
                        {
                            RemoveAllCookies();
                            return RedirectToAction("JsLogin", "Account");

                        }
                        return View(jobModel);
                    }
                    else
                        return View(new DashboardModel());
                }
                return View(new DashboardModel());
            }
            else
            {
                return RedirectToAction("JsLogin", "Account");
            }
        }

        public FileResult DownloadResume(string JobRefId)
        {
           
            if (IsAuthonticate())
            {
                string getpath = GlobalValues.ApiJobseekerDownload + "?JobRefId=" + JobRefId;
                var result = new ApiClient().GetAsync(getpath);
                ResumeDetail model = JsonConvert.DeserializeObject<ResumeDetail>(result.Data);
                FileContentResult resultContent = File(model.Resume, System.Net.Mime.MediaTypeNames.Application.Octet, model.ResumeName);
                return resultContent;
            }
            else
            {
                return null;

            }
        }

        public ActionResult ResumeUpload()
        {
            return View(new JobSeekerModel() { StateListItems = GetStates() });
        }
        [HttpPost]
        public ActionResult ResumeUpload(JobSeekerModel model)
        {
            if (ModelState.IsValid)
            {
                if (Request.Files.Count == 1)
                {
                    try
                    {

                        Stream inputFileStream = Request.Files[0].InputStream;
                        byte[] documentBytes = new byte[inputFileStream.Length];
                        inputFileStream.Read(documentBytes, 0, documentBytes.Length);

                        HttpPostedFileBase postedFile = Request.Files[0];
                        string postedFileName = Path.GetFileName(postedFile.FileName);
                        ApiClient client = new ApiClient();
                        var jobSeekerModel = new JobSeekerModelNew();
                        jobSeekerModel.Resume = documentBytes;
                        jobSeekerModel.First_Name = model.First_Name;
                        jobSeekerModel.Last_Name = model.Last_Name;
                        jobSeekerModel.Phone = model.Phone;
                        jobSeekerModel.Email = model.Email;
                        jobSeekerModel.JobTitle = model.JobTitle;
                        jobSeekerModel.City = model.City;                        
                        if (!string.IsNullOrEmpty(model.Zip))
                        {
                            if (IsUSorCanadianZipCode(model.Zip))
                            {
                                jobSeekerModel.Zip = model.Zip;
                            }
                            else
                                jobSeekerModel.Zip = "0";
                        }
                        else
                        {
                            jobSeekerModel.Zip = "0";
                        }
                        
                        jobSeekerModel.ResumeName = postedFileName;
                        jobSeekerModel.FileType = postedFile.ContentType;                        
                        var result = client.Save<JobSeekerModelNew>(GlobalValues.ApiJobSeekerCreate, jobSeekerModel);
                        if (result.IsSuccessful)
                        {
                            EmailService.sendEmail("Jobs4all-Registration", model.Email, EmailTemplates.JobSeekerRegistrationEmail(model.First_Name, model.Last_Name));
                           return RedirectToAction("Thankyou"); ;
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLog.LogError(ex.Message);
                    }

                    model.StateListItems = GetStates();
                    return View(model);
                }

            }
            model.StateListItems = GetStates();
            return View(model);
        }
        private bool IsUSorCanadianZipCode(string zipCode)
        {
            bool isValidUsOrCanadianZip = false;
            string pattern = @"^\d{5}-\d{4}|\d{5}|[A-Z]\d[A-Z] \d[A-Z]\d$";
            Regex regex = new Regex(pattern);
            return isValidUsOrCanadianZip = regex.IsMatch(zipCode);
        }

        public List<SelectListItem> GetStates()
        {
            try
            {
                List<SelectListItem> stateList = new List<SelectListItem>();
                var models = new ApiClient().GetAsync(GlobalValues.ApiJobSearchGetStates);
                if (models != null)
                {
                    var StateModel = JsonConvert.DeserializeObject<List<StateModel>>(models.Data);
                    stateList.Add(new SelectListItem() { Value = "", Text = " Select State" });
                    foreach (var item in StateModel)
                    {
                        stateList.Add(new SelectListItem() { Value = item.Abbreviation, Text=item.Name});
                    }
                    
                }

                return stateList;

            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }
            return new List<SelectListItem>();
        }

        public ActionResult Jobs(string JobId, string uid="")
        {
            var redirect = @"https://jobs4all.us/Jobs/InformationTechnology?utm_campaign=ED-Alert1&utm_medium=Email&utm_source=ED-Alert1";
            try
            {

                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiJobSearch + "/GetJobDetail?JobId=" + JobId;
                var models = client.GetAsync(apiUrl);
                string loc = string.Empty;
                string keywords = string.Empty;               
                if (models.Data != null)
                {
                    var jobModel = JsonConvert.DeserializeObject<JobDetail>(models.Data);
                    if (jobModel != null)
                    {
                       
                        if (jobModel.StatusID == 1)
                        {
                            Joblog(JobId, "Ed-Alert_M", "Direct-click", uid);

                            return new RedirectResult(jobModel.url);
                        }
                        else
                        {

                            Joblog(JobId, "Ed-Alert_M","Direct-click", uid);

                            keywords = jobModel.Title;


                            string newurl = @"/JobSearch/Jobs?q=" + keywords + "&l=" + loc + "&typ=&utm_campaign=ED-Alert&utm_medium=Email&utm_source=ED-Alert";
                            return new RedirectResult(newurl);
                        }
                    }


                }

                return new RedirectResult(redirect);

            }
            catch (Exception ex)
            {
                return new RedirectResult(redirect);
            }
        }

        //public ActionResult getjobs(string JobId, string uid)
        //{
        //    var redirect = @"https://jobs4all.us/Jobs/InformationTechnology?utm_campaign=ED-Alert1&utm_medium=Email&utm_source=ED-Alert";
        //    try
        //    {

        //        ApiClient client = new ApiClient();
        //        var apiUrl = GlobalValues.ApiJobSearch + "/GetJobDetail?JobId=" + JobId;
        //        var models = client.GetAsync(apiUrl);
        //        string loc = string.Empty;
        //        string keywords = string.Empty;              
        //        if (models.Data != null)
        //        {
        //            var jobModel = JsonConvert.DeserializeObject<JobDetail>(models.Data);
        //            if (jobModel != null)
        //            {
                       
        //                if (jobModel.StatusID == 1)
        //                {
        //                    Joblog(jobModel.ID, "Ed-Alert", "Direct-click", uid);
        //                    return new RedirectResult(jobModel.url);
        //                }
        //                else
        //                {
        //                    Joblog(jobModel.ID, "Ed-Alert", "Direct-click", uid);
        //                    keywords = jobModel.Title;
        //                    string newurl = @"/JobSearch/Jobs?q=" + keywords + "&l=" + loc + "&typ=&utm_campaign=ED-Alert&utm_medium=Email&utm_source=ED-Alert";
        //                    return new RedirectResult(newurl);
        //                }
        //            }
        //        }

        //        return new RedirectResult(redirect);

        //    }
        //    catch (Exception ex)
        //    {
        //        return new RedirectResult(redirect);
        //    }
        //}


        //public ActionResult JobTrack(string JobId, string key="")
        //{
        //    var redirect = @"https://jobs4all.us/Jobs/InformationTechnology?utm_campaign=ED-Alert1&utm_medium=Email&utm_source=ED-Alert1";
        //    try
        //    {

        //        ApiClient client = new ApiClient();
        //        var apiUrl = GlobalValues.ApiJobSearch + "/GetJobDetail?JobId=" + JobId;
        //        var models = client.GetAsync(apiUrl);
        //        string loc = string.Empty;
        //        string keywords = string.Empty;
        //        var email = "";
        //        if (!string.IsNullOrEmpty(key))
        //        {
        //            email = Decrypt(key);
        //        }
        //        if (models.Data != null)
        //        {
        //            var jobModel = JsonConvert.DeserializeObject<JobDetail>(models.Data);
        //            if (jobModel != null)
        //            {
        //                //if (!string.IsNullOrEmpty(key))
        //                //{
        //                //    //  TrackEvent("ED-ALERTS", "UNIQUE", "APPCAST CPC", 1, true);
        //                //   // EmailTrack(jobModel.ID, email, jobModel.Title);
        //                //}
        //                if (jobModel.StatusID == 1)
        //                {
        //                    Joblog(jobModel.ID, "Ed-Alert", jobModel.Title,email);
                            
        //                    return new RedirectResult(jobModel.url);
        //                }
        //                else
        //                {
                           
        //                    Joblog(jobModel.ID, "Ed-Alert", jobModel.Title + "-EXP",email);
                            
        //                    keywords = jobModel.Title;
                          

        //                    string newurl = @"/JobSearch/Jobs?q=" + keywords + "&l=" + loc + "&typ=&utm_campaign=ED-Alert&utm_medium=Email&utm_source=ED-Alert";
        //                    return new RedirectResult(newurl);
        //                }
        //            }


        //        }

        //        return new RedirectResult(redirect);

        //    }
        //    catch (Exception ex)
        //    {
        //        return new RedirectResult(redirect);
        //    }
        //}

        private string Decrypt(string cipherText)
        {

            string email = string.Empty;
            try
            {    
                string EncryptionKey = "MAKV2SPBNI99212";
                cipherText = cipherText.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        email = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return email;
            }
            catch (Exception ex)
            { 
            
            }

            return email;
        }


        //public ActionResult Jobs(string JobId)
        //{
        //    var redirect = @"https://jobs4all.us/Jobs/InformationTechnology?utm_campaign=ED-Alert1&utm_medium=Email&utm_source=ED-Alert1";
        //    try
        //    {             

        //        ApiClient client = new ApiClient();
        //        var apiUrl = GlobalValues.ApiJobSearch + "/GetJobDetail?JobId=" + JobId;
        //        var models = client.GetAsync(apiUrl);
        //        string loc = string.Empty;
        //        string keywords = string.Empty;

        //        if (models.Data != null)
        //        {
        //            var jobModel = JsonConvert.DeserializeObject<JobDetail>(models.Data);
        //            if (jobModel != null)
        //            {
        //                if (jobModel.StatusID == 1)
        //                {
        //                    Joblog(jobModel.ID, "Ed-Alert", "Direct-Click");
        //                  //  TrackEvent("ED-ALERTS", "UNIQUE", "APPCAST CPC", 1, true);
        //                    return new RedirectResult(jobModel.url);
        //                }
        //                else
        //                {
        //                    Joblog(jobModel.ID, "Ed-Alert", jobModel.ID + "-EXP");
                            
        //                    keywords = jobModel.Title;
        //                  //  TrackEvent("ED-ALERTS", "EXPIRY", "APPCAST CPC", 1, true);

        //                    string newurl = @"/JobSearch/Jobs?q=" + keywords + "&l=" + loc + "&typ=&utm_campaign=ED-Alert&utm_medium=Email&utm_source=ED-Alert";
        //                    return new RedirectResult(newurl);
        //                }
        //            }


        //        }

        //        return new RedirectResult(redirect);

        //    }
        //    catch (Exception ex)
        //    {
        //        return new RedirectResult(redirect);
        //    }

          
        //}
        
        public void Joblog(string JobId, string Source, string notes,string userid="")
        {
            var model = new LogModel();
            try
            { 
                model.IpAddress = Request.UserHostAddress;
                model.Id = JobId;
                model.Source = Source;
                model.Notes = "Direct-Click";
                model.userid = userid;
                var result = new ApiClient().Save<LogModel>(GlobalValues.ApiJobLogger, model);
            }
            catch (Exception ex)
            {

            }
        }

        public void EmailTrack(string JobId, string email, string Title)
        {
            var model = new EmailTrackModel();
            try
            {
                model.Ip = Request.UserHostAddress;
                model.JobId = JobId;
                model.Email = email;
                model.Title = Title;
              
                var result = new ApiClient().Save<EmailTrackModel>(GlobalValues.ApiEmailTrack, model);
            }
            catch (Exception ex)
            {

            }
        }

        private void RemoveAllCookies()
        {

            if (HttpContext != null)
            {
                int cookieCount = HttpContext.Request.Cookies.Count;
                for (var i = 0; i < cookieCount; i++)
                {
                    var cookie = HttpContext.Request.Cookies[i];
                    if (cookie != null)
                    {
                        var cookieName = cookie.Name;
                        var expiredCookie = new System.Web.HttpCookie(cookieName) { Expires = DateTime.Now.AddDays(-1) };
                        HttpContext.Response.Cookies.Add(expiredCookie); // overwrite it
                    }
                }

                // clear cookies server side
                HttpContext.Request.Cookies.Clear();

                ViewBag.Edit = false;
                ViewBag.Read = false;
                ViewBag.Delete = false;
                ViewBag.UserID = "";
            }
        }
        public ActionResult Profile1()
        {
            var profile = new Profile1();

            profile.JobCategories = MasterDetails.JobsCategories();

            profile.StateList = MasterDetails.GetStates();
            profile.DurationList = MasterDetails.DurationType();
            profile.PaymentTypeList = MasterDetails.PaymentType();
            profile.WorkAuthorizationList = MasterDetails.WorkAuthorizationList();
            profile.EducationList = new List<SelectListItem>();
            profile.StatusList = MasterDetails.JobStatusList();
            return View(profile);
        }

        [HttpPost]
        public ActionResult Register(JobseekerRegistration model)
        {
            if (ModelState.IsValid)
            {

                if (Request.Files.Count == 1)
                {
                    try
                    {
                        Stream inputFileStream = Request.Files[0].InputStream;
                        byte[] documentBytes = new byte[inputFileStream.Length];
                        inputFileStream.Read(documentBytes, 0, documentBytes.Length);
                        HttpPostedFileBase postedFile = Request.Files[0];
                        string postedFileName = Path.GetFileName(postedFile.FileName);
                        string extension = Path.GetExtension(postedFile.FileName);
                        ApiClient client = new ApiClient();
                        var jobSeekerRegModel = new JobseekerRegistration();
                        
                        if (extension != "")
                        {
                            jobSeekerRegModel.Resume = documentBytes;
                            jobSeekerRegModel.DocType = extension;
                        }
                        else
                        {
                            string strTxtRes = jobSeekerRegModel.TextResume = model.TextResume.Trim();
                            int Text_Resume_Size = strTxtRes.Length;
                            byte[] TextBytes = null;                           
                            TextBytes = new ASCIIEncoding().GetBytes(strTxtRes.ToString());
                            inputFileStream.Read(TextBytes, 0, TextBytes.Length);
                            string textextension = ".txt";
                            jobSeekerRegModel.Resume = TextBytes;
                            jobSeekerRegModel.DocType = textextension;
                        }                        
                        jobSeekerRegModel.Userid = basemodel.BaseUserId;
                        jobSeekerRegModel.RefId = Guid.NewGuid().ToString();   
                        jobSeekerRegModel.JobTitle = model.JobTitle;
                        jobSeekerRegModel.MobileNo = model.MobileNo;
                        jobSeekerRegModel.City = model.City;
                        jobSeekerRegModel.SelectedStateID = model.SelectedStateID;
                        jobSeekerRegModel.Zip = model.Zip;
                        jobSeekerRegModel.Type = model.Type;
                        jobSeekerRegModel.Education = model.Education;
                        string exp = model.Experience + " " + model.DurationType;
                        jobSeekerRegModel.Experience = exp;
                        jobSeekerRegModel.WorkAuthorization = model.WorkAuthorization;
                        jobSeekerRegModel.PrimarySkills = model.PrimarySkills;
                        if (!string.IsNullOrEmpty(model.Zip))
                        {
                            if (IsUSorCanadianZipCode(model.Zip))
                            {
                                jobSeekerRegModel.Zip = model.Zip;
                            }
                            else
                                jobSeekerRegModel.Zip = "0";
                        }
                        else
                        {
                            jobSeekerRegModel.Zip = "0";
                        }

                        jobSeekerRegModel.ResumeName = postedFileName;
                        jobSeekerRegModel.FileType = postedFile.ContentType;                        
                        var result = client.Save<JobseekerRegistration>(GlobalValues.ApiJobSeekerReg, jobSeekerRegModel);
                        if (result.IsSuccessful)
                        {
                            TempData["message"] = "Profile has been saved successfully";
                            return RedirectToAction("Dashboard", "JobSeeker");
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLog.LogError(ex.Message);
                    }

                    model.StateList = GetStates();
                    model.JobCategories = MasterDetails.JobsCategories();
                    model.EducationList = MasterDetails.EducationList();
                    model.WorkAuthorizationList = MasterDetails.WorkAuthorizationList();
                    model.StatusList = MasterDetails.JobStatusList();
                    model.DurationList = MasterDetails.DurationType();
                    return View(model);
                }
                
            }
            model.StateList = GetStates();
            model.JobCategories = MasterDetails.JobsCategories();
            model.EducationList  = MasterDetails.EducationList ();
            model.WorkAuthorizationList = MasterDetails.WorkAuthorizationList();
            model.StatusList = MasterDetails.JobStatusList();
            model.DurationList = MasterDetails.DurationType(); 
            return View(model);
        }        
        public ActionResult EditJsDetails()
        {
            var profile = new JobseekerRegistration();

            profile.JobCategories = MasterDetails.JobsCategories();

            profile.StateList = MasterDetails.GetStates();
            profile.DurationList = MasterDetails.DurationType();
            profile.PaymentTypeList = MasterDetails.PaymentType();
            profile.WorkAuthorizationList = MasterDetails.WorkAuthorizationList();
            profile.EducationList = MasterDetails.EducationList();
            profile.StatusList = MasterDetails.JobStatusList();
            return View(profile);
        }
       
        public ActionResult Register()
        {
            if (IsAuthonticate())
            {                
                ApiClient client = new ApiClient();
                var urlDashboard = GlobalValues.ApiJobseekerDashboard + "?userid=" + basemodel.BaseUserId;
                var models = client.GetAsync(urlDashboard);
                if (models.Data != null)
                {
                    var jobModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DashboardModel>(models.Data);                   
                    if (jobModel.Profile!=null)
                    {
                        if(jobModel.Profile.Userid==basemodel.BaseUserId)
                        return RedirectToAction("Dashboard", "JobSeeker");
                    }

                }
                var profile = new JobseekerRegistration();
                profile.JobCategories = MasterDetails.JobsCategories();
                profile.StateList = MasterDetails.GetStates();
                profile.DurationList = MasterDetails.DurationType();
                profile.PaymentTypeList = MasterDetails.PaymentType();
                profile.WorkAuthorizationList = MasterDetails.WorkAuthorizationList();
                profile.EducationList = MasterDetails.EducationList();
                profile.StatusList = MasterDetails.JobStatusList();
                return View(profile);
            }
            else
              return RedirectToAction("Login", "Account");            
        }

        [HttpGet]
        public ActionResult EditJsDetails(string userid)
        {

            var profile = new JobseekerRegistration();            
            ApiClient client = new ApiClient();
            var apiUrl = GlobalValues.ApiEditJsDetails + "?Userid=" + userid;
            var models = client.GetAsync(apiUrl);
            if (models != null)
            {
                var jsregModels = JsonConvert.DeserializeObject<JobseekerRegistration>(models.Data);
                jsregModels.JobTitle = jsregModels.JobTitle;
                jsregModels.MobileNo = jsregModels.MobileNo;
                jsregModels.City = jsregModels.City;               
                jsregModels.StateList = MasterDetails.GetStates(); 
                jsregModels.Zip = jsregModels.Zip;               
                jsregModels.JobCategories = MasterDetails.JobsCategories(); 
                jsregModels.EducationList = MasterDetails.EducationList();
                string exp = jsregModels.Experience = jsregModels.Experience;
                string[] expyears = exp.Split(' ');
                jsregModels.Experience = expyears[0];
                jsregModels.DurationList = MasterDetails.DurationType(); 
                jsregModels.Experience = jsregModels.Experience;
                jsregModels.DurationType = expyears[1];
                jsregModels.WorkAuthorizationList = MasterDetails.WorkAuthorizationList(); 
                jsregModels.PrimarySkills = jsregModels.PrimarySkills;
                jsregModels.Resume = jsregModels.Resume;
                jsregModels.ResumeName = jsregModels.ResumeName;
                jsregModels.Status = jsregModels.Status;                
                return View(jsregModels);                
            }
            else
            {
                return RedirectToAction("Thankyou");
            }            
        }
        
        [HttpGet]
        public ActionResult UpdateResumeDetails(string RefId)
        {

            var profile = new ResumeDetail();
            ApiClient client = new ApiClient();
            var apiUrl = GlobalValues.ApiResJsDetails + "?RefId=" + RefId;
            var models = client.GetAsync(apiUrl);
            if (models != null)
            {
                var resgModels = JsonConvert.DeserializeObject<ResumeDetail>(models.Data);
                resgModels.UserId  = resgModels.UserId;
                resgModels.RefId = resgModels.RefId;   
                resgModels.JobTitle = resgModels.JobTitle;
                resgModels.Skills = resgModels.Skills;
                resgModels.Resume = resgModels.Resume;
                resgModels.ResumeName = resgModels.ResumeName;
                resgModels.StatusList  = MasterDetails.JobStatusList();        
                return View(resgModels);                
            }
            else
            {
                return RedirectToAction("Thankyou");
            }
            
        }


        [HttpPost]
        public ActionResult UpdateResumeDetails(ResumeDetail model, HttpPostedFileBase files)
        {
            var reseditModel = new ResumeDetail();
            if (ModelState.IsValid)
            {

                try
                {   
                    if (files != null)
                    {
                        Stream inputFileStream = Request.Files[0].InputStream;
                        byte[] documentBytes = new byte[inputFileStream.Length];
                        inputFileStream.Read(documentBytes, 0, documentBytes.Length);
                        HttpPostedFileBase postedFile = Request.Files[0];
                        string postedFileName = Path.GetFileName(postedFile.FileName);
                        string extension = Path.GetExtension(postedFile.FileName);

                        if (extension != "")
                        {
                            var arrlist = new List<string> { ".doc", ".docx", ".txt", ".pdf" };

                            if (!arrlist.Contains(extension))
                            {
                                ModelState.AddModelError("files", "File upload allows .doc, .pdf and .txt type only ");
                                model.StatusList = MasterDetails.JobStatusList();
                                return View(model);
                            }
                            reseditModel.Resume = documentBytes;
                            reseditModel.DocType = extension;
                        }
                        else
                        {

                            string strTxtRes = reseditModel.TextResume = model.TextResume.Trim();
                            int Text_Resume_Size = strTxtRes.Length;
                            byte[] TextBytes = null;
                            TextBytes = new ASCIIEncoding().GetBytes(strTxtRes.ToString());
                            inputFileStream.Read(TextBytes, 0, TextBytes.Length);
                            string textextension = ".txt";
                            reseditModel.Resume = TextBytes;
                            reseditModel.DocType = textextension;
                        }
                        reseditModel.ResumeName = postedFileName;
                        reseditModel.FileType = postedFile.ContentType;
                    }
                    else
                    {
                        reseditModel.Resume = new byte[0];
                        reseditModel.ResumeName = string.Empty;

                    }

                    reseditModel.UserId = model.UserId;
                    reseditModel.RefId = model.RefId;
                    reseditModel.JobTitle = model.JobTitle;
                    reseditModel.Skills = model.Skills;
                    reseditModel.Status = model.Status;

                    var client = new ApiClient();
                    var result = client.Update<ResumeDetail>(GlobalValues.ApiUpdateRsDetails, reseditModel);
                    if (result.IsSuccessful)
                    {
                        TempData["message"] = "Resume has been Updated Successfully";
                        return RedirectToAction("Dashboard", "JobSeeker");
                    }
                }
                catch (Exception ex)
                {
                    ErrorLog.LogError(ex.Message);
                }
            }
            model.StatusList = MasterDetails.JobStatusList();
            return View(model);            
          }
           
        





        [HttpPost]
        public ActionResult AddResume(ResumeDetail model)
        {
            if (ModelState.IsValid)
            {
                if (Request.Files.Count == 1)
                {

                    try
                    {
                        Stream inputFileStream = Request.Files[0].InputStream;
                        byte[] documentBytes = new byte[inputFileStream.Length];
                        inputFileStream.Read(documentBytes, 0, documentBytes.Length);
                        HttpPostedFileBase postedFile = Request.Files[0];
                        string postedFileName = Path.GetFileName(postedFile.FileName);
                        string extension = Path.GetExtension(postedFile.FileName);

                        ApiClient client = new ApiClient();
                        var reseditModel = new ResumeDetail();

                        if (extension != "")
                        {
                            reseditModel.Resume = documentBytes;
                            reseditModel.DocType = extension;
                        }
                        else
                        {
                            string strTxtRes = reseditModel.TextResume = model.TextResume.Trim();
                            int Text_Resume_Size = strTxtRes.Length;
                            byte[] TextBytes = null;
                            TextBytes = new ASCIIEncoding().GetBytes(strTxtRes.ToString());
                            inputFileStream.Read(TextBytes, 0, TextBytes.Length);
                            string textextension = ".txt";
                            reseditModel.Resume = TextBytes;
                            reseditModel.DocType = textextension;
                        }
                        reseditModel.UserId = basemodel.BaseUserId;
                        reseditModel.RefId = Guid.NewGuid().ToString();
                        reseditModel.JobTitle = model.JobTitle;
                        reseditModel.Skills = model.Skills;
                        reseditModel.ResumeName = postedFileName;
                        reseditModel.FileType = postedFile.ContentType;
                        var result = client.Save<ResumeDetail>(GlobalValues.ApiAddResume, reseditModel);
                        if (result.IsSuccessful)
                        {
                            TempData["message"] = "Resume has been saved successfully";
                            return RedirectToAction("Dashboard", "JobSeeker");
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLog.LogError(ex.Message);
                    }

                    return View(model);
                }
            }
            return View(model);
        }





        [HttpPost]
        public ActionResult EditJsDetails(JobseekerRegistration model)
        {
            if (ModelState.IsValid)
            {
                
                    try
                    {
                        
                        ApiClient client = new ApiClient();
                        var jobSeekerRegModel = new JobseekerRegistration();
                        jobSeekerRegModel.Userid = model.Userid;
                        jobSeekerRegModel.JobTitle = model.JobTitle;
                        jobSeekerRegModel.MobileNo = model.MobileNo;
                        jobSeekerRegModel.City = model.City;
                        jobSeekerRegModel.SelectedStateID = model.SelectedStateID;
                        jobSeekerRegModel.Zip = model.Zip;
                        jobSeekerRegModel.Type = model.Type;
                        jobSeekerRegModel.Education = model.Education;
                        string exp = model.Experience + " " + model.DurationType;
                        jobSeekerRegModel.Experience = exp;
                        jobSeekerRegModel.WorkAuthorization = model.WorkAuthorization;
                        jobSeekerRegModel.PrimarySkills = model.PrimarySkills;
                        if (!string.IsNullOrEmpty(model.Zip))
                        {
                            if (IsUSorCanadianZipCode(model.Zip))
                            {
                                jobSeekerRegModel.Zip = model.Zip;
                            }
                            else
                                jobSeekerRegModel.Zip = "0";
                        }
                        else
                        {
                            jobSeekerRegModel.Zip = "0";
                        }
                        
                        var result = client.Update<JobseekerRegistration>(GlobalValues.ApiJsUpdateDetails, jobSeekerRegModel);
                        if (result.IsSuccessful)
                        {
                        TempData["message"] = "Profile has been updated successfully ";
                        return RedirectToAction("Dashboard", "JobSeeker");
                    }
                    }
                    catch (Exception ex)
                    {
                        ErrorLog.LogError(ex.Message);
                    }

                    model.StateList = GetStates();
                    model.JobCategories = MasterDetails.JobsCategories();
                    model.EducationList = MasterDetails.EducationList();
                    model.WorkAuthorizationList = MasterDetails.WorkAuthorizationList();
                    model.StatusList = MasterDetails.JobStatusList();
                    model.DurationList = MasterDetails.DurationType();
                    return View(model);
                }

            model.StateList = GetStates();
            model.JobCategories = MasterDetails.JobsCategories();
            model.EducationList = MasterDetails.EducationList();
            model.WorkAuthorizationList = MasterDetails.WorkAuthorizationList();
            model.StatusList = MasterDetails.JobStatusList();
            model.DurationList = MasterDetails.DurationType();
            return View(model);
        }


        public ActionResult DeleteResumeDetails(string Refid)
        {
            if (IsAuthonticate())
            {

                ApiClient client = new ApiClient();
                var urlDashboard = GlobalValues.ApiDelResumeDetails;
                var result = client.Save<ResumeDetail>(GlobalValues.ApiDelResumeDetails, new ResumeDetail() { RefId = Refid });
                //return View(new DashboardModel());
                TempData["message"] = "Resume has been deleted successfully";
                return RedirectToAction("Dashboard", "JobSeeker");
            }
            else
            {
                return RedirectToAction("JsLogin", "Account");
            }
        }





    }

}