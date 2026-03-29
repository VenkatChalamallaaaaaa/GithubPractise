using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard.Models
{
    public class DailyReportModel
    {
        public DateTime TransDate { get; set; }
        public string Source { get; set; }
        public string Feed { get; set; }
        public int Clicks { get; set; }
        public int Exp { get; set; }
        public int Duplicate { get; set; }
        public int Bot { get; set; }



    }
}