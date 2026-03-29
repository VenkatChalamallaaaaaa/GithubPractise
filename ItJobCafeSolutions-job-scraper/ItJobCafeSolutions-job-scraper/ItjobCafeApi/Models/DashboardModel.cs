using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class DashboardModel
    {
        public JobseekerRegistration Profile { get; set; }
        public List<ResumeDetail>  ResumeDetails { get; set; }

    }
}