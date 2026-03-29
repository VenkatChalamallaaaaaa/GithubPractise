using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Jobs4AllApp.Models.Blogs
{
    public class BlogCommentsModel
    {
        [DisplayName("Name")]
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [DisplayName("Email Id")]
        [Required(ErrorMessage = "Emailid is required")]
        [EmailAddress(ErrorMessage = "The email address is not valid")]
        public string Eamil { get; set; }

        [DisplayName("Comments")]
        [Required(ErrorMessage = "Comments is required")]
        public string Comments { get; set; }
    }

    public class BlogsubscriberInsert
    {
        [DisplayName("Email Id")]
        [Required(ErrorMessage = "Emailid is required")]
        [EmailAddress(ErrorMessage = "The email address is not valid")]
        public string Emailid { get; set; }
        public string Source { get; set; }
        public string Ip { get; set; }


    }

}