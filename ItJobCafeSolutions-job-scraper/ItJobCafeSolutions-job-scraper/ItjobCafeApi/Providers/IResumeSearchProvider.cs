using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models;

namespace ItjobCafeApi.Providers
{
    public interface IResumeSearchProvider
    {
        List<ResumeSearchModel> Resumes(string keyword,string State);
        List<StateModel> GetStates();

    }
}
