using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Newtonsoft.Json;
using Jobs4AllApp.Models;
using Jobs4AllApp.Models.PaymentManagement;
using AuthorizeNet.Api.Controllers.Bases;
using AuthorizeNet.Api.Contracts.V1;
using Jobs4AllApp.Utilities;

namespace Jobs4AllApp.Controllers
{

    public class PaymentController : BaseController     
    {
        private BaseModel basemodel;
        public  PaymentController() : base()
        {
            basemodel = getPermissions();
        }
        //Sandbox api logins
        //string LoginId = "8Y5vxZ36"; //ConfigurationManager.AppSettings["8Y5vxZ36"];
        //string TransactionKey = "845fzv7A5wV2LTb3"; //ConfigurationManager.AppSettings["845fzv7A5wV2LTb3"];

        //Live authorize api logins

        string LoginId = "8hZc493Z94"; //ConfigurationManager.AppSettings["8Y5vxZ36"];
        string TransactionKey = "6xcu564VQK966QJ5"; //ConfigurationManager.AppSettings["845fzv7A5wV2LTb3"];


        public static string Item { get; private set; }

        // GET: Payment
        public ActionResult Index()
        {
            
            return View();
        }
        
        [HttpGet]
        public ActionResult PaymentForm(string jobPostRefid)
        {

            PaymentModel pm = new PaymentModel();
            List<PackagesModel> packlist = new List<PackagesModel>();
            List<EmployerDetails> emplist = new List<EmployerDetails>();
            ApiClient client = new ApiClient();
            var apiUrl = GlobalValues.ApiPackagesList + "?Type=" + "Job";
            var models = client.GetAsync(apiUrl);
            if (models.Data != null)
            {
                var packModel = JsonConvert.DeserializeObject<List<PackagesModel>>(models.Data);

                foreach (var item in packModel)
                {                    

                    pm.Price = item.Price;
                    pm.EffectivePrice = item.Price;
                    pm.PackageTitle = item.PackageTitle;
                    pm.BriefNotes = item.BriefNotes;
                    pm.PID = item.PID;
                }
                //ApiClient empclient = new ApiClient();
                //var empapiUrl = GlobalValues.ApiEmpList + "?Userid=" + basemodel.BaseUserId;
                //var empmodels = empclient.GetAsync(empapiUrl);
                //if (empmodels.Data != null)
                //{
                //    var empModel = JsonConvert.DeserializeObject<List<EmployerDetails>>(empmodels.Data);
                //    foreach (var item in empModel)
                //    {                        
                //        pm.code = item.code;
                //        pm.CompanyName = item.CompanyName;
                //    }
                //}
            }
            pm.JobreRefId = jobPostRefid;
            pm.StateListItems = MasterDetails.GetStates();
            pm.MM = GetMonth();
            pm.YYYY = GetYears();
            return View(pm);            
        }

        private List<SelectListItem> GetMonth()
        {
            var list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Text = "Month", Value = "" });
            for (var i = 1; i <= 12; i++)
            {               
                list.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                
            }
            return list;    
        }

        private List<SelectListItem> GetYears()
        {
            var list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Text = "Year", Value = "" });

            for (var i = 2020; i <= 2030; i++)
            {
                list.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() }); 
            }
            return list;
        }


        [HttpGet]
        public ActionResult PaymentConfirmation(string transId)
        {

            var TransModel = new TrasactionDetails();
            try
            {
                if (!string.IsNullOrEmpty(transId))
                {
                    ApiClient client = new ApiClient();
                    var apiUrl = GlobalValues.ApiPaymentComp + "?J4ATranscationID=" + transId;
                    var models = client.GetAsync(apiUrl);
                    if (models.Data != null)
                    {
                        var transModels = JsonConvert.DeserializeObject<TrasactionDetails>(models.Data);
                        transModels.J4ATransactionID = transModels.J4ATransactionID;                       
                        transModels.EffectivePrice = transModels.EffectivePrice;
                    
                        return View(transModels);
                    }

                }

            }
            catch (Exception ex)
            {
                // ItjobCafeApp.Models.ErrorLog.LogError(ex.Message);

            }

            return View(new TrasactionDetails());
        }




        [HttpPost]
        public ActionResult PaymentForm(PaymentModel paymentModel)
       {
         try
            {
                if (ModelState.IsValid)
            {
                  
                    var transid = Guid.NewGuid().ToString();

                    //var J4ATranscationID =  result.Data.ToString();
                    var Jobrefid = paymentModel.JobreRefId;
                    var Finalprice = paymentModel.Price;
                    var cardNumber = paymentModel.CardNumber;
                    var expirationDate = paymentModel.SelectedYear + "-" + paymentModel.SelectedMonth;
                    var cardCode = paymentModel.SecurityID;
                    var amount = paymentModel.Price;
                    var merchantDescriptor = paymentModel.PackageTitle;
                    var firstName = paymentModel.FirstName;
                    var lastName = paymentModel.LastName;
                    var address = paymentModel.Address;
                    var city = paymentModel.City;
                    var state = paymentModel.SelectedStateID;
                    var zip = paymentModel.Zip;




                    //Reading response data from Authorize.net  

                    var Status = Run(LoginId, TransactionKey, transid, Jobrefid, Finalprice, cardNumber, expirationDate, cardCode, merchantDescriptor, firstName, lastName, address, city, state, zip);

                    //var urlBuilder = new System.UriBuilder(Request.Url.AbsoluteUri)
                    //{
                    //    Path = Url.Content("~/JobSearch/JobDetail"),

                    //    Query = "JobRefId="+paymentModel.JobreRefId  
                    //};

                    //Uri uri = urlBuilder.Uri;
                    //string url = urlBuilder.ToString();   

                    if (Status == "Success")
                    {
                        ApiClient PaymentInputdata = new ApiClient();
                        var apiUrl = GlobalValues.ApiPayment;
                        var PaymentInputModel = new PaymentModel();
                        PaymentInputModel.UserID = basemodel.BaseUserId;
                        PaymentInputModel.PID = paymentModel.PID;
                        PaymentInputModel.Price = paymentModel.Price;
                        PaymentInputModel.DiscountCode = paymentModel.DiscountCode;
                        PaymentInputModel.EffectivePrice = paymentModel.EffectivePrice;
                        PaymentInputModel.CardNumber = paymentModel.CardNumber;
                        PaymentInputModel.NameonCard = paymentModel.NameonCard;
                        PaymentInputModel.SelectedMonth = paymentModel.SelectedMonth.ToString();
                        PaymentInputModel.SelectedYear = paymentModel.SelectedYear.ToString();
                        PaymentInputModel.SecurityID = paymentModel.SecurityID;
                        PaymentInputModel.FirstName = paymentModel.FirstName;
                        PaymentInputModel.LastName = paymentModel.LastName;
                        PaymentInputModel.Email = paymentModel.Email;
                        PaymentInputModel.Phone = paymentModel.Phone;
                        PaymentInputModel.Address = paymentModel.Address + "," + paymentModel.City + "," + paymentModel.SelectedStateID + "," + paymentModel.Zip;
                        PaymentInputModel.JobreRefId = paymentModel.JobreRefId;
                        PaymentInputModel.TranscationID = transid;                        
                        var result = PaymentInputdata.SavePayment<PaymentModel>(apiUrl, PaymentInputModel);

                        //transid = "d132d002-4382-4ba1-9270-edbdd5ce0f66";

                        //EmailService.sendEmailToEmployer("Jobs4all- Payment Confirmaton", basemodel.Username, EmailTemplates.UserPaymentTransacationDetails(basemodel.FirstName, basemodel.LastName, Finalprice, url, transid), true);
                        //return RedirectToAction("EmployerDashboard", "JobPost", new { @J4ATranscationID = J4ATranscationID });
                        // return RedirectToAction("PaymentConifirmation", "Payment" ,new TrasactionDetails());
                        return RedirectToAction("PaymentConfirmation", "Payment", new { transId = transid,});



                    }
                    else
                    {                       
                        AddAlert(Utilities.AlertStyles.Warning, "Payment Unsuccessful -- Transaction Was Declined.");
                        ModelState.Clear();
                        paymentModel.StateListItems = MasterDetails.GetStates();
                        paymentModel.MM = GetMonth();
                        paymentModel.YYYY = GetYears();
                        return View(paymentModel );
                    }
                    

                }
                else
            {
                paymentModel.StateListItems = MasterDetails.GetStates();
                    paymentModel.MM = GetMonth();
                paymentModel.YYYY = GetYears();
                return View (paymentModel);                  
            }

            }

            catch (Exception ex)
            {
                Models.ErrorLog.LogError(ex.Message);
            }           
            return View();
        }

       // Authorize.net Response Data
        public string  Run(String ApiLoginID, String ApiTransactionKey,string J4ATranscationID, string JobreRefId, string Finalprice, string cardNumber, string expirationDate, string cardCode, string merchantDescriptor, string firstName, string lastName, string address, string city, string state, string zip)
        {
            

            ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment = AuthorizeNet.Environment.PRODUCTION;
            ApiOperationBase<ANetApiRequest, ANetApiResponse>.MerchantAuthentication = new merchantAuthenticationType()
            {
                name = ApiLoginID,
                ItemElementName = ItemChoiceType.transactionKey,
                Item = ApiTransactionKey,
            };
            var creditCard = new creditCardType
            {
                cardNumber = cardNumber,
                expirationDate = expirationDate,
                cardCode = cardCode,

                //cardNumber = pm.CardNumber,
                //expirationDate = "2020-12",
                //cardCode = pm.SecurityID,


            };
            var paymentType = new paymentType { Item = creditCard };
            var transactionRequest = new transactionRequestType
            {
                transactionType = transactionTypeEnum.authCaptureTransaction.ToString(),
                amount = System.Convert.ToDecimal(Finalprice),
                payment = paymentType,
                currencyCode = "USD",
                merchantDescriptor = merchantDescriptor



            };
            var billingAddress = new customerAddressType
            {
                firstName = firstName,
                lastName = lastName,
                address = address,
                city = city,
                state = state,
                zip = zip
            };
            var request = new createTransactionRequest { transactionRequest = transactionRequest };
            var controller = new AuthorizeNet.Api.Controllers.createTransactionController(request);
            controller.Execute();

            var response = controller.GetApiResponse();
            if (response.messages.resultCode == messageTypeEnum.Ok)
            {
                
                if (response.transactionResponse != null)
                {
                    if (response.transactionResponse.errors != null)
                    {
                        if (response.transactionResponse.errors.Length > 0)
                        {
                            //Need to log the errors in DB
                            return "Payment Failed";
                        }
                    }
                   
                    PaymentModel pmr = new PaymentModel();

                    List<AuthResponseData> authresdata = new List<AuthResponseData>();
                    ApiClient AuthresPaymentInputdata = new ApiClient();
                    var apiUrl = GlobalValues.ApiAuthresDatInsert;
                    var authResponseData = new AuthResponseData();
                    authResponseData.J4ATransactionId = J4ATranscationID;
                    authResponseData.JobreRefId = JobreRefId;
                    authResponseData.AccountNumber = response.transactionResponse.accountNumber;
                    authResponseData.AccountType = response.transactionResponse.accountType;
                    authResponseData.AuthCode = response.transactionResponse.authCode;
                    authResponseData.AvsResultCode = response.transactionResponse.avsResultCode;
                    authResponseData.CavvResultCode = response.transactionResponse.cavvResultCode;
                    authResponseData.CvvResultCode = response.transactionResponse.cvvResultCode;
                    authResponseData.Code = response.messages.message[0].code;
                    authResponseData.Text = response.messages.message[0].text.ToString();
                    authResponseData.Tmcode = response.transactionResponse.messages[0].code;
                    authResponseData.Description = response.transactionResponse.messages[0].description;
                    authResponseData.NetworkTransId = response.transactionResponse.networkTransId;
                    authResponseData.ResponseCode = response.transactionResponse.responseCode;
                    authResponseData.TestRequest = response.transactionResponse.testRequest;
                    authResponseData.TransId = response.transactionResponse.transId;
                    var result = AuthresPaymentInputdata.SavePayment<AuthResponseData>(apiUrl, authResponseData);
                    string Status = result.Data.ToString();
                    return Status;
                }

              
            }
            
            return "Payment Failed";
        }

        [HttpGet]
        public ActionResult PaymentComplete(string transId)
        {

            var TransModel = new TrasactionDetails();            
            try
            {
                if (!string.IsNullOrEmpty(transId))
                {
                    ApiClient client = new ApiClient();
                    var apiUrl = GlobalValues.ApiPaymentComp + "?J4ATranscationID=" + transId;
                    var models = client.GetAsync(apiUrl);
                    if (models.Data != null)
                     {                        
                        var transModels = JsonConvert.DeserializeObject<TrasactionDetails>(models.Data);
                        transModels.J4ATransactionID = transModels.J4ATransactionID;
                        transModels.JobPostedUrl = transModels.JobPostedUrl;
                        transModels.CompanyName = transModels.CompanyName;
                        transModels.FullName = transModels.FullName;
                        transModels.PackageTitle = transModels.PackageTitle;
                        transModels.EffectivePrice = transModels.EffectivePrice;
                        transModels.JobPost = transModels.JobPost;
                        transModels.JobExpiry = transModels.JobExpiry;               
                        var urlBuilder = new System.UriBuilder(Request.Url.AbsoluteUri)
                        {
                            Path = Url.Content("~/JobSearch/JobDetail"),
                           
                            Query = "JobRefId=" + transModels.JobreRefId
                        };
                        Uri uri = urlBuilder.Uri;
                        string url = urlBuilder.ToString();                       
                        transModels.JobPostedUrl = url;                        
                        return View(transModels);
                    }
                                                      
                }               

            }
            catch (Exception ex)
            {
               // ItjobCafeApp.Models.ErrorLog.LogError(ex.Message);
                
            }

            return View(new TrasactionDetails());
        }




        public List<SelectListItem> GetStates()
        {
            try
            {
                List<SelectListItem> stateList = new List<SelectListItem>();
                //var models = new ApiClient().GetAsync(GlobalValues.ApiJobSearchGetStates);
                
                   // var StateModel = JsonConvert.DeserializeObject<List<StateModel>>(models.Data);
                    stateList.Add(new SelectListItem() { Value = "", Text = " Select State" });
                    stateList.Add(new SelectListItem() { Value = "GA", Text = "Georgia" });
                    stateList.Add(new SelectListItem() { Value = "NJ", Text = " New Jersey" });
                    

                return stateList;           
            }
            catch (Exception ex)
            {
                //ItjobCafeApp.Models.ErrorLog.LogError(ex.Message);
            }
            return new List<SelectListItem>();
        }        
    }
}