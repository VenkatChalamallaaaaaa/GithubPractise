using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace Jobs4AllApp.Models.PaymentManagement
{

    public class DirectPaymentModel
    {
        [DisplayName("Invoice Number")]
        [Required(ErrorMessage = "Invoice Number is required")]
        public string InvoiceNumber { get; set; }
      
        [DisplayName("Company Name")]
        [Required(ErrorMessage = "Company Name is required")]
        public string CompanyName { get; set; }
        public string PID { get; set; }


        [Required, RegularExpression(@"^\d+.\d{0,2}$", ErrorMessage = "Price must be a number with two decimal place")]
        public string Price { get; set; }
     
       
        [DisplayName("Card Number")]
        [StringLength(16, ErrorMessage = "cannot be more than 16 digits.")]
        [Required(ErrorMessage = "Card Number is required")]
        public string CardNumber { get; set; }
        [DisplayName("Name on Card")]
        [Required(ErrorMessage = "Name on Card is required")]
        public string NameonCard { get; set; }
        [Display(Name = "Month")]
        [Required(ErrorMessage = "Month is required")]
        public string SelectedMonth { get; set; }
        public List<SelectListItem> MM { get; set; }
        [Display(Name = "Year")]
        [Required(ErrorMessage = "Year is required")]
        public string SelectedYear { get; set; }
        public List<SelectListItem> YYYY { get; set; }
        [DataType(DataType.Password)]
        [DisplayName("CVC Code")]
        [Required(ErrorMessage = "CVC Code is required")]
        public string SecurityID { get; set; }
        [DisplayName("First Name")]
        //[Required(ErrorMessage = "FirstName is required")]
        public string FirstName { get; set; }
        [DisplayName("Last Name")]
        // [Required(ErrorMessage = "LastName is required")]
        public string LastName { get; set; }
        [DisplayName("Email")]
        // [Required(ErrorMessage = "Email id is required")]
        public string Email { get; set; }
        [DisplayName("Phone")]
        // [Required(ErrorMessage = "Phone no is required")]
        public string Phone { get; set; }
        [DisplayName("Address")]
        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }
        public string TranscationID { get; set; }
        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }
     

        [DisplayName("Job Duration")]
        public string BriefNotes { get; set; }
        [DisplayName("State")]
        [Required(ErrorMessage = "State is required ")]
        public string SelectedStateID { get; set; }
        public List<SelectListItem> StateListItems { get; set; }
        [Required(ErrorMessage = "Zip is required ")]
        [StringLength(25, ErrorMessage = "Zip cannot be longer than 25 characters.")]
        [RegularExpression(@"^\d{5}(-\d{4})?$", ErrorMessage = "Invalid Zip")]
        public string Zip { get; set; }
        public string Message { get; set; }
        public string JobreRefId { get; set; }

        public string Reason { get; set; }
        public int Status { get; set; }

        public List<PackagesModel> Packages { get; set; }
        public List<AuthResponseData> AuResponseData { get; set; }



    }



    public class PaymentConfirmationModel
    {
        public string TransactionId { get; set; }
        public string Reason { get; set; }
        public string Price { get; set; }
        public int Status { get; set; }


    }

    public class PaymentModel
    {
        public string UserID { get; set; }
        public string code { get; set; }
        [DisplayName("Company Name")]
        [Required(ErrorMessage = "Company Name is required")]
        public string CompanyName { get; set; }
        public string PID { get; set; }
        [DisplayName("Amount")]
        [Required(ErrorMessage = "Amount is required")]
        public string Price { get; set; }
        [DisplayName("Discount Code")]
        public string DiscountCode { get; set; }
        [DisplayName("Effective Price")]
        public string EffectivePrice { get; set; }
        [DisplayName("Card Number")]
        [StringLength(16, ErrorMessage = "cannot be more than 16 digits.")]
        [Required(ErrorMessage = "Card Number is required")]
        public string CardNumber { get; set; }
        [DisplayName("Name on Card")]
        [Required(ErrorMessage = "Name on Card is required")]
        public string NameonCard { get; set; }        
        [Display(Name = "Month")]
        [Required(ErrorMessage = "Month is required")]
        public string SelectedMonth { get; set; }        
        public List<SelectListItem> MM { get; set; }       
        [Display(Name = "Year")]
        [Required(ErrorMessage = "Year is required")]
        public string SelectedYear { get; set; }       
        public List<SelectListItem> YYYY { get; set; }    
        [DataType(DataType.Password) ]
        [DisplayName("CVC Code")]
        [Required(ErrorMessage = "CVC Code is required")]
        public string SecurityID { get; set; }
        [DisplayName("First Name")]
        //[Required(ErrorMessage = "FirstName is required")]
        public string FirstName { get; set; }
        [DisplayName("Last Name")]
       // [Required(ErrorMessage = "LastName is required")]
        public string LastName { get; set; }
        [DisplayName("Email")]
       // [Required(ErrorMessage = "Email id is required")]
        public string Email { get; set; }
        [DisplayName("Phone")]
       // [Required(ErrorMessage = "Phone no is required")]
        public string Phone { get; set; }
        [DisplayName("Address")]
        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }        
        public string TranscationID { get; set; }
        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }
        [DisplayName("Package Name")]
        public string PackageTitle { get; set;}
        
        [DisplayName("Job Duration")]
        public string BriefNotes { get; set; }
        [DisplayName("State")]
        [Required(ErrorMessage = "State is required ")]
        public string SelectedStateID { get; set; }
        public List<SelectListItem> StateListItems { get; set; }
        [Required(ErrorMessage = "Zip is required ")]
        [StringLength(25, ErrorMessage = "Zip cannot be longer than 25 characters.")]
        [RegularExpression(@"^\d{5}(-\d{4})?$", ErrorMessage = "Invalid Zip")]
        public string Zip { get; set; }
               
        public string Reason { get; set; }
        public int Status { get; set; }
        public string Message { get; set; }
        public string JobreRefId { get; set; }       
        public List<PackagesModel> Packages { get; set; }
        public List<AuthResponseData> AuResponseData { get; set; }

        

    }

    public class PackagesModel
    {
        public string PID { get; set; }
        public string PackageTitle { get; set; }
        public string Price { get; set; }       
        public string BriefNotes { get; set; }
        public string Description { get; set; }
        public string JobDuration { get; set; }
        public List<EmployerDetails> Employer { get; set; }
        public List<AuthResponseData> AuthRespData { get; set; }
        public List<TrasactionDetails> TransDetails { get; set; }


    }

    public class EmployerDetails
    {
        public string code { get; set; }        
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
        [DisplayName("Transaction Id")]
        public string J4ATransactionID { get; set; }
        [DisplayName("Job Url")]
        public string JobreRefId { get; set; }
        public string CompanyName { get; set; }
        [DisplayName("Full Name")]
        public string FullName { get; set; }
        [DisplayName("Package Name")]
        public string PackageTitle { get; set; }
        [DisplayName("Amount Paid")]
        public string EffectivePrice { get; set; }
        [DisplayName("Job Posted On")]
        public string JobPost { get; set; }
        [DisplayName("Job Expiry On")]
        public string JobExpiry { get; set; }

        public string JobPostedUrl { get; set; }



    }




}