using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models;

namespace ItjobCafeApi.Providers
{
    public interface IUnSubScribeProvider
    {
        int UnsubscibeEmailInsert(UnsubscribeModel  unSubModel);
        List<UnSubReasonsModel> GetReasons();
    }



}
