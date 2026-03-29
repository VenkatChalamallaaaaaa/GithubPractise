using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard.Models
{
        public class cpcgroup
        { 
          public  List<cpcreport> sourcelist { get; set; }
          public double margin { get; set; }
          public double avgcpc { get; set; }
          public int totalclicks { get; set; }

         public string  source1 { get; set; }
    }

        public class cpcreport
        {
            public string jobboard { get; set; }
          
            public string cpc { get; set; }
            public int count { get; set; }
            public double total { get; set; }


    }

    public class ClickLog
    {
        public string source { get; set; }                 
        public int U { get; set; }
        public int B  { get; set; }
        public int D { get; set; }


    }
}