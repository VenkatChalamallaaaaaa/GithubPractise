using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeApi.Models
{
    public class JobSeekerModel
    {
        public int Id { get; set; }
        public string CandiateRefId { get; set; }
        public string First_Name { get; set; }
        public string Last_Name { get; set; }
        public string Email { get; set; }
        public string StateID { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string ResumeName { get; set; }
        public string FileType { get; set; }
        public string JobTitle { get; set; }
        public int Status { get; set; }
        public byte[] Resume { get; set; }
        
    }
    
    public class JobseekerRegistration
    {
        public int sno { get; set; }
        public string Userid { get; set; }
        public string JobTitle { get; set; }
        public string MobileNo { get; set; }
        public string City { get; set; }
        public string SelectedStateID { get; set; }
        public string Zip { get; set; }
        public string Type { get; set; }
        public string Education { get; set; }
        public string Experience { get; set; }
        public string WorkAuthorization { get; set; }
        public string PrimarySkills { get; set; }
        public byte[] Resume { get; set; }
        public string DocType { get; set; }
        public string ResumeName { get; set; }
        public string Status { get; set; }
        public string TextResume { get; set; }
        public string RefId { get; set; }


    }
    
    public class ResumeDetail
    {     
        public int Sno { get; set; }
        public string UserId { get; set; }
        public string JobTitle { get; set; }
        public string Skills { get; set; }
        public string Jobtitle { get; set; }
        public byte[] Resume { get; set; }
        public string ResumeName { get; set; }
        public string LastUpdated { get; set; }
        public int  Status { get; set; }
        public string  DocType { get; set; }
        public string RefId { get; set; }
        public string TextResume { get; set; }

    }


}