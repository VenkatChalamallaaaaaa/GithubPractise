using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobs4AllApp.Models.Jobs
{
    public class JobSearchModel
    {
        public string keywords { get;set;}
        public string Location { get; set; }
        public string ClickType { get; set; }
        public string SearchType { get; set; }
        public string Title { get; set; }
        public string Page { get; set; } 
    }
}