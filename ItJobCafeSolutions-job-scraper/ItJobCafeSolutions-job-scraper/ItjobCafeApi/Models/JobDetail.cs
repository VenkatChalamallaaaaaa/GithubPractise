using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class JobDetail
    {
        public string ID { get; set; }
        public string Job_reference { get; set; }
        public string Job_type { get; set; }
        public string Title { get; set; }
        public string url { get; set; }
        public int StatusID { get; set; }

    }
}