using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.IdentityManagement;
using ItjobCafeApi.Models.PaymentManagement;

namespace ItjobCafeApi.FeedsData.Repositories.PaymentRepository
{
  public interface IPaymentRepository
    {
        Task<string> InsertAuthorizePaymentData(PaymentModel paymentModel);

        Task<IEnumerable<PaymentModel>>GetJobPostingPackages(string Type);

        Task<IEnumerable<EmployerDetails>>GetEmployer(string Userid);

        Task<string> InsertAuthorizePaymntResData(AuthResponseData authResponseData);
        Task<TrasactionDetails> GetUserTrascationReceipt(string TransactionID);

        Task<ConfirmationModel> GetConfirmaton(string TransactionID);

    }
}
