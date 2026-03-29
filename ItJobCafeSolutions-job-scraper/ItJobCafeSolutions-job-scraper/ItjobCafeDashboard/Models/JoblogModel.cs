using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard.Models
{
    public class JoblogModel
    {

        public string Source { get; set; }
        public int Unique { get; set; }
        public int Expiry { get; set; }
        public int Duplicate { get; set; }
        public int Bot { get; set; }
        public int Others { get; set; }
        public string url { get; set; }

    }
}