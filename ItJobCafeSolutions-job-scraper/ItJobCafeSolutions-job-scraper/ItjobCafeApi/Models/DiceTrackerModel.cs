using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class DiceTrackerModel
    {
        public int SNo { get; set; }
         public string JobId { get; set; }

        public string JobTitle { get; set; }
        public string State { get; set; }
        public string Company { get; set; }
        public string City { get; set; }

        public string Status { get; set; }
        public int NoOfClicks { get; set; }     
        public string url { get; set; }

        public string UploadBy { get; set; }
        public DateTime LastUpdate { get; set; }
        public List<DiceTrackerModel> Models { get; set; }
    }
}