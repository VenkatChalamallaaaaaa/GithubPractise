using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobs4AllApp.Models
{
    public class JoblogModel
    {

        public string Source { get; set; }
        public int PredayClicks { get; set; }
        public int NoOfClicks { get; set; }
        public int ExpClicks { get; set; }

    }

    public class LogModel
    {
        public string Id { get; set; }
        public string Source { get; set; }
        public string IpAddress { get; set; }
        public string Notes { get; set; }
        public string userid { get; set; }
        public string trackid { get; set; }

        public string userAgent { get; set; }

        public string Ref { get; set; }
    }

    
}