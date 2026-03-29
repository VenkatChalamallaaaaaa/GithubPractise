using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Models
{
    public class DashboardModel
    {
        public JobseekerRegistration Profile { get; set; }
        public List<ResumeDetail> ResumeDetails { get; set; }
    }

    public class ResumeDetail
    {
        public int Sno { get; set; }
        public string UserId { get; set; }
        public string JobTitle { get; set; }
        public string Skills { get; set; }      
        public byte[] Resume { get; set; }
        public string ResumeName { get; set; }
        public string LastUpdated { get; set; }
        public int Status { get; set; }
        public string DocType { get; set; }
        public string RefId { get; set; }
        [AllowHtml]
        public string TextResume { get; set; }
        public string FileType { get; set; }

        public HttpPostedFileBase files { get; set; }
        public List<SelectListItem> StatusList { get; set; }
    }
}