using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Models
{
    public class Profile1
    {
        public string Id { get; set; }

      
        public string FirstName { get; set; }
       
        public string LastName { get; set; }
      
        public string JobTitle { get; set; }
      
        public string MobilePhone { get; set; }
        
        public string WorkPhone { get; set; }

        public string Location { get; set; }
        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string workExperience { get; set; }
        public string CurrentEmployer { get; set; }

        public string LevelOfEducation { get; set; }

        public string WorkAuthorization { get; set; }

        public string ResumeName { get; set; }

        [DisplayName("State")]
        public string SelectedStateID { get; set; }

        public List<SelectListItem> StateListItems { get; set; }

        public List<SelectListItem> JobCategories { get; set; }


        public List<SelectListItem> StateList { get; set; }

        public List<SelectListItem> StatusList { get; set; }
        public string DurationType { get; set; }
        public List<SelectListItem> DurationList { get; set; }
        public List<SelectListItem> WorkAuthorizationList { get; set; }

        public string PaymentType { get; set; }
        public List<SelectListItem> PaymentTypeList { get; set; }

        public List<SelectListItem> EducationList { get; set; }
        public string posted_url { get; set; }

        public string strClosedDate { get; set; }
       // public string SelectedStateID { get; set; }

        public int Duration { get; set; }

        public string JobUrl { get; set; }

        [DisplayName("Job Type")]
        public string JobType { get; set; }
        [DisplayName("Category")]
        public string JobCategory { get; set; }

        public string FileType { get; set; }
       
        public int Status { get; set; }
        [DisplayName("Upload Resume")]
        public byte[] Resume { get; set; }

        [Required(ErrorMessage = "Browse selected file")]
        public HttpPostedFileBase files { get; set; }

     

    }
}