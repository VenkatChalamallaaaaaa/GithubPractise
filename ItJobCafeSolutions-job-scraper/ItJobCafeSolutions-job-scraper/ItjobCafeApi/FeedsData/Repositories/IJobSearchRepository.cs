using ItjobCafeApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IJobSearchRepository
    {
        Task<IEnumerable<JobMaster>> GetCurrentJobs(int source);
       
        Task<IEnumerable<StateModel>> GetStates();
        Task<IEnumerable<JobTitleModel>> GetJobTitle(string keyvalue);
        Task<IEnumerable<JobMaster>> GetSearchJobs(string keywords, string location);
        Task<IEnumerable<JobMaster>> GetSearchJobsByParttime(string keywords, string location);
        Task<IEnumerable<JobMaster>> GetSearchJobsByCategory(string category, string location = "");
        Task<int> CreateLog(LogModel log);
        Task<JobDetail> GetJobDetailsFeeds(string JobId);
        Task<JobDetail> GetJobDetailsJ4a(string JobId);
        Task<int> CreateEmailTrack(EmailTrackModel emailTrack);
    }
}
