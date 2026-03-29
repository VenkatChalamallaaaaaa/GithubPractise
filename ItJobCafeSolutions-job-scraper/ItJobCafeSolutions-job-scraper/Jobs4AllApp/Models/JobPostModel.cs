using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Remoting.Activation;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Models
{
    public class JobPostModel:BaseModel
    {
        [DisplayName("Job Title")]
        [Required(ErrorMessage = "Job Title Name is required")]
        [StringLength(100, ErrorMessage = "First Name cannot be longer than 100 characters.")]
        public string JobTitle { get; set; }
        [DisplayName("Street Address")]
      
        [StringLength(100, ErrorMessage = "Job Location Name cannot be longer than 100 characters.")]
        public string JobLocation { get; set; }

        [DisplayName("City")]
        [Required(ErrorMessage = "Job City is required")]
        [StringLength(100, ErrorMessage = "City cannot be longer than 100 characters.")]
        public string City { get; set; }


        [DisplayName("State")]
        [Required(ErrorMessage = "Job State is required")]
      
        public string State { get; set; }


        [Required(ErrorMessage = "Zip is required")]
        [StringLength(25, ErrorMessage = "Zip cannot be longer than 25 characters.")]
        [RegularExpression(@"^\d{5}(-\d{4})?$", ErrorMessage = "Invalid Zip")]

        public string Zip { get; set; }
        [DisplayName("Job Email or Job Url")]
        [Required(ErrorMessage = "Job Email or Job Url is required")]
        public string EmailOrUrl { get; set; }

        
        [Required(ErrorMessage = "Description is required")]
        [DisplayName("Description")]
        [AllowHtml]
        public string Description { get; set; }

        [DisplayName("Company Name")]
        [Required(ErrorMessage = "Company Name is required")]
        public string CompanyName { get; set; }
        [DisplayName("Company Logo")]
        public string CompanyLogo { get; set; }
        [DisplayName("Company Url")]
        //[RegularExpression(@"((http|ftp|https)://[\w-]+(\.[\w-]+)+([\w.,@?^=%&:/~+#-]*[\w@?^=%&/~+#-])?)", ErrorMessage = "Not a valid website URL")]
        public string CompanyUrl { get; set; }

        [DisplayName("How to Apply")]
        public string HowToAply { get; set; }

        [DisplayName("Other Instructions")]
        [AllowHtml]
        public string OtherInstructions { get; set; }
        public string url { get; set; }

        public DateTime Posteddate { get; set; }
        public DateTime ClosedDate { get; set; }


        public string UserID { get; set; }
        public int JobStatus { get; set; }
        public DateTime LastUpdatedDate { get; set; }
        public string JobPostRefId { get; set; }

        public string Title { get; set; }


        public string  strStatus { get; set; }

        public string Skills { get; set; }

        public string options { get; set; }

        public string JobUrl { get; set; }

        [DisplayName("Job Type")]
        public string JobType { get; set; }
        [DisplayName("Category")]
        public string JobCategory { get; set; }


        [DisplayName("Compensation ($) ")]
        [RegularExpression("([1-9][0-9]*)", ErrorMessage = "Enter only numeric number")]
        public Double? Compensation { get; set; }

      
        [DisplayName("Job Duration")]
        [RegularExpression("([1-9][0-9]*)", ErrorMessage = "Enter only numeric number")]
        public int? Duration { get; set; }
        [DisplayName("Work Authorization")]
        public string WorkAuthorization { get; set; }

        [DisplayName("Status")]
        public string SelStatus { get; set; }


        public int Status { get; set; }

        public List<SelectListItem> JobCategories { get; set; }

      
        public List<SelectListItem> StateList { get; set; }
        
        public List<SelectListItem> StatusList { get; set; }
        public string  DurationType { get; set; }
        public List<SelectListItem> DurationList { get; set; }
        public List<SelectListItem> WorkAuthorizationList { get; set; }

        public string PaymentType { get; set; }
        public List<SelectListItem> PaymentTypeList { get; set; }
        public string posted_url { get; set; }

        public string strClosedDate { get; set; }

        public string Redirect { get; set; }
    }
}