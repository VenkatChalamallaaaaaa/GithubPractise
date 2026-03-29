using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeApp.Models
{


    public class CitizenUploadDetail
    {
        public int Sno { get; set; }
        public string EmailID { get; set; }
        [Display(Name = "Citizen")]
        [Required]
        public string CitizenID { get; set; }
        public List<SelectListItem> Citizens { get; set; }
       
        public string TextResume { get; set; }
        public DateTime DateTime { get; set; }
        public string UpdatedBy { get; set; }

        public int Flag1 { get; set; }
    }


    public class ResumeUploadDetail
    {
        public int Sno { get; set; }
        public string EmailID { get; set; }
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }
        [Required]
        [Display(Name = "State")]
        public string Stateid { get; set; }
        public List<SelectListItem> StateList { get; set; }

        [Display(Name = "Citizen")]
        [Required]
        public string CitizenID { get; set; }
        public List<SelectListItem> Citizens { get; set; }




        [Display(Name = "City")]
        public string City { get; set; }
        [Required]
        [Display(Name = "Job Title")]
        public string JobTitle { get; set; }

        [Required]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

       
        [Display(Name = "Zip")]
        public string ZIP { get; set; }

      
        [Display(Name = "Skills")]
        public string Skills { get; set; }

        
        [Display(Name = "Job Category")]
        public string JobCategory { get; set; }
        public List<SelectListItem> JobCategories { get; set; }

        [Display(Name = "Is It Valid Resume")]
        public string Reason { get; set; }
        public List<SelectListItem> Reasons { get; set; }


        public string CitizenShip { get; set; }
        public string TextResume { get; set; }
        public DateTime DateTime { get; set; }
        public string UpdatedBy { get; set; }

        public DateTime UploadDate { get; set; }

        public int Flag1 { get; set; }
    }


    public class ResumeTextModel
    {
        public int sno { get; set; }
        public string Emailid { get; set; }
        public string Text_Resume { get; set; }
        public string ALLSKILLS { get; set; }
        public string selectState { get; set; }
        public string jobCategory { get; set; }


    }
}