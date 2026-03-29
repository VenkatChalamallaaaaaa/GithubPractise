using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;
using ItjobCafeApi.Providers;



namespace ItjobCafeApi.Providers
{
    public class ProfileSearchProvider :IProfileSearchProvider
    {
        private IProfileSearchRepository _repo;

        public ProfileSearchProvider(IProfileSearchRepository repo)
        {
            _repo = repo;
        }

        public List<ProfilesSearchModel> GetResumes(string Keyword, string Location)
        {

            return _repo.GetResumes(Keyword, Location).Result.ToList<ProfilesSearchModel>();


        }

        public ProfilesSearchModel GetDetailResume(string ResumeIdentity)
        {
            return _repo.GetDetailResume(ResumeIdentity);

        }



    }
}