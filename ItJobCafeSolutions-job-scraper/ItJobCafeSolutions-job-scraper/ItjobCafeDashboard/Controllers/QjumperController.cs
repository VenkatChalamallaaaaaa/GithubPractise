using ItjobCafeDashboard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;


namespace ItjobCafeDashboard.Controllers
{
    public class QjumperController : Controller
    {
        // GET: Qjumper
        public ActionResult Index()
        {
            List<string> states = new List<string>
            {
                "Alabama", "Alaska", "Arizona", "Arkansas", "California", "Colorado",
                "Connecticut", "Delaware", "Florida", "Georgia", "Hawaii", "Idaho",
                "Illinois", "Indiana", "Iowa", "Kansas", "Kentucky", "Louisiana",
                "Maine", "Maryland", "Massachusetts", "Michigan", "Minnesota",
                "Mississippi", "Missouri", "Montana", "Nebraska", "Nevada",
                "New Hampshire", "New Jersey", "New Mexico", "New York",
                "North Carolina", "North Dakota", "Ohio", "Oklahoma", "Oregon",
                "Pennsylvania", "Rhode Island", "South Carolina", "South Dakota",
                "Tennessee", "Texas", "Utah", "Vermont", "Virginia", "Washington",
                "West Virginia", "Wisconsin", "Wyoming"
            };

            ViewBag.StateList = new SelectList(states);
            return View(new ClsQJumper());
        }
        [HttpPost]
        public ActionResult Index(ClsQJumper jumpers)
        {
            var jam = jumpers;
            var city1 = jumpers.city;
            var state = jumpers.SelectedState;

            var statelist = new List<string>();
            if (!string.IsNullOrEmpty(state))
            {
                statelist.Add(state);
            } ;

            var citylist=new List<string>();
            if (!string.IsNullOrEmpty(city1))
            {
                citylist.Add(city1);
            };




            string[] skills = new string[20];
           
            if (jumpers.title != null)
            {
                skills = jumpers.title.Split(',');
            }
            string APIUrl = "https://qjumpers-jobmatch-api.qa.qjumpers.co/api/JobTalentMatch/job-matched-talent";
            string apiKey = "35ZjlIdRKUK0fv8yG8GvEQ==";
            var jobBoardId = "7338b3ff-6166-4285-968a-8473dab1c1c0";

            var client = new HttpClient();

            var request = new HttpRequestMessage(HttpMethod.Post, "https://qjumpers-jobmatch-api.qa.qjumpers.co/api/JobTalentMatch/job-matched-talent");

            request.Headers.Add("X-API-Key", "35ZjlIdRKUK0fv8yG8GvEQ==");

            request.Headers.Add("content-typ", "application/json");
            var requestModel = new Qjumper();
            requestModel.jobBoardId = "7338b3ff-6166-4285-968a-8473dab1c1c0";
            requestModel.jobBoadName = "IT Job Cafe";

            requestModel.jobs = new List<Job>();
            requestModel.jobs.Add(
            new Job()
            {
                skills = skills.ToList<string>(),
                id = "5423254",
                title = "",
                page = 1,
                pageSize = 5,
                wildCardCount = 1,
                contactTypes = new List<string> { "1" },
                location = new Location()
                {
                    city = citylist,
                    country = "USA",
                    state = statelist
                }

            });


            //location = new Location()
            //{
            //    city = new List<string> { "Tauranga" },
            //    country = "USA",
            //    state = statelist,
            //}
            

            var content1 = JsonConvert.SerializeObject(requestModel);
            var content = new StringContent(content1, null, "application/json");
            request.Content = content;
            var response =  client.SendAsync(request).Result;
            var m =  response.Content.ReadAsStringAsync().Result;

            //string jsonData = JsonConvert.SerializeObject(response.Content.ReadAsStringAsync());
            var jobModels = JsonConvert.DeserializeObject<Root>(m);
            //response.EnsureSuccessStatusCode();

            //Console.WriteLine(await response.Content.ReadAsStringAsync());
            var viewModel = new ClsQJumper();
            if (jobModels != null)
            {
                viewModel.result = jobModels.results[0];
            }
            //  viewModel.result = jobModels.;



            List<string> states = new List<string>
            {
                "Alabama", "Alaska", "Arizona", "Arkansas", "California", "Colorado",
                "Connecticut", "Delaware", "Florida", "Georgia", "Hawaii", "Idaho",
                "Illinois", "Indiana", "Iowa", "Kansas", "Kentucky", "Louisiana",
                "Maine", "Maryland", "Massachusetts", "Michigan", "Minnesota",
                "Mississippi", "Missouri", "Montana", "Nebraska", "Nevada",
                "New Hampshire", "New Jersey", "New Mexico", "New York",
                "North Carolina", "North Dakota", "Ohio", "Oklahoma", "Oregon",
                "Pennsylvania", "Rhode Island", "South Carolina", "South Dakota",
                "Tennessee", "Texas", "Utah", "Vermont", "Virginia", "Washington",
                "West Virginia", "Wisconsin", "Wyoming"
            };

            ViewBag.StateList = new SelectList(states);

            return View(viewModel);

        }

        private List<string> GetStateList()
        {
            List<string> usStates = new List<string>
                {
                "Alabama", "Alaska", "Arizona", "Arkansas", "California", "Colorado",
                "Connecticut", "Delaware", "Florida", "Georgia", "Hawaii", "Idaho",
                "Illinois", "Indiana", "Iowa", "Kansas", "Kentucky", "Louisiana",
                "Maine", "Maryland", "Massachusetts", "Michigan", "Minnesota",
                "Mississippi", "Missouri", "Montana", "Nebraska", "Nevada",
                "New Hampshire", "New Jersey", "New Mexico", "New York",
                "North Carolina", "North Dakota", "Ohio", "Oklahoma", "Oregon",
                "Pennsylvania", "Rhode Island", "South Carolina", "South Dakota",
                "Tennessee", "Texas", "Utah", "Vermont", "Virginia", "Washington",
                "West Virginia", "Wisconsin", "Wyoming"
                        };
            return usStates;
        }

        public ActionResult GetLocations(string location = "")
        {
            try
            {
                var client = new HttpClient();
                List<SelectListItem> stateList = new List<SelectListItem>();
                var models = client.GetAsync("http://209.59.188.63:85/api/FeedSearch/GetLocations?="+ location);
                var m = models.Result.Content.ReadAsStringAsync().Result;


                return new ContentResult
                {
                    Content = models.Result.Content.ReadAsStringAsync().Result,
                    ContentType = "application/json",

                };


            }
            catch (Exception ex)
            {
                //  ErrorLog.LogError(ex.Message);
            }
            return Json("");
        }

    }
}