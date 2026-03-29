using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;
using ItjobCafeApi.Providers;
 

namespace ItjobCafeApi.Providers
{
    public class UnsubScribeProvider:IUnSubScribeProvider 
    {
        private IUnsubScribeRepository  _repo;
        public UnsubScribeProvider(IUnsubScribeRepository  repo)
        {
            _repo = repo;
        }
        public int UnsubscibeEmailInsert(UnsubscribeModel unsubscribeModel)
        {
            return _repo.UnsubscibeEmailInsert(unsubscribeModel).Result;
        }

        public List<UnSubReasonsModel>GetReasons()
        {
            return _repo.GetReasons().Result.ToList<UnSubReasonsModel>();
        }

    }
}