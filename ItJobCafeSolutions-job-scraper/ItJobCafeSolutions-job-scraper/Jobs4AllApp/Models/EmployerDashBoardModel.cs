using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobs4AllApp.Models
{
    public class EmployerDashBoardModel
    {
       public string message { get; set; }
        public List<JobPostModel> JobPosts { get; set; }
    }
}