using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.IdentityManagement;
using ItjobCafeApi.FeedsData.Repositories.PaymentRepository;
using ItjobCafeApi.Providers;
using ItjobCafeApi.Providers.PaymentProvider;
using System.Configuration;
using System.Net.Http.Headers;
using ItjobCafeApi.Models.PaymentManagement;

namespace ItjobCafeApi.Controllers
{
    [RoutePrefix("api/Payment")]   
    public class PaymentController : ApiController
    {
        private readonly IPaymentProvider _provider;
        public PaymentController(IPaymentProvider provider)
        {
            _provider = provider;
        }

   
        [HttpPost]
        [Route("PaymentForm")]
        public  HttpResponseMessage InsertAuthorizePaymentData(PaymentModel  paymentModel)
        {
            try
            {
                 HttpResponseMessage resultset = new HttpResponseMessage();
                var result = _provider.InsertAuthorizePaymentData(paymentModel);
                if (!string.IsNullOrEmpty(result))
                {
                    resultset.Headers.Add("Transactionid", result);                   
                    resultset.StatusCode = HttpStatusCode.OK; 
                    return resultset; 
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);

            }

        }

        [HttpPost]
        [Route("AuthResData")]
        public HttpResponseMessage InsertAuthorizePaymntResData(AuthResponseData authResponseData)
        {
            try
            {
                HttpResponseMessage resultset = new HttpResponseMessage();
                var result = _provider.InsertAuthorizePaymntResData(authResponseData);
                if (!string.IsNullOrEmpty(result))
                {
                    resultset.Headers.Add("Status", result);
                    resultset.StatusCode = HttpStatusCode.OK;
                    return resultset;
                    //return Request.CreateResponse<int>(HttpStatusCode.OK, result);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Error In Insertion");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);

            }

        }

        

        [HttpGet]
        [Route("GetPackages")]
        public HttpResponseMessage GetPackages(string Type)        
         {

            try
            {
                var packages = _provider.GetJobPostingPackages(Type);
                if (packages != null)
                {
                    if (packages.Count == 0)
                    {
                        return Request.CreateResponse<List<PaymentModel>>(HttpStatusCode.OK, new List<PaymentModel>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<PaymentModel>>(HttpStatusCode.OK, packages);
                    }
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetConfirmation")]
        public HttpResponseMessage GetConfirmation(string TransactionId)
        {

            try
            {
                var confirmation = _provider.GetConfirmation(TransactionId);
                if (confirmation != null)
                {
                   
                        return Request.CreateResponse<ConfirmationModel>(HttpStatusCode.OK, confirmation);                    
                                    
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }


        [HttpGet]
        [Route("GetEmployer")]
        public HttpResponseMessage GetEmployer(string Userid)
        {

            try
            {
                var empdetails = _provider.GetEmployer(Userid);
                if (empdetails != null)
                {
                    if (empdetails.Count == 0)
                    {
                        return Request.CreateResponse<List<EmployerDetails>>(HttpStatusCode.OK, new List<EmployerDetails>());
                    }
                    else
                    {
                        return Request.CreateResponse<List<EmployerDetails>>(HttpStatusCode.OK, empdetails);
                    }
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }
        
        [Route("PaymentComplete")]
        [HttpGet]
        public HttpResponseMessage PaymentComplete(string J4ATranscationID)
        {
            try
            {
                var result = _provider.GetUserTrascationReceipt(J4ATranscationID);
                if (result != null)
                {
                    return Request.CreateResponse<TrasactionDetails>(HttpStatusCode.OK, result);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.OK, "Exception in Getting Records");
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
            }
        }



    }
}
