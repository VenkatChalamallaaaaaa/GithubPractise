using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard.Models
{
    public class ClsQJumper
    {
        public string title { get; set; }

        public string city { get; set; }


        public string jobBoardId { get; set; }

        public string SelectedState { get; set; }

        public Result result { get; set; }

    }

    public class QjumberRequest
    {

        public string   jobBoardId { get; set; }

        public string jobBoadName { get; set; }



    }



    public class Award
    {
        public string issue { get; set; }
        public string date { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int priority { get; set; }
    }

    public class Certification
    {
        public object end_date { get; set; }
        public object reference { get; set; }
        public string authority { get; set; }
        public object start_date { get; set; }
        public string date { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public object priority { get; set; }
    }

    public class ContactData
    {
        public List<ContactEmail> contact_emails { get; set; }
    }

    public class ContactEmail
    {
        public string email { get; set; }
    }

    public class Education
    {
        public string diploma { get; set; }
        public string educational_establishment { get; set; }
        public string specialization { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public int priority { get; set; }
    }

    public class Experience
    {
        public string job_title { get; set; }
        public object duration { get; set; }
        public string company_name { get; set; }
        public OfficeAddress office_address { get; set; }
        public string company_industry { get; set; }
        public bool current { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public int priority { get; set; }
    }

    public class MatchedTalent
    {
        public ProfileData profile_data { get; set; }
        public ResumeData resume_data { get; set; }
        public ContactData contact_data { get; set; }
    }

    public class OfficeAddress
    {
        public string city { get; set; }
        public object state { get; set; }
        public string country { get; set; }
    }

    public class ProfileAddress
    {
        public string country { get; set; }
        public object street_address { get; set; }
        public string street { get; set; }
        public string formatted_address { get; set; }
        public object city { get; set; }
        public string state { get; set; }
        public string country_code { get; set; }
        public object postal_code { get; set; }
        public object region { get; set; }
    }

    public class ProfileData
    {
        public string profile_id { get; set; }
        public string profile_first_name { get; set; }
        public string profile_last_name { get; set; }
        public string profile_full_name { get; set; }
        public List<ProfileEmail> profile_emails { get; set; }
        public List<ProfilePhone> profile_phones { get; set; }
        public List<ProfileSocialLink> profile_social_links { get; set; }
        public ProfileAddress profile_address { get; set; }
        public List<string> profile_expertises { get; set; }
        public List<string> profile_languages { get; set; }
        public string profile_summary { get; set; }
        public string raw_location { get; set; }
        public string profile_headline { get; set; }
    }

    public class ProfileEmail
    {
        public string email { get; set; }
    }

    public class ProfilePhone
    {
        public string phone { get; set; }
    }

    public class ProfileSocialLink
    {
        public string url { get; set; }
        public string name { get; set; }
    }

    public class Result
    {
        public string jobId { get; set; }
        public string jobTitle { get; set; }
        public List<MatchedTalent> matchedTalents { get; set; }
        public int totalMatchedTalents { get; set; }
        public int totalPages { get; set; }
        public List<string> normalizedSkills { get; set; }
        public object normalizedTitle { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }


    }

    public class ResumeData
    {
        public List<Education> educations { get; set; }
        public List<Experience> experiences { get; set; }
        public List<Certification> certifications { get; set; }
        public List<object> publications { get; set; }
        public List<object> memberships { get; set; }
        public List<Award> awards { get; set; }
        public List<object> patents { get; set; }
    }

    public class Root
    {
        public string jobBoardId { get; set; }
        public string jobBoardName { get; set; }
        public List<Result> results { get; set; }
    }
}