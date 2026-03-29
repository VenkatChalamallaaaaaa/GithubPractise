using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models.ResumeManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Providers
{
    public class ResumeManagementProvider : IResumeManagementProvider
    {
        private IResumeManagementRepository _repo;
        public ResumeManagementProvider(IResumeManagementRepository repo)
        {
            _repo = repo;
        }

        public List<ResumeUploadModel> PendingResumes(string username)
        {
            return _repo.GetPendingResumes(username).Result.ToList();
        }

        public ResumeTextModel GetResumeInfo(int sno)
        {
            return _repo.GetResumeDetail(sno).Result;
        }

        public bool UpdateResume(ResumeUploadModel model)
        {
            return _repo.UpdateResume(model).Result == 1;
        }

        public int GetUploadCount(string  user)
        {
            return _repo.GetUploadCount(user).Result;
        }
    }
}