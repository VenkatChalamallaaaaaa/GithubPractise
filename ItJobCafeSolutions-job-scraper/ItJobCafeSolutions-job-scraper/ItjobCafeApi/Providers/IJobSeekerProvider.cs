using ItjobCafeApi.Models;
using System.Collections.Generic;

namespace ItjobCafeApi.Providers
{
    public interface IJobSeekerProvider
    {
        int CreateContact(ContactModel contactModel);
        int CreateJobSeeker(JobSeekerModel jobSeekerModel);

        int CreateJobSeekerReg(JobseekerRegistration jobSeekerRegModel);
                
        JobseekerRegistration GetJobseekerDetails(string Userid);

        int UpdateJSDetails(JobseekerRegistration jobSeekerRegModel);

        int Addresume(ResumeDetail addresModel);
        
        int ModifyResumeDetails(ResumeDetail resumeDetail);

        DashboardModel GetDashboard(string userid);

        ResumeDetail GetResumeDetail(string RefId);

        ResumeDetail DelteteResumeDetail(string RefId);
    }
}
