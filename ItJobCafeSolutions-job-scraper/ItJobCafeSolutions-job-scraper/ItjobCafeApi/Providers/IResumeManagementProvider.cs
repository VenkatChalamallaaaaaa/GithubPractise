using ItjobCafeApi.Models.ResumeManagement;
using System.Collections.Generic;

namespace ItjobCafeApi.Providers
{
    public interface IResumeManagementProvider
    {
        List<ResumeUploadModel> PendingResumes(string username);
        ResumeTextModel GetResumeInfo(int sno);
        bool UpdateResume(ResumeUploadModel model);
        int GetUploadCount(string user);
    }
}
