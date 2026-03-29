using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.Blogs;
using ItjobCafeApi.Providers;


namespace ItjobCafeApi.Providers
{
    public class JobSeekerProvider : IJobSeekerProvider
    {
        private IJobSeekerRepository _repo;
        public JobSeekerProvider(IJobSeekerRepository repo)
        {
            _repo = repo;
        }
        public int CreateContact(ContactModel contactModel)
        {
            return _repo.CreateContact(contactModel).Result;
        }
        public int CreateJobSeeker(JobSeekerModel jobSeekerModel)
        {
            return _repo.CreateJobSeeker(jobSeekerModel).Result;
        }

        public int CreateJobSeekerReg(JobseekerRegistration jobSeekerRegModel)
        {
            return _repo.CreateJobSeekerReg(jobSeekerRegModel).Result;
        }

        public int Addresume(ResumeDetail addresModel)
        {
            return _repo.Addresume(addresModel).Result;
        }

        public JobseekerRegistration GetJobseekerDetails(string userid)
        {
            var jsDetail = new JobseekerRegistration();
            jsDetail = _repo.GetJobseekerDetails(userid).Result;
            return jsDetail;          

        }
        public int UpdateJSDetails(JobseekerRegistration jobSeekerRegModel)
        {
            return _repo.UpdateJSDetails(jobSeekerRegModel).Result;
        }

        public int ModifyResumeDetails(ResumeDetail resumeDetail)
        {
            if (resumeDetail.Resume.Length == 0)
            {
                var oldResume = _repo.GetResumeDetail(resumeDetail.RefId);
                resumeDetail.Resume = oldResume.Resume;
                resumeDetail.ResumeName = oldResume.ResumeName;
            }
           
            
            return _repo.ModifyResumeDetails(resumeDetail).Result;
        }
        
        public DashboardModel GetDashboard(string userid)
        {
            return _repo.GetDashboard(userid);

        }

        public ResumeDetail GetResumeDetail(string RefId)
        {
            return _repo.GetResumeDetail(RefId);

        }

        public ResumeDetail DelteteResumeDetail(string RefId)
        {
            return _repo.DelteteResumeDetail(RefId);

        }
    }
}
