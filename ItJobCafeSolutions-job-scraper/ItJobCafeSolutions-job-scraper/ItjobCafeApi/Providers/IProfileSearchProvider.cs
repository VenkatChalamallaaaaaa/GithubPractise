
using ItjobCafeApi.Models;
using System.Collections.Generic;

namespace ItjobCafeApi.Providers
{
    public interface IProfileSearchProvider
    {

        List<ProfilesSearchModel> GetResumes(string keyword, string Location);

        ProfilesSearchModel GetDetailResume(string ResumeIdentity);


    }
}