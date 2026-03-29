using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IJobSeekerRepository
    {
        Task<int> CreateContact(ContactModel contactModel);
        Task<int> CreateJobSeeker(JobSeekerModel jobSeekerModel);
        Task<int> IsJobSeekerExists(string emailid);

        Task<int> CreateJobSeekerReg(JobseekerRegistration jobSeekerRegModel);        
        Task<JobseekerRegistration> GetJobseekerDetails(string userid);

        Task<int> UpdateJSDetails(JobseekerRegistration jobSeekerRegModel);

        Task<int> Addresume(ResumeDetail addresModel);

        Task<int> ModifyResumeDetails(ResumeDetail resumeDetail);

        DashboardModel GetDashboard(string userId);

        ResumeDetail GetResumeDetail(string RefId);

        ResumeDetail DelteteResumeDetail(string RefId);

    }
}