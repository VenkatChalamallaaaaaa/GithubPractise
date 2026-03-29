using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApp.Models
{
    public class EmailModel
    {

        public string EmailId { get; set; }
        public string ToAddress { get; set; }
        public DateTime DateTime { get; set; }
        public string Subject { get; set; }
        public string  Body { get; set; }
        public string AssignedTo { get; set; }
        public string Status { get; set; }


    }
}