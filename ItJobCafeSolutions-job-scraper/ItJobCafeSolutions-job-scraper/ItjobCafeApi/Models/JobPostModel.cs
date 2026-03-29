using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class JobPostModel
    {
       
        public string Title { get; set; }      
        public string JobLocation { get; set; }

        public string Skills { get; set; }
        public string JobPostRefId { get; set; }

        public string JobEmail { get; set; }
        public string JobType { get; set; }       
        public string JobCategory { get; set; }        
        public string Description { get; set; }       
        public string CompanyName { get; set; }   
        public string CompanyLogo { get; set; }
        public string CompanyUrl { get; set; }      
     
        public string OtherInstructions { get; set; }
        public DateTime Posteddate { get; set; }
        public DateTime Closeddate { get; set; }
        public string UserID { get; set; }
        public string JobStatus { get; set; }
        public DateTime LastUpdatedDate { get; set; }

        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string JobUrl { get; set; }
        public string HowToAply { get; set; }


        public int Duration { get; set; }

        public string WorkAuthorization { get; set; }

        public string PaymentType { get; set; }
        public Double Compensation { get; set; }
        public string DurationType { get; set; }
        public int Status { get; set; }

        public string posted_url { get; set; }
        
        public string Redirect { get; set; }



    }
}