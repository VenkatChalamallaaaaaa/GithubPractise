using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.IdentityManagement;
using ItjobCafeApi.FeedsData.Infrastracture;
using ItjobCafeApi.FeedsData.Repositories.PaymentRepository;
using Dapper;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using ItjobCafeApi.Models.PaymentManagement;

namespace ItjobCafeApi.FeedsData.Repositories.PaymentRepository
{
    public class PaymentRepository:IPaymentRepository 
    {
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;

        public PaymentRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)

        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }


        public Task<string> InsertAuthorizePaymentData(PaymentModel  paymentModel)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserID", paymentModel.UserID);
            queryParameters.Add("@PackageID", paymentModel.PID);
            queryParameters.Add("@Price ", paymentModel.Price);
            queryParameters.Add("@DiscountCode  ", paymentModel.DiscountCode);
            queryParameters.Add("@EffectivePrice", paymentModel.EffectivePrice);
            queryParameters.Add("@CardNumber  ", paymentModel.CardNumber);
            queryParameters.Add("@NameonCard", paymentModel.NameonCard);
            queryParameters.Add("@MM", paymentModel.MM);
            queryParameters.Add("@yyyy", paymentModel.yyyy);
            queryParameters.Add("@SecurityID", paymentModel.SecurityID);
            queryParameters.Add("@FirstName", paymentModel.FirstName);
            queryParameters.Add("@LastName", paymentModel.LastName);
            queryParameters.Add("@Email", paymentModel.Email);
            queryParameters.Add("@Phone", paymentModel.Phone);
            queryParameters.Add("@Address", paymentModel.Address);
            queryParameters.Add("@JobreRefId", paymentModel.JobreRefId);
            queryParameters.Add("@TranscationID", paymentModel.TranscationID);
            queryParameters.Add("@InvoiceNo", paymentModel.InvoiceNumber);
            queryParameters.Add("@CompanyName", paymentModel.CompanyName);
            queryParameters.Add("@Status", paymentModel.Status);
            queryParameters.Add("@Reason", paymentModel.Reason);



            //queryParameters.Add("@TranscationID", dbType: DbType.String, direction: ParameterDirection.Output,size: 5215585);            
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_Authorize_PaymentInputData", queryParameters, commandType: CommandType.StoredProcedure);
            if (success == 1)
            {
                return Task.FromResult<string>("success");
            }
            else
            {
                return Task.FromResult<string>("Failed");
            }
            //var TranscationID = queryParameters.Get<string>("@TranscationID");
            
            
        }

        public Task<IEnumerable<PaymentModel>> GetJobPostingPackages(string Type)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Type", Type);          
            var list = SqlMapper.Query<PaymentModel>(_job4AllConnectionFactory.GetConnection, "Packages_List", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<PaymentModel>>(list);
        }

        public Task<IEnumerable<EmployerDetails>> GetEmployer(string Userid)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Userid", Userid);
            var Emplist = SqlMapper.Query<EmployerDetails>(_job4AllConnectionFactory.GetConnection, "Get_CompanyName", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<EmployerDetails>>(Emplist);
        }


        public Task<ConfirmationModel> GetConfirmaton(string TransactionID)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Transaction", TransactionID);
            var Emplist = SqlMapper.QueryFirstOrDefault<ConfirmationModel>(_job4AllConnectionFactory.GetConnection, "GetConfirmation", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult(Emplist);
        }


        public Task<string> InsertAuthorizePaymntResData(AuthResponseData authResponseData)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@J4ATransactionId", authResponseData.J4ATransactionId);
            queryParameters.Add("@JobreRefId", authResponseData.JobreRefId);
            queryParameters.Add("@AccountNumber", authResponseData.AccountNumber);
            queryParameters.Add("@AccountType", authResponseData.AccountType);
            queryParameters.Add("@AuthCode ", authResponseData.AuthCode);
            queryParameters.Add("@AvsResultCode  ", authResponseData.AvsResultCode);
            queryParameters.Add("@CavvResultCode", authResponseData.CavvResultCode);
            queryParameters.Add("@AvvResultCode  ", authResponseData.CvvResultCode);
            queryParameters.Add("@Code", authResponseData.Code);
            queryParameters.Add("@Text", authResponseData.Text);
            queryParameters.Add("@Tmcode", authResponseData.Tmcode);
            queryParameters.Add("@Description", authResponseData.Description);
            queryParameters.Add("@NetworkTransId", authResponseData.NetworkTransId);
            queryParameters.Add("@ResponseCode", authResponseData.ResponseCode);
            queryParameters.Add("@TestRequest", authResponseData.TestRequest);
            queryParameters.Add("@TransId", authResponseData.TransId);                        
            queryParameters.Add("@Status", dbType: DbType.String, direction: ParameterDirection.Output, size: 5215585);            
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_AuthResponseData", queryParameters, commandType: CommandType.StoredProcedure);
            var Status = queryParameters.Get<string>("@Status");
            return Task.FromResult<string>(Status);


        }
        public Task<TrasactionDetails>GetUserTrascationReceipt(string J4ATranscationID)     
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@J4ATranscationID", J4ATranscationID);
            var Emplist = SqlMapper.QueryFirstOrDefault<TrasactionDetails>(_job4AllConnectionFactory.GetConnection, "GetUserTransactionReceipt", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<TrasactionDetails>(Emplist);
        }

    }
}