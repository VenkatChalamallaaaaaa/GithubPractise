
using Jobs4AllApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Controllers
{
    public class BaseController : Controller
    {
        public BaseController()
        {

            TempData.Remove(Alert.TempDataKey);
            //ViewData[Alert.TempDataKey] = null;
        }
        protected override void OnActionExecuting(ActionExecutingContext ctx)
        {
            base.OnActionExecuting(ctx);
            ViewBag.IsAuthenticated = false;
            ViewBag.UserName = string.Empty;
            if (HttpContext.Request.Cookies["UserID"] != null)
            {
                var userID = HttpContext.Request.Cookies["UserID"].Value;
                var authCookie1 = HttpContext.Request.Cookies["Token"];
                if (!string.IsNullOrEmpty(userID))
                {
                    ViewBag.IsAuthenticated = true;
                    ViewBag.UserName = userID;
                  
                }
            }
            else
            {
                ViewBag.IsAuthenticated = false;
            }
        }

        public string GetUserId()
        {
            //if (!string.IsNullOrEmpty(ViewBag.UserName))
            //{
            //    return ViewBag.UserName.toString();
            //}
            return "";
        }
        public bool IsAuthonticate()
        {
            return ViewBag.IsAuthenticated;
        }
        public BaseModel getPermissions()
        {
            ApiClient client = new ApiClient();
            var client1 = client;
            BaseModel model = new BaseModel();
            if (ViewBag.IsAuthenticated == null || ViewBag.Edit == null)
            {
                var result = client.GetAsync(GlobalValues.ApiAccountPermissions);
                if (result.Data != null)
                {
                    model = JsonConvert.DeserializeObject<BaseModel>(result.Data);
                    if (result.IsSuccessful)
                    {
                        
                        ViewBag.UserID = model.BaseUserId;
                        ViewBag.FirstName = model.FirstName;
                        ViewBag.LastName = model.LastName;
                        
                        return model;
                    }
                    else
                    {
                        RedirectToAction("Login", "Account");
                        // model.Edit = false;
                    }
                }
                else
                {
                    RedirectToAction("Login", "Account");
                }
            }
            return model;
        }

        public Boolean IsEditPermission()
        {
            if (ViewBag.IsAuthenticated == null)
                return false;
            else
            {
                if (ViewBag.Edit)
                {
                    return true;
                }
                else
                {
                    return false;

                }
            }
        }
    
       
       


    public void AddAlert(string alertStyle, string message, string page = "Global")
        {
            var alerts = TempData.ContainsKey(Alert.TempDataKey)
                ? (List<Alert>)TempData[Alert.TempDataKey]
                : new List<Alert>();
            alerts.Clear();
            alerts.Add(new Alert
            {
                AlertStyle = alertStyle,
                Message = message,
                Page = page
            });

            TempData[Alert.TempDataKey] = alerts;
        }

        protected void TrackEvent(string category, string action, string label = null,
         decimal? value = null, bool? nonInteraction = null)
        {
            const string tempDataKey = "GoogleAnalyticsEvents";

            var intValue = Convert.ToInt32(value);

            var events = (List<GoogleEventModel>)TempData[tempDataKey]
                ?? new List<GoogleEventModel>();
            events.Add(new GoogleEventModel
            {
                Category = category,
                Action = action,
                Label = label,
                Value = intValue,
                NonInteraction = nonInteraction,
            });

            TempData[tempDataKey] = events;
        }

    }
}