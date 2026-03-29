using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;


namespace ItjobCafeApi.Providers
{
    public class ResumeSearchProvider:IResumeSearchProvider
    {
        private IResumeSearchRepository  _repo;

        public ResumeSearchProvider(IResumeSearchRepository repo)
        {
            repo = _repo;
        
        }

        public List<ResumeSearchModel> Resumes(string keyword, string State)
        {
            if (keyword == null)
            {
                keyword = "";
            }
            if (State == null)
            {
                State = "";
            }

            return _repo.Resumes(keyword, State).Result.ToList<ResumeSearchModel>();
        }

        public List<StateModel> GetStates()
        {
            return _repo.GetStates().Result.ToList<StateModel>();
        }

    }
}