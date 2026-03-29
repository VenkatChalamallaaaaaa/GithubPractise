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
using Mirabeau.MsSql.Library;
using System.Runtime.Remoting.Contexts;

namespace Jobs4AllApp.Controllers
{
    
    public class JobProcessController : Controller
    {
        public JobProcessController()
        {
        }

        public ActionResult wtj1(string Id)
        {

            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;

            var joburl = GetLatestJobDetail(new LogModel()
            {
                Source = "WTJ1",
                Id = Id,
                IpAddress = IpAddress,
                userid = string.Empty,
                Notes = "",
                Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
                userAgent = System.Web.HttpContext.Current.Request.UserAgent

            });
            if (string.IsNullOrEmpty(joburl))
            {

                return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            }
            else
            {
                return Redirect(joburl);
            }
        }

        public ActionResult jlk1(string Id)
        {

            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;

            var joburl = GetLatestJobDetail(new LogModel()
            {
                Source = "JLK1",
                Id = Id,
                IpAddress = IpAddress,
                userid = string.Empty,
                Notes = "",
                Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
                userAgent = System.Web.HttpContext.Current.Request.UserAgent

            });


            if (string.IsNullOrEmpty(joburl))
            {

                return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            }
            else
            {
                return Redirect(joburl);
            }
        }


        public ActionResult getjlk(string Id,string click_id="")
        {
           // string clickID = System.Web.HttpContext.Current.Request.QueryString["click_id"].ToString();
            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;

            var joburl = GetLatestJobDetail(new LogModel()
            {
                Source = "jlk1",
                Id = Id,
                IpAddress = IpAddress,
                userid = click_id,
                Notes = "",
                Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
                userAgent = System.Web.HttpContext.Current.Request.UserAgent

            });


            if (string.IsNullOrEmpty(joburl))
            {

                return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            }
            else
            {
                return Redirect(joburl);
            }
        }

        public ActionResult getnlC(string Id)
        {
            // string clickID = System.Web.HttpContext.Current.Request.QueryString["click_id"].ToString();
            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;

            var joburl = GetLatestJobDetail(new LogModel()
            {
                Source = "NLC",
                Id = Id,
                IpAddress = IpAddress,
                userid ="jobs4all",
                Notes = "",
                Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
                userAgent = System.Web.HttpContext.Current.Request.UserAgent

            });


            if (string.IsNullOrEmpty(joburl))
            {

                return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            }
            else
            {
                return Redirect(joburl);
            }
        }

        public ActionResult getmsc(string Id)
        {
            // string clickID = System.Web.HttpContext.Current.Request.QueryString["click_id"].ToString();
            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;

            var joburl = GetLatestJobDetail(new LogModel()
            {
                Source = "MSC",
                Id = Id,
                IpAddress = IpAddress,
                userid = "jobs4all",
                Notes = "",
                Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
                userAgent = System.Web.HttpContext.Current.Request.UserAgent

            });


            if (string.IsNullOrEmpty(joburl))
            {

                return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            }
            else
            {
                return Redirect(joburl);
            }
        }

        public ActionResult getj2c(string Id)
        {

            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;
            
            var joburl = GetLatestJobDetail(new LogModel()
            {
                Source = "j2c",
                Id = Id,
                IpAddress = IpAddress,
                userid = string.Empty,
                Notes = "",
                Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
                userAgent = System.Web.HttpContext.Current.Request.UserAgent

            });


            if (string.IsNullOrEmpty(joburl))
            {

                return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            }
            else
            {
                return Redirect(joburl);
            }
        }

        public ActionResult career(string Id)
        {
           var  url = "https://itjobcafe.com/jobprocess/myjob/" + Id;
            return Redirect(url);            
        }

        public ActionResult kk1(string Id)
        {

            var url = "https://itjobcafe.com/jobprocess/Getj4/" + Id;
            return Redirect(url);

            //var joburl = GetLatestJobDetail(new LogModel()
            //{
            //    Source = "kk1",
            //    Id = Id,
            //    IpAddress = IpAddress,
            //    userid = string.Empty,
            //    Notes = "",
            //    Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
            //    userAgent = System.Web.HttpContext.Current.Request.UserAgent

            //});


            //if (string.IsNullOrEmpty(joburl))
            //{

            //    return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            //}
            //else
            //{
            //    return Redirect(joburl);
            //}
        }

        public ActionResult getjc(string Id)
        {

            var url = "https://itjobcafe.com/jobprocess/getjck/" + Id;
            return Redirect(url);

            //var joburl = GetLatestJobDetail(new LogModel()
            //{
            //    Source = "kk1",jc
            //    Id = Id,
            //    IpAddress = IpAddress,
            //    userid = string.Empty,
            //    Notes = "",
            //    Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
            //    userAgent = System.Web.HttpContext.Current.Request.UserAgent

            //});


            //if (string.IsNullOrEmpty(joburl))
            //{

            //    return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            //}
            //else
            //{
            //    return Redirect(joburl);
            //}
        }

        public ActionResult directjobS(string Id)
        {

            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;

            var joburl = GetLatestJobDetail(new LogModel()
            {
                Source = "J4A",
                Id = Id,
                IpAddress = IpAddress,
                userid = string.Empty,
                Notes = "",
                Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
                userAgent = System.Web.HttpContext.Current.Request.UserAgent

            });





            if (string.IsNullOrEmpty(joburl))
            {

                return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            }
            else
            {
                return Redirect(joburl);
            }
        }

        public ActionResult jobboard(string Id)
        {

            var IpAddress = GetIp();
            var ref1 = System.Web.HttpContext.Current.Request.UserAgent;

            var joburl = GetLatestJobDetail(new LogModel()
            {
                Source = "J4A",
                Id = Id,
                IpAddress = IpAddress,
                userid = string.Empty,
                Notes = "",
                Ref = System.Web.HttpContext.Current.Request.UrlReferrer != null ? System.Web.HttpContext.Current.Request.UrlReferrer.ToString() : string.Empty,
                userAgent = System.Web.HttpContext.Current.Request.UserAgent

            });





            if (string.IsNullOrEmpty(joburl))
            {

                return RedirectToAction("jobs", "JobSearch", new { q = "", l = "", typ = "" });
            }
            else
            {
                return Redirect(joburl);
            }
        }


        private  string GetIp()
        {
            string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            return ip;
        }
        private string GetLatestJobDetail(LogModel logModel)
        {
            if (logModel.Source.Length > 15)
            {
                return "https://www.itjobbcafe.com";
            }

            return SqlHelper.GetJobDetails(logModel);


            //var apiUrl = GlobalValues.ApiGetLatestJobDetails;
            //try
            //{
            //    var models = _apiClient.Save<LogModel>(apiUrl,logModel);
            //    if (models != null)
            //    {
            //        var jobDetail = JsonConvert.DeserializeObject<string>(models.Data);
            //        return jobDetail;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    return "";

            //}
            //return "";
        }
    }
}