using Jobs4AllApp.Models;
using Jobs4AllApp.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Controllers
{
    public class JobPostController : BaseController
    {
        private BaseModel basemodel;

        public JobPostController() : base()
        {
            basemodel = getPermissions();
        }

        // GET: JobPost
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult SingleJobPost(string job="")
        {

            if (IsAuthonticate())
            {

                if (job == "new")
                {
                    return View(GetSettings(new JobPostModel(), ""));
                }

                ApiClient client = new ApiClient();
                var getJobPostUrl = GlobalValues.ApiGetPostingJobs + "?userid=" + basemodel.BaseUserId;
                var models = client.GetAsync(getJobPostUrl);
                if (models != null)
                {
                    var jobModels = JsonConvert.DeserializeObject<List<JobPostModel>>(models.Data);
                    if (jobModels.Count > 0)
                    {
                        return RedirectToAction("EmployerDashboard", "JobPost");
                    }

                }


                return View(GetSettings(new JobPostModel(), ""));
               

            }
            else
                return RedirectToAction("Login", "Account");



        }




        [HttpPost]
        public ActionResult SingleJobPost(JobPostModel model)
        {

            try
            {
                if (ModelState.IsValid)
                {

                    if (model.HowToAply == "Email")
                    {
                        if (!IsValidEmail(model.EmailOrUrl))
                        {
                            ModelState.AddModelError("EmailOrUrl", "Email Format is Invalid");
                            return View(GetSettings(model, ""));
                        }
                    }
                    else
                    {
                        if (!isValidUrl(model.EmailOrUrl))
                        {
                            ModelState.AddModelError("EmailOrUrl", "JobUrl Format is Invalid (Ex:http://www.abc.com)");
                            return View(GetSettings(model, ""));
                        }
                    }

                    model.Title = model.JobTitle;
                    model.JobUrl = model.EmailOrUrl;
                    model.JobPostRefId = Guid.NewGuid().ToString();
                    var urlBuilder =
                      new System.UriBuilder(Request.Url.AbsoluteUri)
                      {
                          Path = Url.Content("~/JobSearch/JobDetail")
                          ,
                          Query = "JobRefId=" + model.JobPostRefId
                      };
                    model.posted_url = urlBuilder.ToString();
                    ApiClient client = new ApiClient();
                    var result = new ApiClient().Save<JobPostModel>(GlobalValues.ApiJobPost, GetSettings(model,"SAVE"));
                    if (result.IsSuccessful)
                    {
                        if (Request.Form["Save"] != null)
                        {
                            return RedirectToAction("EmployerDashboard", "JobPost");
                        }
                        else
                        {
                            return RedirectToAction("PaymentForm", "Payment", new { @jobPostRefid = model.JobPostRefId });
                        }
                    }
                }
                else
                {

                    return View(GetSettings(model, ""));
                  
                }

            }
            catch (Exception ex)
            {
                return View(GetSettings(model, ""));
            }
            return View(GetSettings(model, ""));
        }


        public ActionResult EmployerDashboard()
        {

            if (IsAuthonticate())
            {

                var jobModels = new List<JobPostModel>();
                EmployerDashBoardModel model = new EmployerDashBoardModel();
                model.JobPosts = new List<JobPostModel>();

                ApiClient client = new ApiClient();
                var getJobPostUrl = GlobalValues.ApiGetPostingJobs + "?userid=" + basemodel.BaseUserId;
                var models = client.GetAsync(getJobPostUrl);
                if (models != null)
                {
                    if (models.Data != null)
                    {
                        jobModels = JsonConvert.DeserializeObject<List<JobPostModel>>(models.Data);
                        foreach (var item in jobModels)
                        {
                            item.JobTitle = item.Title;
                            item.strStatus = GetStatus(item.JobStatus);
                            item.JobLocation = item.JobLocation + "  " + item.City + " " + item.State;
                            if (item.JobStatus == 1)
                            {
                                item.options = "Payment";
                                item.url = "/Payment/paymentform?jobPostRefid=" + item.JobPostRefId;
                            }
                            item.strClosedDate = item.ClosedDate.ToShortDateString() == "1/1/0001" ? string.Empty : item.ClosedDate.ToShortDateString();




                        }
                        if (jobModels.Count > 0)
                        {
                            model.JobPosts = jobModels.OrderByDescending(x=>x.Posteddate).ToList();
                        }
                    }

                }

                return View(model);

            }
            else
                return RedirectToAction("Login", "Account");



        }

        public  bool isValidUrl (string url)
        {
            // [RegularExpression(@"(http|ftp|https)://[\w-]+(\.[\w-]+)+([\w.,@?^=%&:/~+#-]*[\w@?^=%&/~+#-])?", ErrorMessage = "Invalid Web Address. The complete web address is needed starting with http")]
            // string pattern = @"^(http|https|ftp)://[a-zA-Z0-9-.]+.[a-zA-Z]{2,3}(:[a-zA-Z0-9]*)?/?([a-zA-Z0-9-._?,'/\+&%$#=~])*[^.,)(s]$";

            string pattern = @"(http|ftp|https)://[\w-]+(\.[\w-]+)+([\w.,@?^=%&:/~+#-]*[\w@?^=%&/~+#-])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return reg.IsMatch(url);

        }

    bool IsValidEmail(string email)
        {
            try
            {
                var mail = new System.Net.Mail.MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public ActionResult JobDetail(string JobRefid)
        {

            ApiClient client = new ApiClient();
            var getJobPostUrl = GlobalValues.ApiJobDetails + "?JobRefId=" + JobRefid;
            var models = client.GetAsync(getJobPostUrl);
            if (models != null)
            {
                var jobModel = JsonConvert.DeserializeObject<JobPostModel>(models.Data);
                jobModel.JobCategories = MasterDetails.JobsCategories();
                jobModel.JobPostRefId = JobRefid;
                jobModel.StateList = MasterDetails.GetStates();
                jobModel.JobTitle = jobModel.Title;
                jobModel.EmailOrUrl = jobModel.JobUrl;
                jobModel.JobLocation = jobModel.JobLocation;
                var urlBuilder =
               new System.UriBuilder(Request.Url.AbsoluteUri)
               {
                   Path = Url.Content("~/JobSearch/JobDetail")
                   ,
                   Query ="JobRefId="+jobModel.JobPostRefId
               };

                Uri uri = urlBuilder.Uri;
                string url = urlBuilder.ToString();

                jobModel.url = url;
                if (jobModel.Status == 0)
                {
                    jobModel.strStatus = "IN-Active";
                }
                else
                {
                    jobModel.strStatus = "Active";
                }

                return View(jobModel);


            }
            else
            {
                return RedirectToAction("EmployerDashboar");
            }

            //  return View(model);

        }


        public ActionResult SingleJobPostEdit(string JobRefid)
        {

            ApiClient client = new ApiClient();
            var getJobPostUrl = GlobalValues.ApiJobDetails + "?JobRefId=" + JobRefid;
            var models= client.GetAsync(getJobPostUrl);
            if (models != null)
            {
                var jobModel = JsonConvert.DeserializeObject<JobPostModel>(models.Data);
           
                
                jobModel.JobPostRefId = JobRefid;
                jobModel.JobType = jobModel.JobType!=null?jobModel.JobType.Trim():"";
                jobModel.JobTitle = jobModel.Title;
                jobModel.EmailOrUrl = jobModel.JobUrl;
                jobModel.url = Url.Action("JobSearch", "JobDetail", new { JobRefId = jobModel.JobPostRefId });

                return View(GetSettings(jobModel,"EDIT"));


            }
            else
            {
                return RedirectToAction("EmployerDashboar");
            }

          //  return View(model);

        }


        

        [HttpPost]
        public ActionResult SingleJobPostEdit(JobPostModel model)
        {

            try
            {
                if (ModelState.IsValid)
                {

                    model.Title = model.JobTitle;
                    model.JobUrl = model.EmailOrUrl;


                    if (model.HowToAply == "Email")
                    {
                        if (!IsValidEmail(model.EmailOrUrl))
                        {
                            ModelState.AddModelError("EmailOrUrl", "Email Format is Invalid");
                            return View(GetSettings(model, "EDIT"));
                        }
                    }
                    else
                    {
                        if (!isValidUrl(model.EmailOrUrl))
                        {
                            ModelState.AddModelError("EmailOrUrl", "JobUrl Format is Invalid (Ex:http://www.abc.com)");
                            return View(GetSettings(model, "EDIT"));
                        }
                    }

                    ApiClient client = new ApiClient();
                    var result = new ApiClient().Save<JobPostModel>(GlobalValues.ApiUpdateJobPost, GetSettings(model,"UPDATE"));
                    if (result.IsSuccessful)
                    {
                        return RedirectToAction("EmployerDashboard", "JobPost");
                    }
                }
                else
                {
                   
                    return View(GetSettings(model, "EDIT"));
                }

            }
            catch (Exception ex)
            {
                return View(GetSettings(model, "EDIT"));
            }
            return View(GetSettings(model, "EDIT"));
        }




        private string GetStatus(int i)
    {
        if (i == 1)
        {
            return "Payment Pending";

        }
        else if (i == 2)
        {
            return "Published";
        }
       
        return "NO-Status";
    }

    private JobPostModel GetSettings(JobPostModel jobPostModel, string mode="")
        {
            if (mode == "SAVE")
            {
                jobPostModel.LastUpdatedDate = DateTime.Now;
                jobPostModel.JobStatus = 1; // Registrater             
                jobPostModel.Posteddate = DateTime.Now;

            }
            else if (mode == "UPDATE")
            {              
                jobPostModel.LastUpdatedDate = DateTime.Now;
                jobPostModel.Status = Convert.ToInt16( jobPostModel.SelStatus);
               
            }
            else if (mode == "EDIT")
            {
                jobPostModel.UserID = basemodel.BaseUserId;
                jobPostModel.JobCategories = MasterDetails.GetSelectListItems(MasterDetails.JobsCategories(), jobPostModel.JobType);
                jobPostModel.HowToAply = jobPostModel.HowToAply;
                jobPostModel.StateList = MasterDetails.GetSelectListItems(MasterDetails.GetStates(), jobPostModel.State);
                jobPostModel.DurationList = MasterDetails.GetSelectListItems(MasterDetails.DurationType(), jobPostModel.DurationType);
                jobPostModel.PaymentTypeList = MasterDetails.GetSelectListItems(MasterDetails.PaymentType(), jobPostModel.PaymentType);
                jobPostModel.WorkAuthorizationList = MasterDetails.GetSelectListItems(MasterDetails.WorkAuthorizationList(), jobPostModel.WorkAuthorization);
                jobPostModel.StatusList = MasterDetails.GetSelectListItems(MasterDetails.JobStatusList(), jobPostModel.Status.ToString());
                if (jobPostModel.Compensation == 0)
                {
                    jobPostModel.Compensation = null;
                }
                if (jobPostModel.Duration == 0)
                {
                    jobPostModel.Duration = null;
                }

                // jobPostModel.Compensation = jobPostModel == 0.0 ? null : jobPostModel.Compensation;
            }
            else
            {
                jobPostModel.UserID = basemodel.BaseUserId;
                jobPostModel.JobCategories = MasterDetails.JobsCategories();
                jobPostModel.HowToAply = "Url";
                jobPostModel.StateList = MasterDetails.GetStates();
                jobPostModel.DurationList = MasterDetails.DurationType();
                jobPostModel.PaymentTypeList = MasterDetails.PaymentType();
                jobPostModel.WorkAuthorizationList = MasterDetails.WorkAuthorizationList();

            }

            return jobPostModel;
        }
        
        public ActionResult jobPost()
        {


            //if (IsAuthonticate())
            return View(new JobPostModel());
            //else
             // return RedirectToAction("Login", "Account");

        }

       

        public ActionResult jobPost1()
        {
            return View(new JobPostModel());
        }

    }
}