using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IResumeSearchRepository
    {
        Task<IEnumerable<ResumeSearchModel>>Resumes(string keyword, string State);
        Task<IEnumerable<StateModel>> GetStates();

    }
}
