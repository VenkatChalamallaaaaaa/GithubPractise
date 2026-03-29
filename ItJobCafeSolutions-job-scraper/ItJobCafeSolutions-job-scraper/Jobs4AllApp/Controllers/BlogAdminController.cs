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
using System.Net;

namespace Jobs4AllApp.Controllers
{
    public class BlogAdminController : BaseController 
    {
        // GET: BlogAdmin
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult PostArticleFromAdmin()
        {
            ViewBag.Message = "Your BlogAdmin page.";

            return View(new BlogsAdminModel());
        }



        public ActionResult EditArticleFromAdmin()
        {
            ViewBag.Message = "Your Edit BlogAdmin page.";

            return View();
        }
        //public ActionResult EditArticle()
        //{
        //    ViewBag.Message = "Your Edit Article.";

        //    return View();
        //}

        [HttpGet]
        public ActionResult EditArticleFromAdmin(string Cnt)
       {

            List<BlogModel> sourceList = new List<BlogModel>();
            try
            {
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiBlog + "?Cnt=" + 1;
                var models = client.GetAsync(apiUrl);
                var blgModels = JsonConvert.DeserializeObject<List<BlogModel>>(models.Data);
                foreach (var item in blgModels)
                {
                    item.ImagePath = item.ImagePath;
                    item.ModifiedTitle = item.ModifiedTitle;
                    item.trimdesc = WebUtility.HtmlDecode(item.trimdesc);
                }

                //return Json(blgModels, JsonRequestBehavior.AllowGet);
                return View(blgModels); 
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Json("");
        }
        [HttpGet]
        public ActionResult EditArticle(string Bid)
        {

            var BlogModel = new BlogsAdminModel();
            try
            {
                string IP = Request.ServerVariables["REMOTE_ADDR"].ToString();
                if (!string.IsNullOrEmpty(Bid))
                {
                    ApiClient client = new ApiClient();
                    //var apiUrl = GlobalValues.ApiBlogDetails + "?Bid=" + Bid;
                    var apiUrl = GlobalValues.ApiBlogDetails + "?IP=" + IP + "&Type=" + "View" + "&Bid=" + Bid;
                    var models = client.GetAsync(apiUrl);
                    if (models != null)
                    {
                        var blgModels = JsonConvert.DeserializeObject<BlogsAdminModel>(models.Data);
                        blgModels.Title = blgModels.Title;
                        blgModels.keywords = blgModels.keywords;
                        blgModels.Description = blgModels.Description;
                        blgModels.Author = blgModels.Author;
                        blgModels.file  = blgModels.file;
                        blgModels.Details = blgModels.Details;
                       // blgModels.MetaDescription = blgModels.MetaDescription;           

                        return View(blgModels);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return View(new BlogModel());
        }



        public ActionResult BlogSubscriberEmail()
        {
            ViewBag.Message = "Your BlogAdmin page.";

            return View();
        }

        [HttpPost]
        public ActionResult EditArticle(BlogsAdminModel model)
        {             
          
          if (ModelState.IsValid)
            {

                try
                {
                    HttpPostedFileBase postedFile = Request.Files["file"];
                    if (postedFile.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(postedFile.FileName);
                        var path = Path.Combine(Server.MapPath("~/Images/BlogImages"), fileName);
                        postedFile.SaveAs(path);
                    }
                   
                    string ImagePath = postedFile.FileName;

                    ApiClient BlgAdminclient = new ApiClient();
                    var apiUrl = GlobalValues.ApiBlgAdminPostArticle;

                    var blogsAdminModelModel = new BlogsAdminModel();
                   // blogsAdminModelModel.Sno = model.Sno; 
                    blogsAdminModelModel.Title = model.Title;
                    blogsAdminModelModel.keywords = model.keywords;
                    blogsAdminModelModel.Description = model.Description;
                    blogsAdminModelModel.Author = model.Author;
                    blogsAdminModelModel.file = ImagePath;
                    blogsAdminModelModel.Details = model.Details;
                    blogsAdminModelModel.MetaDescription = model.MetaDescription;
                    var result = BlgAdminclient.Save<BlogsAdminModel>(apiUrl, blogsAdminModelModel);
                    if (result.IsSuccessful)
                    {

                        AddAlert(AlertStyles.Success, "Updated Sucessfully");
                        ModelState.Clear();
                        return View(new BlogsAdminModel());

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





        [HttpPost]
        public ActionResult PostArticleFromAdmin(BlogsAdminModel model)
        {

            if (ModelState.IsValid)
            {
               
                try
                {

                    HttpPostedFileBase postedFile = Request.Files["file"];
                   
                    /*if (postedFile.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(postedFile.FileName);
                        var path = Path.Combine(Server.MapPath("~/Images/BlogImages"), fileName);
                        postedFile.SaveAs(path);
                    } */

                    string ImagePath = postedFile.FileName;

                    ApiClient BlgAdminclient = new ApiClient();
                    var apiUrl = GlobalValues.ApiBlgAdminPostArticle;

                    var blogsAdminModelModel = new BlogsAdminModel();
                    blogsAdminModelModel.Title = model.Title;
                    blogsAdminModelModel.keywords = model.keywords;
                    blogsAdminModelModel.Description = model.Description;
                    blogsAdminModelModel.Author = model.Author;
                    blogsAdminModelModel.file = ImagePath;                
                    blogsAdminModelModel.Details = model.Details;  
                    
                  //  blogsAdminModelModel.MetaDescription = model.MetaDescription; 
                    var result = BlgAdminclient.Save<BlogsAdminModel>(apiUrl, blogsAdminModelModel);
                    if (result.IsSuccessful)
                    {

                        AddAlert(AlertStyles.Success, "Article Posted Sucessfully");
                        ModelState.Clear();
                        return View(new BlogsAdminModel());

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



        public ActionResult DeleteArticle(int id)
        {

            List<BlogModel> sourceList = new List<BlogModel>();
            try
            {
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiBlgAdminDeleteArticle+"?Sno="+id;
                var models = client.GetAsync(apiUrl);
                RedirectToAction("editarticlefromadmin");
               
                //return Json(blgModels, JsonRequestBehavior.AllowGet);
                //return View();
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Json("");
        }


        public ActionResult Delete1(int Sno)
        { 

            List<BlogModel> sourceList = new List<BlogModel>();
            try
            {
                ApiClient client = new ApiClient();
                var apiUrl = GlobalValues.ApiBlog;//+ "?Sno=" Sno;
                var models = client.GetAsync(apiUrl);
                var blgModels = JsonConvert.DeserializeObject<List<BlogModel>>(models.Data);
                foreach (var item in blgModels)
                {
                    item.ImagePath = item.ImagePath;
                    item.ModifiedTitle = item.ModifiedTitle;
                    item.trimdesc = WebUtility.HtmlDecode(item.trimdesc);
                }

                //return Json(blgModels, JsonRequestBehavior.AllowGet);
                return View(blgModels);
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Json("");
        }





        //[HttpPost]
        //public ActionResult BlogSubscriberEmail(BlogsubscriberInsert model)
        //{

        //    if (ModelState.IsValid)
        //    {

        //        try
        //        {
        //           string textboxValue = Request.Form["Emailid"];
        //            ApiClient BlgSubEmailclient = new ApiClient();
        //            var apiUrl = GlobalValues.ApiBlogSubscriberEmail;

        //            var blogsSubscriberEmailModel = new BlogsubscriberInsert();
        //            blogsSubscriberEmailModel.Emailid  = textboxValue;
        //            blogsSubscriberEmailModel.Source = "Test";
        //            blogsSubscriberEmailModel.Ip = Request.ServerVariables["REMOTE_ADDR"].ToString();


        //            var result = BlgSubEmailclient.Save<BlogsubscriberInsert>(apiUrl, blogsSubscriberEmailModel);
        //            if (result.IsSuccessful)
        //            {

        //                AddAlert(AlertStyles.Success, "Email Inserted Sucessfully");
        //                ModelState.Clear();
        //                return View(new BlogsubscriberInsert());

        //            }
        //        }

        //        catch (Exception ex)
        //        {
        //            ErrorLog.LogError(ex.Message);
        //        }

        //        return View(model);


        //    }
        //    return View();


        //}


    }
}