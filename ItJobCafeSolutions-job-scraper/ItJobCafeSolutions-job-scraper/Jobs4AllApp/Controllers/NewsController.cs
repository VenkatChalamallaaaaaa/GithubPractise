using Jobs4AllApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Controllers
{
    public class NewsController : Controller
    {
        // GET: News
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult LatestNews()
        {
            
            var Details = new List<NewsModel>();
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://news.google.com/news?q=" + "US Careers" + " Employment" + "Jobs" + "Tech jobs" + "IT Jobs" + "Recruitment" + "HRTech" + "&output=rss");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var result = client.GetAsync("http://news.google.com/news?q=" + "US Careers" + "&output=rss").Result;
            Stream receiveStream = result.Content.ReadAsStreamAsync().Result;
            StreamReader readStream = null;
            readStream = new StreamReader(receiveStream);
            string data = readStream.ReadToEnd();
            DataSet ds = new DataSet();
            StringReader reader = new StringReader(data);
            ds.ReadXml(reader);
            DataTable dtGetNews = new DataTable();
            if (ds.Tables.Count > 3)
            {
                dtGetNews = ds.Tables["item"];
                foreach (DataRow dtRow in dtGetNews.Rows)
                {
                    var DataObj = new NewsModel();
                    DataObj.title = dtRow["title"].ToString();
                    DataObj.link = dtRow["link"].ToString();
                    DataObj.item_id = dtRow["item_id"].ToString();
                    DataObj.PubDate = dtRow["pubDate"].ToString();
                    DataObj.Description = dtRow["description"].ToString();
                    Details.Add(DataObj);
                }
            }
            return View(Details);
           
        }

    }
}