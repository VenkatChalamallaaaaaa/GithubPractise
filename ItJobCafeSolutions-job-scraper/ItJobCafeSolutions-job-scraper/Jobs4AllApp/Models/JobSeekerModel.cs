using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Models
{
    public class JobSeekerModel
    {
        public int Id { get; set; }
        public string CandiateRefId { get; set; }
        [DisplayName("First Name")]
        [Required(ErrorMessage = "First Name is required")]
        public string First_Name { get; set; }
        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Last Name is required")]
        public string Last_Name { get; set; }
        [DisplayName("Email")]
        [Required(ErrorMessage = "Email is required")]
        [StringLength(50, ErrorMessage = "Email cannot be longer than 50 characters.")]
        [RegularExpression(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}",
          ErrorMessage = "Email is is not valid.")]
        public string Email { get; set; }



        [DisplayName("City")]
        [Required(ErrorMessage = "City is required")]


        public string City { get; set; }
        [DisplayName("Zip")]

        public string Zip { get; set; }
        public string FileType { get; set; }
        [DisplayName("Job Title")]
        [Required(ErrorMessage = "Job Title is required")]
        public string JobTitle { get; set; }
        public int Status { get; set; }
        [DisplayName("Upload Resume")]
        public byte[] Resume { get; set; }

        [Required(ErrorMessage = "Browse selected file")]
        public HttpPostedFileBase files { get; set; }
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Work phone format is not valid.")]
        [Required(ErrorMessage = "Phone Number is required")]
        public string Phone { get; set; }
        public string ResumeName { get; set; }

        [DisplayName("State")]
        public string SelectedStateID { get; set; }

        public List<SelectListItem> StateListItems { get; set; }


    }
    
    public class EditResume
    {
        public string Userid { get; set; }
        public string JobTitle { get; set; }
        public string Skills { get; set; }        
        public string ResumeName { get; set; }
        [AllowHtml]
        public string TextResume { get; set; }
        public byte[] Resume { get; set; }
        public string FileType { get; set; }
        public HttpPostedFileBase files { get; set; }
        public string RefId { get; set; }
    }



    public class JobseekerRegistration
    {
        public string Userid { get; set; }
        [Required(ErrorMessage = "JobTitle is required")]
        public string JobTitle { get; set; }
        [DisplayName("Mobile No")]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Work phone format is not valid.")]
        [Required(ErrorMessage = "Mobile No is required")]
        public string MobileNo { get; set; }
        [DisplayName("Current City")]
        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }
        public string State { get; set; }
        [DisplayName("State")]
        [Required(ErrorMessage = "State is required")]
        public string SelectedStateID { get; set; }
        public List<SelectListItem> StateList { get; set; }
        [Required(ErrorMessage = "Zip is required")]
        public string Zip { get; set; }
        [Required(ErrorMessage = "Availble For is required")]
        [DisplayName("Availble For")]
        public string Type { get; set; }
        [Required(ErrorMessage = "Education is required")]
        [DisplayName("Education")]
        public string Education { get; set; }
        [DisplayName("Experience")]
        [Required(ErrorMessage = "Experience is required")]
        public string Experience { get; set; }
        [DisplayName("Work Authorization")]
        [Required(ErrorMessage = "WorkAuthorization  is required")]
        public string WorkAuthorization { get; set; }
        [DisplayName("Skills")]
        [Required(ErrorMessage = "Skills  is required")]
        public string PrimarySkills { get; set; }
        [DisplayName("Upload Resume")]
        //[Required(ErrorMessage = "Upload Resume  is required")]
        public byte[] Resume { get; set; }
        public string DocType { get; set; }
        [DisplayName("Resume Status") ]
        public string Status { get; set; }
        public string ResumeName { get; set; }
        public string FileType { get; set; }
        
        public List<SelectListItem> JobCategories { get; set; }
        [Required(ErrorMessage = "Duration  is required")]
        public string DurationType { get; set; }
        public List<SelectListItem> DurationList { get; set; }
        public List<SelectListItem> StatusList { get; set; }
        public string PaymentType { get; set; }
        public List<SelectListItem> PaymentTypeList { get; set; }
        public List<SelectListItem> EducationList { get; set; }
        public List<SelectListItem> WorkAuthorizationList{get; set;}
        //[Required(ErrorMessage = "Browse a file or Copy Paste the text")]        
        public HttpPostedFileBase files { get; set; }
        [AllowHtml]
        public string TextResume { get; set; }
        public string RefId { get; set; }

    }

        public class JobSeekerModelNew
        {
            public int Id { get; set; }
            public string CandiateRefId { get; set; }
            public string First_Name { get; set; }
            public string Last_Name { get; set; }
            public string Email { get; set; }
            public string StateID { get; set; }
            public string City { get; set; }
            public string Zip { get; set; }
            public string FileType { get; set; }
            public string JobTitle { get; set; }
            public string Phone { get; set; }
            public string ResumeName { get; set; }
            public int Status { get; set; }
            public byte[] Resume { get; set; }
        }
    }
