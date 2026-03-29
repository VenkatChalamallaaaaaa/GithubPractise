using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class JobBoardModel
    {
        public string Type { get; set; } 
        public int order {get;set;}
        public List<LiveJobModel> JobInformation { get; set; }
    }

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
    public class JobStats
    {
        public string Source { get; set; }
        public int PreActive { get; set; }
        public int CurrentAtive { get; set; }
        public int PreExp { get; set; }
        public int CurrentExp { get; set; }
        public int SourceId { get; set; }
    }

}