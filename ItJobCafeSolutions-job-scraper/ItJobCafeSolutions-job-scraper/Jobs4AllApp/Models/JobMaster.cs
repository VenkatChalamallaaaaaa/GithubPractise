using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Models
{
    public class JobMaster
    {
        public string ID { get; set; }
        
        public string JobTitle { get; set; }
        [DisplayName("Job Title")]
        [Required(ErrorMessage = "Job Title Name is required")]
        
        public string Title { get; set; }
        [DisplayName("Job Title")]
        [Required(ErrorMessage = "Company Name is required")]
        
        public string Company { get; set; }
        public string BriefInfo { get; set; }
        [DisplayName("City")]
        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }
        [DisplayName("State")]
        [Required(ErrorMessage = "State is required")]
        public string State { get; set; }
        public string Zip { get; set; }
        public string Url { get; set; }
        public string SourceID { get; set; }
        public string PostedDate { get; set; }
        public string PublishedDate { get; set; }
        public string CPA { get; set; }
        [AllowHtml]
        public string Description { get; set; }
        public string link { get; set; }
        public string PostedOn { get; set; }
        public int TitleMatch { get; set; }

 
        public string CPC { get; set; }
        public string PostLink { get; set; }

    }
}