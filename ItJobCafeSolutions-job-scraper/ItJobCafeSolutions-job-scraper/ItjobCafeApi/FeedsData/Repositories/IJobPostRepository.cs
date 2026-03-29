using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IJobPostRepository
    {
        Task<int> CreateJobPostDetail(JobPostModel jobPostModel);
        Task<IEnumerable<JobPostModel>> GetJobPostDetails(string userid);
        Task<int> UpdateJobPostDetail(JobPostModel jobPostModel);
        Task<JobPostModel> GetJobDetail(string jobRefId);
        Task<int> UpdateDirectJob(JobMaster jobPostModel);
    }
}
