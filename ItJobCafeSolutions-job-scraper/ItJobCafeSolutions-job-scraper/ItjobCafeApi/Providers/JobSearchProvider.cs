using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Providers
{
    public class JobSearchProvider:IJobSearchProvider
    {
        private IJobSearchRepository _repo;
        public JobSearchProvider(IJobSearchRepository repo)
        {
            _repo = repo;           
        }
        public List<JobMaster> GetCurrentJobs(int source)
        {
            var jobs = _repo.GetCurrentJobs(source).Result.ToList<JobMaster>();
            return jobs;
        }
        public List<JobMaster> GetSearchJobs(string jobCategory, string keywords, string location)
        {
            if (keywords == null)
            {
                keywords = "";
            }
            if (location == null)
            {
                location = "";
            }
            
            if(!string.IsNullOrEmpty(jobCategory))
                if(jobCategory== "ParttimeJobs")
                    return _repo.GetSearchJobsByParttime(keywords, location).Result.ToList<JobMaster>();
                 else
                    return _repo.GetSearchJobsByCategory(jobCategory, location).Result.ToList<JobMaster>();
            else
            return _repo.GetSearchJobs(keywords, location).Result.ToList<JobMaster>();            
        }

        public List<JobTitleModel> GetJobTitles(string keyword)
        {
            return _repo.GetJobTitle(keyword).Result.ToList<JobTitleModel>();
        }
        public List<StateModel> GetStates()
        {
            return _repo.GetStates().Result.ToList<StateModel>();
        }

        public JobDetail GetJobDetail(string jobId)
        {
            var jobDetail = new JobDetail();
            jobDetail = _repo.GetJobDetailsFeeds(jobId).Result;
            if (jobDetail.ID == null)
            {
                jobDetail = _repo.GetJobDetailsJ4a(jobId).Result;
            }
            return jobDetail;
        }

    }
}