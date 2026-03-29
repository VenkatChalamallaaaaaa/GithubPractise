using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Newtonsoft.Json;


namespace Jobs4AllApp.Models
{
    public class UnsubscribeModel
    {
        [DisplayName("Email ID") ]
        public string Emailid { get; set; }
        
        public string SelectedResponsCode { get; set; }
        [DisplayName("Reason")]
        public List<SelectListItem> ResponsCode { get; set; }
        public string Type { get; set; }

       
    }

    public class UnSubReasonsModel
    {
        public string Reasonid { get; set; }
        public string ReasonName { get; set; }
    }
}