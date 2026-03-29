using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
//using System.Web.Mvc;
//using Microsoft.AspNet.Identity;
//using Microsoft.Owin.Security;


namespace ItjobCafeApi.Models.Blogs
{
    public class BlogsAdminModel
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string keywords { get; set; }
        public string Details { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public string imagepath { get; set; }
        public string file { get; set; }
        public string MetaDescription { get; set; }
        public string Status { get; set; }
        public int Sno { get; set; }




    }
}