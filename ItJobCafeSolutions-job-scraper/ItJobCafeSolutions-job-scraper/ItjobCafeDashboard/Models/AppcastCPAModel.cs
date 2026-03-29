using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeDashboard.Models
{
    public class AppcastCPAModel
    {
        public List<SelectListItem> filters { get; set; }

        public string  SearchKey { get; set; }
    }
}