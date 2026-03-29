using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class LogCompany
    {        
        public string JobBoard { get; set; }
        public string Company { get; set; }
        public string Source { get; set; }
        public string Count { get; set; }     
    }

    public class CompanyLog
    {
        public string JobBoard { get; set; }
        public List<LogCompany> Companylist { get; set; }

    }


}