using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models;

namespace ItjobCafeApi.FeedsData.Repositories
{
 public interface IUnsubScribeRepository
    {
        Task<int> UnsubscibeEmailInsert(UnsubscribeModel unSubscribeModel);
        Task<IEnumerable<UnSubReasonsModel>>GetReasons();
    }
}
