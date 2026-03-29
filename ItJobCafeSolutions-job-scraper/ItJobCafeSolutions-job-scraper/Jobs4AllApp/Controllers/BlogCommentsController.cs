using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobs4AllApp.Models.Blogs;
using Newtonsoft.Json;
using Jobs4AllApp.Models;
using System.IO;
using System.Configuration;


namespace Jobs4AllApp.Controllers
{
    public class BlogCommentsController : Controller
    {
        // GET: BlogComments
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult BlogSubscriberEmail()
        {
            //return View();
            return RedirectToRoute("BlogsubscriberInsert");
        }


        [HttpPost]
        public ActionResult BlogSubscriberEmail(BlogsubscriberInsert model)
        {

            if (ModelState.IsValid)
            {

                try
                {
                    string textboxValue = Request.Form["Emailid"];
                    ApiClient BlgSubEmailclient = new ApiClient();
                    var apiUrl = GlobalValues.ApiBlogSubscomEmail;

                    var blogsSubscriberEmailModel = new BlogsubscriberInsert();
                    blogsSubscriberEmailModel.Emailid = textboxValue;
                    blogsSubscriberEmailModel.Source = "Test";
                    blogsSubscriberEmailModel.Ip = Request.ServerVariables["REMOTE_ADDR"].ToString();


                    var result = BlgSubEmailclient.Save<BlogsubscriberInsert>(apiUrl, blogsSubscriberEmailModel);
                    if (result.IsSuccessful)
                    {

                        AddAlert(AlertStyles.Success, "Email Inserted Sucessfully");
                        ModelState.Clear();
                        return View(new BlogsubscriberInsert());

                    }
                }

                catch (Exception ex)
                {
                    ErrorLog.LogError(ex.Message);
                }

                return View(model);


            }
            return View();


        }

        private void AddAlert(string success, string v)
        {
            throw new NotImplementedException();
        }
    }
}