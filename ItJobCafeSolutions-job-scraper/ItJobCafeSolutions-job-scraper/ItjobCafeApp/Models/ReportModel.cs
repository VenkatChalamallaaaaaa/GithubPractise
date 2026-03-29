using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace ItjobCafeApp.Models
{
    public class ReportModel
    {
        public List<report> reportlist = new List<report>();
    }

    public class report
    { 
        public string UploadDate { get; set; }
        public string Uploader { get; set; }

        public int count { get; set; }

    
    }
}