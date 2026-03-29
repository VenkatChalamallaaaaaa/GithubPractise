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



namespace Jobs4AllApp.Controllers
{
    public class ArticleDetailsController : Controller
    {
        // GET: GetIndividualArticle
        public ActionResult Index()
        {
            return View();
        }


       // [HttpGet]
        public ActionResult ArticleDetails(string Bid)
        {

            List<ArtIndividualModel> sourceList = new List<ArtIndividualModel>();
        
            try
            {               
                //if (Request.QueryString["Bid"] != null)
                //{
                                                    
                //    ApiClient client = new ApiClient();                    
                //    var apiUrl = GlobalValues.ApiBlogDetails "/?"
                //    var models = client.GetAsync(apiUrl);                                                          
                //    if (models != null)
                //    {
                //        var blgModels = JsonConvert.DeserializeObject<List<BlogModel>>(models.Data);
                        
                        
                        
                //      ;
                //        return View(blgModels);
                //}
               
               
                
                
           }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }

            return Json(new List<BlogModel>());
        }




        }

    }
