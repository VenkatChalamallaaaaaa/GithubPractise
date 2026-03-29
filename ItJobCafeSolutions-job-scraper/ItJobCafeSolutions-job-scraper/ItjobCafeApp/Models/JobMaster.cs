using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApp.Models
{
    public class JobMaster
    {
        public string ID { get; set; }

        public string Title { get; set; }
        public string Company { get; set; }
        public string BriefInfo { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Url { get; set; }
        public string SourceID { get; set; }
        public string PostedDate { get; set; }
        public string PublishedDate { get; set; }
        public string CPA { get; set; }
        public string Description { get; set; }
        public string link { get; set; }
        public string PostedOn { get; set; }
        public int TitleMatch { get; set; }

        public string PostLink { get; set; }

        public string CPC { get; set; }


    }
}