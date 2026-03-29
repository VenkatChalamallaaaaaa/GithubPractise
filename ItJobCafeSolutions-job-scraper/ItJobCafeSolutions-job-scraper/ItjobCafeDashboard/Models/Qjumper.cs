using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard.Models
{
    public class Qjumper
    {
        public List<Job> jobs { get; set; }
        public string jobBoardId { get; set; }
        public string jobBoadName { get; set; }
        public int defaultPageSize { get; set; }
        public int defaultWildCardTalentCount { get; set; }
    }

    public class Job
    {
        public int page { get; set; }
        public int pageSize { get; set; }
        public string id { get; set; }
        public string title { get; set; }
        public Location location { get; set; }
        public List<string> skills { get; set; }
        public string fullAdvert { get; set; }
        public bool workFromHome { get; set; }
        public int wildCardCount { get; set; }
        public List<string> contactTypes { get; set; }
    }

   
    public class Location
    {
        public string country { get; set; }
        public List<string> state { get; set; }
        public List<string> city { get; set; }
    }

    
}