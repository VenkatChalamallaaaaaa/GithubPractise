using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Models
{
    public class DiceTrackModel
    {
        public int SNo { get; set; }
        [DisplayName("Job ID")]
        [Required(ErrorMessage = "Job ID required")]
        [StringLength(100, ErrorMessage = "First Name cannot be longer than 100 characters.")]
        public string JobId { get; set; }
        
        public string JobTitle { get; set; }
        public string State { get; set; }
        public string Company { get; set; }
        public string  City { get; set; }
        
        public string Status { get; set; }
        public int NoOfClicks { get; set; }

       public string url { get; set; }
     
        public List<SelectListItem> Users { get; set; }
        [DisplayName("Posted By")]
        [Required(ErrorMessage = "Posted Required")]
       
        public string UploadBy { get; set; }
        public List<DiceTrackModel> Models { get; set; }
        public DateTime LASTUPDATE { get; set; }
    }
}