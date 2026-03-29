using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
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
        public string Meta { get; set; }
        public string Status { get; set; }
    }
}