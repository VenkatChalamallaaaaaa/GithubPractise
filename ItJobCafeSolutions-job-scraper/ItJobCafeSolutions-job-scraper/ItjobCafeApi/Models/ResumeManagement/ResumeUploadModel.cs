using System;
namespace ItjobCafeApi.Models.ResumeManagement
{
    public class ResumeUploadModel
    {
        public int sno { get; set; }
        public string EmailID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string JobTitle { get; set; }
        public string Stateid { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public string Skills { get; set; }
        public DateTime DateTime { get; set; }
        public string UpdatedBy { get; set; }
        public string JobCategory { get; set; }

    }    
}