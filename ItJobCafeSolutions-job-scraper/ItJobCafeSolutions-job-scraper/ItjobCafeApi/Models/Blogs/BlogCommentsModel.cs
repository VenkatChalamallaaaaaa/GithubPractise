using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class BlogCommentsModel
    {

       public string Name { get; set; }

       public string Eamil { get; set; }

       public string Comments { get; set; }

    }

    public class BlogsubscriberInsert
    {
        public string Emailid { get; set; }
        public string Source { get; set; }
        public string Ip { get; set; }

    }




}