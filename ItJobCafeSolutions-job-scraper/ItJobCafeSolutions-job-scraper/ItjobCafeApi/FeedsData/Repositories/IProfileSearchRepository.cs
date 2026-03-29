using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public interface IProfileSearchRepository
    {
        Task<IEnumerable<ProfilesSearchModel>> GetResumes(string Keyword,string Location);

        ProfilesSearchModel GetDetailResume(string ResumeIdentity);
    }
}
