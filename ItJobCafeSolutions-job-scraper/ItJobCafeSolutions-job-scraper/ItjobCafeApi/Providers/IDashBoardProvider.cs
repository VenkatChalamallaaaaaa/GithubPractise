using ItjobCafeApi.FeedsData.Entities;
using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItjobCafeApi.Providers
{
    public interface IDashBoardProvider
    {
       List<JobStats> GetLiveJobs();
        List<DailyReportModel> GetDailyReports(string Month, string Source);
       List<ItjobCafeApi.Models.JobMaster> GetCurrentJobs(int source,string sort="",string key="");
        List<ItjobCafeApi.Models.JobMaster> GetCurrentAppcastJobs(int source, string sort = "", string key = "",string state="");
        JobMaster GetJobDetail(int id, string jobId);
    //   List<LoggerDetails> GetJobLogDetails(string day);
        List<SourceGroup>  GetJobsClicksInformation(string day);
        List<RevenueSource> RevenueSources(string day);
        bool InsertRevenueSource(List<TempSourceCharges> sources);
        List<TrafficModel> GetTrafficModels(string day);
        Task<List<LoggerDetails>> GetJobLogDetails(string day);

        List<CpcReport> GetCPCReport(string day);
        Task<IEnumerable<CpcReport>> GetClickReport(string fromdate, string todate);

        bool AddDicePost(DiceTrackerModel model);
        bool EditDicePost(DiceTrackerModel model);
        List<DiceTrackerModel> GetDiceJobPosts();
        DiceTrackerModel GetDiceJobPost(int sno);
        List<JobMaster> GetJobsForSoftpro(int source);
        List<RangeModel> GetRangeDetail(int source);
        List<LogDetail> GetLogDetails(string day);
        List<LogDetail> GetLogAnalysis(string day);
        Task<List<LogCompany>> GetCompanyLogDetails(string day);



    }
}
