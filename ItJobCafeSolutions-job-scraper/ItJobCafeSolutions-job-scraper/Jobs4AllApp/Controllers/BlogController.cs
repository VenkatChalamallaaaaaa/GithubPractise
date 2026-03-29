using Jobs4AllApp.Models.Blogs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Jobs4AllApp.Models;
using System.Data;
using System.Data.SqlClient;
using System.IO; 

namespace Jobs4AllApp.Controllers
{
    public class BlogController :BaseController 
    {
        // GET: BlogList
        public ActionResult Index()
        {
             return View();
            //return RedirectToRoute("BlogsubscriberInsert");
        }


        public ActionResult Articles()
        {
            return View(new BlogModel());
        }


        public ActionResult BlogList()
        {
            return View();
            
        }
        
        [HttpGet]       
        public ActionResult GetBlogList(string Cnt)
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
                    item.ImagePath = item.ImagePath ;
                    item.ModifiedTitle =item.ModifiedTitle;
                    item.trimdesc = WebUtility.HtmlDecode(item.trimdesc);                 
                }
                               
return Json(blgModels, JsonRequestBehavior.AllowGet); 
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Json("");
        }




        
        public ActionResult ArticleDetails(string Bid)
        {

            var BlogModel = new BlogModel();
            try
            {
                string IP = Request.ServerVariables["REMOTE_ADDR"].ToString();
                string useragent = Request.ServerVariables["HTTP_USER_AGENT"].ToString();
                //string Referer = Request.ServerVariables["HTTP_REFERER"].ToString();

               

                if (!string.IsNullOrEmpty(Bid))
                { 
                    ApiClient client = new ApiClient();
                    //var apiUrl = GlobalValues.ApiBlogDetails +  "?Bid=" + Bid;
                    var apiUrl = GlobalValues.ApiBlogDetails + "?IP=" + IP + "&Type=" + "View" + "&Bid=" + Bid;
                    var models = client.GetAsync(apiUrl); 
                    if (models != null)
                    {
                        var blgModels = JsonConvert.DeserializeObject<BlogModel>(models.Data);
                        blgModels.ImagePath =  blgModels.ImagePath;
                       //blgModels.ModifiedTitle = blgModels.ModifiedTitle;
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


        [HttpPost]        
        public ActionResult BlogSubscriberEmail(InsertBlogsubscriberEmail model)
        {
            if (ModelState.IsValid)
            {
                try
                {   
                                    
                    string Ipadress = Request.ServerVariables["REMOTE_ADDR"].ToString();
                    var blogsSubEmailModel = new InsertBlogsubscriberEmail();
                    blogsSubEmailModel.Emailid = model.Emailid;
                    blogsSubEmailModel.Source = "ArticlesList";
                    blogsSubEmailModel.Ip = model.Ip = Ipadress;
                    ApiClient client = new ApiClient();
                    var apiUrl = GlobalValues.ApiBlogSubscomEmail;
                    var result = client.Save<InsertBlogsubscriberEmail>(apiUrl, model);                                    
                if (result.IsSuccessful)
                {                                           
                        return Json("Success");
                        
                }
            }
                catch (Exception ex)
                {
                    ErrorLog.LogError(ex.Message);
                }

                return Json("Success");
            }
            return Json("Success"); 
        }


        //public ActionResult EditArticle(string Bid)
        //{

        //    var BlogModel = new BlogModel();
        //    try
        //    {
        //        string IP = Request.ServerVariables["REMOTE_ADDR"].ToString();
        //        if (!string.IsNullOrEmpty(Bid))
        //        {
        //            ApiClient client = new ApiClient();
        //            //var apiUrl = GlobalValues.ApiBlogDetails +  "?Bid=" + Bid;
        //            var apiUrl = GlobalValues.ApiBlogDetails + "?IP=" + IP + "&Type=" + "View" + "&Bid=" + Bid;
        //            var models = client.GetAsync(apiUrl);
        //            if (models != null)
        //            {
        //                var blgModels = JsonConvert.DeserializeObject<BlogModel>(models.Data);


        //                return View(blgModels);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.LogError(ex.Message);
        //    }

        //    return View(new BlogModel());
        //}



        //[HttpPost]
        //public ActionResult EditArticle(BlogsAdminModel model, HttpPostedFileBase file)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        try
        //        {

        //            string path = Path.Combine(Server.MapPath("~/Images/BlogImages"), Path.GetFileName(file.FileName));
        //            file.SaveAs(path);
        //            string ImagePath = file.FileName;

        //            ApiClient BlgAdminclient = new ApiClient();
        //            var apiUrl = GlobalValues.ApiBlgAdminPostArticle;

        //            var blogsAdminModelModel = new BlogsAdminModel();
        //            blogsAdminModelModel.Title = model.Title;
        //            blogsAdminModelModel.keywords = model.keywords;
        //            blogsAdminModelModel.Description = model.Description;
        //            blogsAdminModelModel.Author = model.Author;
        //            blogsAdminModelModel.file = ImagePath;
        //            blogsAdminModelModel.Details = model.Details;
        //            blogsAdminModelModel.Meta = model.Meta;
        //            var result = BlgAdminclient.Save<BlogsAdminModel>(apiUrl, blogsAdminModelModel);
        //            if (result.IsSuccessful)
        //            {

        //                AddAlert(AlertStyles.Success, "Article Posted Sucessfully");
        //                ModelState.Clear();
        //                return View(new BlogsAdminModel());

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

        public ActionResult TestArticle()
        {
            return View();

        }
         
        public ActionResult BlogComments(InsertBlogComments model)
        {
            if (ModelState.IsValid)
            {            
                try
                {                    
                    string Ipadress = Request.ServerVariables["REMOTE_ADDR"].ToString();                   
                    var blogsSubEmailModel = new InsertBlogComments();
                    blogsSubEmailModel.Bid = model.Bid;
                    blogsSubEmailModel.Name = model.Name; 
                    blogsSubEmailModel.Email = model.Email;
                    blogsSubEmailModel.Comments = model.Comments;
                    blogsSubEmailModel.IpAddress = model.IpAddress = Ipadress;
                    ApiClient client = new ApiClient();
                    var apiUrl = GlobalValues.ApiBlogComments;
                    var result = client.Save<InsertBlogComments>(apiUrl, model);                    
                    if (result.IsSuccessful)
                    {                        
                        return Json("Success");
                    }
                }

                catch (Exception ex)
                {
                    ErrorLog.LogError(ex.Message);
                }

                return Json("Success");
            }
            return Json("Success");
        }

    }
}
    
