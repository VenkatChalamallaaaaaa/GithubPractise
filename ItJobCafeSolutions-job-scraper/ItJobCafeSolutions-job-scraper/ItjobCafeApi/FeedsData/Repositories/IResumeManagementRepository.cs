
using ItjobCafeApi.Models.ResumeManagement;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IResumeManagementRepository
    {
        Task<IEnumerable<ResumeUploadModel>> GetPendingResumes(string username);
        Task<ResumeTextModel> GetResumeDetail(int sno);
        Task<int> UpdateResume(ResumeUploadModel resumeUploadModel);
        Task<int> GetUploadCount(string username);
    }
}
