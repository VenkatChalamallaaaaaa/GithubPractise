using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Models
{
    public class EmailModel
    {
        public int Id { get; set; }
        public string CandiateRefId { get; set; }
        [DisplayName("Full Name")]
        [Required(ErrorMessage = "First Name is required")]
        public string First_Name { get; set; }
        [DisplayName("Last Name")]
      
        public string Last_Name { get; set; }
        [DisplayName("Email")]
        [Required(ErrorMessage = "Email is required")]
        [StringLength(50, ErrorMessage = "Email cannot be longer than 50 characters.")]
        [RegularExpression(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}", ErrorMessage = "Email is is not valid.")]
        public string Email { get; set; }

        [DisplayName("City")]
        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }

        [DisplayName("State")]
        [Required(ErrorMessage = "City is required")]
        public string State { get; set; }


        [DisplayName("Zip")]
        [Required(ErrorMessage = "Zip is required")]
        public string Zip { get; set; }

        public string From { get; set; }
        [DisplayName("Job Title")]
        [Required(ErrorMessage = "JobTitle is required")]
        public string Subject { get; set; }        
        public string Message { get; set; }
        public string CreatedBy { get; set; }

        [DisplayName("Email Sent By")]
        [Required(ErrorMessage = "User name required")]
        public string User { get; set; }
        public List<SelectListItem> UsersList { get; set; }

    }
}