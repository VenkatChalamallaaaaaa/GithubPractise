
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;



namespace ItjobCafeApi.Models.IdentityManagement
{
    public class PaymentModel
    {
        public string UserID { get; set; }
        public string code { get; set; }
        public string CompanyName { get; set; }
        public string PID { get; set; }
        public string Price { get; set; }       
        public string DiscountCode { get; set; }        
        public string EffectivePrice { get; set;}
        public string CardNumber { get; set; }
        public string NameonCard { get; set; }
        public string MM { get; set; }
        public string yyyy { get; set; }
        public string SecurityID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set;}
        public string Address { get; set;}        
        public string TranscationID { get; set;}                   
        public string PackageTitle { get; set; }       
        public string BriefNotes { get; set; }
        public string Description { get; set; }
        public string JobDuration { get; set; }
        public string Zip { get; set; }
        public string JobreRefId { get; set; }

        public string Company { get; set; }
        public string InvoiceNumber { get; set; }
        public string Reason { get; set; }
        public int Status { get; set; }
        public List<PackagesModel> Packages { get; set; }
        public List<EmployerDetails> Employer { get; set; }

    }

    public class PackagesModel
    {
        public string PID { get; set; }       
        public string PackageTitle { get; set; }
        public string Price { get; set; }                
        public string BriefNotes { get; set; }
        public string Description { get; set; }
        public string JobDuration { get; set; }


    }


    public class EmployerDetails
    {
        public string code { get; set; }
        [DisplayName("Company Name") ]
        public string CompanyName { get; set; }
       


    }
    public class AuthResponseData
    {
        public string J4ATransactionId { get; set; }
        public string JobreRefId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public string AuthCode { get; set; }
        public string AvsResultCode { get; set; }
        public string CavvResultCode { get; set; }
        public string CvvResultCode { get; set; }
        public string Code { get; set; }
        public string Text { get; set; }
        public string Tmcode { get; set; }
        public string Description { get; set; }
        public string NetworkTransId { get; set; }
        public string ResponseCode { get; set; }
        public string TestRequest { get; set; }
        public string TransId { get; set; }
        
    }

    public class TrasactionDetails
    {
        public string PackageName { get; set; }
        public string J4ATransactionID { get; set; }
        public string JobreRefId { get; set; }
        public string CompanyName { get; set; }
        public string FullName { get; set; }
        public string PackageTitle { get; set; }
        public string EffectivePrice { get; set; }
        public string JobPost { get; set; }
        public string JobExpiry { get; set; }

    }


}


         