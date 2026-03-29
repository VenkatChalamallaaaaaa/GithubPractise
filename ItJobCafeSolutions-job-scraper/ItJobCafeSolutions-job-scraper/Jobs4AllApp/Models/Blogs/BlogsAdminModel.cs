using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
//using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;


namespace Jobs4AllApp.Models.Blogs
{
    public class BlogsAdminModel
    {

        [DisplayName("Title")]
        [Required(ErrorMessage = "Title is required ")]
        public string Title { get; set; }

        [DisplayName("Keywords")]
        [Required(ErrorMessage = "Keywords are required")]
        public string keywords { get; set; }
        public int Sno { get; set;}


        [AllowHtml]
        [Required(ErrorMessage = "Details are required")]
        //[StringLength(10000, ErrorMessage = "Details cannot be longer than 5000 characters.")]
        public string Details { get; set; }

        [DisplayName("Author")]
        [Required(ErrorMessage = "Author name  is required")]
        public string Author { get; set; }

        [AllowHtml]
        [DisplayName("Description")]       
        [Required(ErrorMessage = "Description is required")]
        //[StringLength(5000, ErrorMessage = "Description cannot be longer than 5000 characters.")]
        public string Description { get; set; }


       // [DataType(DataType.Upload)]
        [Display(Name = "Upload File")]
        //[Required(ErrorMessage = "Please choose file to upload.")]
        public string file { get; set; }
        

        [DisplayName("Meta")]
        [Required(ErrorMessage = "Meta is required")]
        public string MetaDescription { get; set; }
        public string Status { get; set; }
    }


   



}