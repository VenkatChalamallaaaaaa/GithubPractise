using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Providers
{
    public class LoggerProvider:ILoggerProvider
    {
        private IJobSearchRepository _repo;
        public LoggerProvider(IJobSearchRepository repo)
        {
            _repo = repo;
        }

        public int CreateJobLog(LogModel log)
        {
            var result = _repo.CreateLog(log).Result;
            return result;
        }

        public int CreateEmailTrack(EmailTrackModel log)
        {
            var result = _repo.CreateEmailTrack(log).Result;
            return result;
        }


        //public int CreateVistors(Requ)
        //{
        //    var result = _repo.CreateLog(log).Result;
        //    return result;
        //}
    }
}