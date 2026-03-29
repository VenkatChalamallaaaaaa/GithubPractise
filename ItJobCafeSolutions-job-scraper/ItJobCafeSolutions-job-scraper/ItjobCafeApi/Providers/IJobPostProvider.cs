using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItjobCafeApi.Providers
{
    public interface IJobPostProvider
    {
        int CreateJobPost(JobPostModel contactModel);
        List<JobPostModel> GetJobPosts(string userid);
        JobPostModel GetJobDetail(string JobRefId);

        int UpdateJobPost(JobPostModel jobPostModel);

        int DirectjobPost(JobMaster contactModel);
    }
}
