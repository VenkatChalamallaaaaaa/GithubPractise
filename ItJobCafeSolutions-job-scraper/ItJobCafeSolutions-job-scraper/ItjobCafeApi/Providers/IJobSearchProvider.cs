using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItjobCafeApi.Providers
{
    public interface IJobSearchProvider
    {
        List<JobMaster> GetCurrentJobs(int source);
        List<JobMaster> GetSearchJobs(string jobCategory, string keywords, string location);
        List<JobTitleModel> GetJobTitles(string keyword);
        List<StateModel> GetStates();
        JobDetail GetJobDetail(string jobId);
    }
}
