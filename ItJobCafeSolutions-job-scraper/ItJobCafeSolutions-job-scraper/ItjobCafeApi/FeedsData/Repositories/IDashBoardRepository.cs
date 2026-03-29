using ItjobCafeApi.FeedsData.Entities;
using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IDashBoardRepository
    {
        Task<IEnumerable<DailyReportModel>> DailyReport(string month,string source);
     
        Task<IEnumerable<JobsModel>> GetLiveJobs();
        Task<IEnumerable<JobsModel>> GetCurrentDayJobs();
        Task<IEnumerable<JobsModel>> GetPreviousDayJobs();

        Task<IEnumerable<JobLog>> GetCurrentClicks();
        Task<IEnumerable<JobLog>> GetCurrentExpiryClicks();
        Task<IEnumerable<JobLog>> GetPreviousDayClicks();
        Task<IEnumerable<JobMaster>> GetCurrentJobs(int source,string sort="", string key="");
        Task<IEnumerable<JobMaster>> GetCurrentAppcastJobs(int source, string sort = "", string key = "", string state = "");
        Task<JobMaster> GetJobDetails(int source, string jobid);
        Task<IEnumerable<LogDetail>> GetLogDetails(string day);
        Task<IEnumerable<string>> GetBlockIps();
        Task<IEnumerable<RevenueSource>> GetSourceMargins(string day);
        Task<IEnumerable<TrafficModel>> GetTrafficCharges(string day);
        Task<bool> InsertRevenueSources(List<TempSourceCharges> Sources);


        bool InsertDiceJobPost(DiceTrackerModel model);
        bool UpdateDiceTracker(DiceTrackerModel model);

        List<DiceTrackerModel> GetDiceTracks();
        Task<IEnumerable<string>> GetDirectJobs();
        Task<IEnumerable<RangeModel>> GetPriceRanges(int source);
        Task<IEnumerable<CpcReport>> GetCpcReport(string fromdate, string todate);

        Task<IEnumerable<LoggerDetails>> GetLoggerDetails(int globalid);
        Task<IEnumerable<SourceDetails>> GetSourceDetails(string day);
        Task<int> GetMaxGlobalId(string day);
        Task<IEnumerable<LogDetail>> GetLogAnalsys(string day);

        Task<IEnumerable<EmailTrackModel>> GetEmailTrack(string day = "");
        Task<IEnumerable<LogCompany>> GetCompanyLoggerDetails(int globalid);


    }
}
