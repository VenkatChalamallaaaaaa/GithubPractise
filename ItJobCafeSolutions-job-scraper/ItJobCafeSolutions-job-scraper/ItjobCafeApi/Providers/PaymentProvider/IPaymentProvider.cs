using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.IdentityManagement;
using ItjobCafeApi.Models.PaymentManagement;

namespace ItjobCafeApi.Providers

{
    public interface IPaymentProvider
    {
        string InsertAuthorizePaymentData(PaymentModel paymentModel);

        List<PaymentModel> GetJobPostingPackages(string Type);

        List<EmployerDetails> GetEmployer(string Userid);

        string  InsertAuthorizePaymntResData(AuthResponseData authResponseData);
        TrasactionDetails GetUserTrascationReceipt(string TransactionID);


        ConfirmationModel GetConfirmation(string TransactionId);



    }
}
