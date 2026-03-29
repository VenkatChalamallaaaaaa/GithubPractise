using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Jobs4AllApp
{
    public static class GlobalValues
    {
        #region Api Links
        public static string ApiJobboard { get { return @"/api/JobBoard"; } }
        public static string ApiJobsLog { get { return @"/api/JobsLog"; } }
        public static string ApiJobsDetail { get { return @"/api/Itjobs"; } }
        public static string ApiJobSearch { get { return @"/api/JobSearch"; } }
        public static string ApiJobSearchGetStates { get { return @"/api/JobSearch/GetStates"; } }
        public static string ApiUnsubGetReasons { get { return @"/api/Home/GetReasons"; } }
        public static string ApiJobSearchGetTitles { get { return @"/api/JobSearch/GetJobTitle"; } }
        public static string ApiJobLogger { get { return @"/api/JobsLogger"; } }
        public static string ApiEmailTrack { get { return @"/api/EmailTrack"; } }
        public static string ApiJobSeekerCreate { get { return @"/api/JobSeeker"; } }
        public static string ApiJobCreateContact { get { return @"/api/JobSeeker/CreateContact"; } }
        public static string ApiBlgAdminPostArticle { get { return @"/api/BlogAdmin/PostArticleFromAdmin"; } }
        public static string ApiBlgAdminDeleteArticle { get { return @"/api/BlogAdmin/DeleteArticle"; } }

        public static string ApiUnsubEmailsInsert{ get { return @"/api/Home/Unsubscribe"; } }

        public static string ApiBlog { get { return @"api/Blogs/GetBlogs"; } }
        public static string ApiBlogDetails { get { return @"api/Blogs/GetBlogDetail"; } }

        public static string ApiEditJsDetails { get { return @"api/JobSeeker/EditJsDetails"; } }
        public static string ApiResJsDetails { get { return @"api/JobSeeker/UpdateResDetails"; } }
        
        public static string ApiBlogSubscomEmail { get { return @"api/Blogs/BlogSubscriberEmail"; } }
        public static string ApiBlogComments { get { return @"api/Blogs/BlogComments"; } }
        public static string ApiJobPost { get { return @"api/JobPost/CreateJobPost"; } }

        public static string ApiJobSeekerReg { get { return @"api/JobSeeker/Register"; } }
        public static string ApiJsUpdateDetails { get { return @"api/JobSeeker/UpdateJsDetails"; } }

        public static string ApiUpdateRsDetails { get { return @"api/JobSeeker/EditsDetails"; } }

        public static string ApiAddResume { get { return @"api/JobSeeker/AddResume"; } }

        //public static string ApiPackagesList { get { return @"api/Packages/GetPackages"; } }
        public static string ApiPackagesList { get { return @"api/Payment/GetPackages"; } }
        public static string PaymentConfirmation { get { return @"api/Payment/GetConfirmation"; } }
        public static string ApiPaymentComp { get { return @"api/Payment/PaymentComplete"; } }

        public static string ApiEmpList { get { return @"api/Payment/GetEmployer"; } }

        public static string ApiPayment { get { return @"api/Payment/PaymentForm"; } }

        public static string ApiAuthresDatInsert { get { return @"api/Payment/AuthResData"; } }

        #region Account Related

        public static string baseUrl { get { return ConfigurationManager.AppSettings["baseUrl"]; } }
        public static string ApiAccountTokenUrl { get { return baseUrl + @"/api/Account/token"; } }
        public static string ApiAccountJSTokenUrl { get { return baseUrl + @"/api/Account/Jstoken"; } }
        public static string ApiAccountForgotUrl { get { return baseUrl + @"/api/Account/token2"; } }
        public static string ApiAccountForgotResetUrl { get { return baseUrl + @"/api/Account/ResetPassword"; } }
        public static string ApiAccountRegistrationUrl { get { return baseUrl + @"/api/Account/Register"; } }
        public static string ApiAccountPermissions { get { return @"/api/Account/GetVerificationCode"; } }
        public static string ApiActivateAccount { get { return @"/api/Account/GetActivateAccount"; } }
        public static string ApiGetUserByCode { get { return @"/api/Account/GetUserByCode"; } }

        public static string ApiGetPostingJobs { get { return @"/api/JobPost/GetPostingJobs"; } }


        public static string ApiJobDetails { get { return @"/api/JobPost/GetJobDetail"; } }

        public static string ApiUpdateJobPost { get { return @"/api/JobPost/UpdateJobPost"; } }
        



        public static string APIUSERVERIFICATIONCODE { get { return @"/api/Account/GetUserVerificationCode"; } }
        

        #endregion

        public static double ExpirtyTime { get { return 10.0; } }


        public static string ApiJobseekerDashboard { get { return @"/api/JobSeeker/GetDashboard"; } }

        public static string ApiDelResumeDetails { get { return @"/api/JobSeeker/DelteteResumeDetail"; } }

        public static string ApiJobseekerDownload { get { return @"/api/JobSeeker/DownloadResume"; } }

      

        #endregion
    }
}