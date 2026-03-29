using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Jobs4AllApp.Models.Blogs
{
    public class BlogModel
    {
        //public string Cnt { get; set; }

        public int Sno { get; set; }
        public string Bid { get; set; }
        public string Title { get; set; }
        public string ModifiedTitle { get; set; }
        public string keywords { get; set; }
        public string Description { get; set; }
        public string trimdesc { get; set; }
        public string Author { get; set; }
        public string Images { get; set; }
        //[DataType(DataType.Upload)]
        //[Display(Name = "Upload File")]
        //[Required(ErrorMessage = "Please choose file to upload.")]
        public string file { get; set; }
        [DisplayName("Upload Image") ]
        public string ImagePath { get; set; }
        public string Reference { get; set; }        
        public string Details { get; set; }
        public string Likes { get; set; }
        public string TotalViews { get; set; }
        public string DistinctViews { get; set; }
        public string CreateDate { get; set; }
        public string Insertedby { get; set; }
        public string InsertedDate { get; set; }
        public string PostedDate { get; set; }
        public string ImageAltTitle { get; set; }
        public  string Status {get;set;}
        [DisplayName("Meta Description") ]
        public string MetaDescription { get; set; }

        public string TotalNoofComments { get; set; }


        //public string Ip { get; set; }
        //public string TypeofView { get; set; }
        //public string Bid { get; set; }
        //public string Status { get; set; }


    }

   


    public class ArtIndividualModel
    {
        public string Ip { get; set; }
        public string TypeofView { get; set; }
        public string Bid { get; set; }
        public string Status { get; set; }
    }

    public class InsertBlogsubscriberEmail
    {
        public string Emailid { get; set; }
        public string Source { get; set; }
        public string Ip { get; set; }

    }

    public class InsertBlogComments
    {

        public string Bid { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }

        public string Comments { get; set; }

        public string IpAddress { get; set; }

    }



}