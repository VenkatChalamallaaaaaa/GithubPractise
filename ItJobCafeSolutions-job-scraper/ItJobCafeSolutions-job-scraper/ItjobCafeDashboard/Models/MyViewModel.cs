using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Models
{
    public class MyViewModel
    {


        [DisplayName("Month")]
        public int SelectedValue { get; set; }
        public IEnumerable<SelectListItem> Options { get; set; }

        [DisplayName("Source")]
        public string SelectedSource { get; set; }
        public IEnumerable<SelectListItem> Sources { get; set; }

        
        public List<DailyReportModel> OptionsList { get; set; }

    }
}