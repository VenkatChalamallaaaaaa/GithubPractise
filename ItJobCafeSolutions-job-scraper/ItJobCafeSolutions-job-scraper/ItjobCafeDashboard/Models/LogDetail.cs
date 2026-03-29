using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard.Models
{
    public class LogDetail
    {
        public string Ip { get; set; }
        public string Source { get; set; }
        public int JobSource { get; set; }
        //public DateTime ViewedDate { get; set; }
        public string Id { get; set; }
        public string notes { get; set; }
        public int StatusID { get; set; }
        public string Flag { get; set; }

        public string Title { get; set; }
    }

    public class CompanyLogDetail
    {
        public string JobBoard { get; set; }
        public string Source { get; set; }
        public string Company { get; set; }

        public string Title { get; set; }
        public int Count { get; set; }
        //public DateTime ViewedDate { get; set; }
     
    }

}