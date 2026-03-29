using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Models.ResumeSearch
{
    public class ResumeSearchModel
    {
        public string Userid { get; set; }
        public string Keyword { get; set; }
        public string ExcludeKeyword { get; set; }
        public string State { get; set; }
        public string WillingtoRelocate { get; set; }
        public string WorkAuth { get; set; }
        public string Telecom { get; set; }
        public string EmpType { get; set; }
        public string Days { get; set; }
        public string Education { get; set; }

        public string SelectedStateID { get; set; }
        public List<SelectListItem> StateListItems { get; set; }




    }
}