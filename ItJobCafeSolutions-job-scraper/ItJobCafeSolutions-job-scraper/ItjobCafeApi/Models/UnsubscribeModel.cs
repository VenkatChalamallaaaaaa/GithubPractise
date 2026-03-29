using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class UnsubscribeModel
    {
        public string Emailid { get; set; }
        public string SelectedResponsCode { get; set; }
        public string Type { get; set; }

    }

    public class UnSubReasonsModel
    {
        public string Reasonid { get; set; }
        public string ReasonName { get; set; }
    }

}