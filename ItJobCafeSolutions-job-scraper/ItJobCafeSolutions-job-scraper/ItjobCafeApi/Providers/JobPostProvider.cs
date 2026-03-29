using ItjobCafeApi.FeedsData.IdentityStore;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Providers
{
    public class JobPostProvider:IJobPostProvider
    {
        private IJobPostRepository _repo;

        public JobPostProvider(IJobPostRepository repo)
        {
            _repo = repo;
        }

        public int CreateJobPost(JobPostModel jobPostModel)
        {
           return _repo.CreateJobPostDetail(jobPostModel).Result;
        }

        public int UpdateJobPost(JobPostModel jobPostModel)
        {
            return _repo.UpdateJobPostDetail(jobPostModel).Result;
        }

        public List<JobPostModel> GetJobPosts(string userid)
        {
            return _repo.GetJobPostDetails(userid).Result.ToList();
        }

        public JobPostModel GetJobDetail(string JobRefId)
        {
            var model= _repo.GetJobDetail(JobRefId).Result;
            if (!string.IsNullOrEmpty(model.UserID))
            {
                var appuser = new UserStore().FindByIdAsync(model.UserID).Result;
                if (appuser.Category == "D")
                {
                    model.Redirect = "Y";
                }
                else
                    model.Redirect = "N";
            }
           
            return model;

        }

        public int DirectjobPost(JobMaster jobmaster)
        {
            return _repo.UpdateDirectJob(jobmaster).Result;
        }
    }
}