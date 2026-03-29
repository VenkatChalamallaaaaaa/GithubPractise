using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.FeedsData.Repositories.PaymentRepository;
using ItjobCafeApi.Models.IdentityManagement;
using Dapper;
using ItjobCafeApi.Models.PaymentManagement;

namespace ItjobCafeApi.Providers.PaymentProvider
{
    public class PaymentProvider :IPaymentProvider  
    {

        private IPaymentRepository  _repo;
        public PaymentProvider(IPaymentRepository repo)
        {
            _repo = repo;
        }

        public string InsertAuthorizePaymentData(PaymentModel paymentModel)
        {
            return _repo.InsertAuthorizePaymentData(paymentModel).Result;
        }
        public List<PaymentModel> GetJobPostingPackages(string Type)
        {


            return _repo.GetJobPostingPackages(Type).Result.ToList<PaymentModel>();

        }

        public ConfirmationModel GetConfirmation(string TransactionId)
        {


            return _repo.GetConfirmaton(TransactionId).Result;

        }


        public List<EmployerDetails> GetEmployer(string Userid)
        {


            return _repo.GetEmployer(Userid).Result.ToList<EmployerDetails>();

        }

        public string InsertAuthorizePaymntResData(AuthResponseData authResponseData)
        {
            return _repo.InsertAuthorizePaymntResData(authResponseData).Result;
        }



        
         public TrasactionDetails GetUserTrascationReceipt(string TransactionID)
        {         

            return _repo.GetUserTrascationReceipt(TransactionID).Result;

        }


    }
}