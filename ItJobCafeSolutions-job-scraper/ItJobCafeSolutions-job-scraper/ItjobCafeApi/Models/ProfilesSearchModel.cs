using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeApi.Models
{
    public class ProfilesSearchModel
    {
        public string Keyword { get; set; }
        public string Location { get; set; }

        public string FullName { get; set; }
        public string EmailId { get; set; }
        
        public string Jobtitle { get; set; }
        public string ResumeName { get; set; }
        public string Skills { get; set; }

        public string City { get; set; }

        public string Stateid { get; set; }

//        public string Resume { get; set; }

        public byte[]  Resume { get; set; }

        public string docType { get; set; }

        public string ResumeIdentity { get; set; }

        public string CreatedDate { get; set; }
        [AllowHtml]
        public string TextResume { get; set; }
    }
}