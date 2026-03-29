using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Jobs4AllApp.Models
{
    public class AccountModels
    {

    }

    public class UserModel
    {
        public string Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        [Required]
        [Display(Name = "Title")]
        public string Title { get; set; }
        [Required]
        [Display(Name = "Mobile Phone")]
        public string MobilePhone { get; set; }
        [Required]
        [Display(Name = "Work Phone")]
        public string WorkPhone { get; set; }
        [Required]
        public string PpocYN { get; set; }
        [Display(Name = "User Name")]
        [Required]
        public string UserName { get; set; }

        public List<System.Web.Mvc.SelectListItem> UserRoles { get; set; }
        [Display(Name = "Role Assignment ")]
        public string SelectedRoleId { get; set; }


        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        [PasswordCheck]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }


        [Required]
        [StringLength(100, ErrorMessage = "The is not valid")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [DataType(DataType.EmailAddress)]
        [Display(Name = "Confirm Email")]
        [Compare("Email", ErrorMessage = "The email and confirmation email do not match.")]

        public string ConfirmEmail { get; set; }


        public string Status { get; set; }
        public List<System.Web.Mvc.SelectListItem> StatusList { get; set; }
        [Display(Name = "Status")]
        public string selectStatus { get; set; }
        [Display(Name = "Role Name")]
        public string RoleName { get; set; }




    }
    public class ExternalLoginConfirmationModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class ExternalLoginListViewModel
    {
        public string ReturnUrl { get; set; }
    }

    public class SendCodeModel
    {
        public string SelectedProvider { get; set; }
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
        public string ReturnUrl { get; set; }
        public bool RememberMe { get; set; }
    }

    public class VerifyCodeModel
    {
        [Required]
        public string Provider { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }
        public string ReturnUrl { get; set; }

        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        public bool RememberMe { get; set; }
    }

    public class ForgotModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class LoginModel
    {
        [Required]
        [Display(Name = "Email")]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
    public class RegisterModel
    {

        public string Id { get; set; } = "NA";

        // [Required]
        [DisplayName("First Name")]
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(50, ErrorMessage = "First Name cannot be longer than 50 characters.")]
        public string FirstName { get; set; }

        // [Required]
        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(50, ErrorMessage = "Last Name cannot be longer than 50 characters.")]
        public string LastName { get; set; }

        // [Required]
        [DisplayName("Title")]
        [Required(ErrorMessage = "Title is required")]
        [StringLength(50, ErrorMessage = "Title cannot be longer than 50 characters.")]
        public string Title { get; set; }


        // [Required]
        [DisplayName("Mobile Phone")]
        [Required(ErrorMessage = "Mobile Phone is required")]
        [StringLength(50, ErrorMessage = "Mobile Phone cannot be longer than 50 characters.")]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Mobile Phone is not valid.")]

        public string MobilePhone { get; set; }

        // [Required]
        [DisplayName("Company Name")]
        [Required(ErrorMessage = "Company Name is required")]
        [StringLength(50, ErrorMessage = "Company Name cannot be longer than 50 characters.")]
      
        public string CompanyName { get; set; }

        public string PpocYN { get; set; } = "NA";


        public string UserName { get; set; } = "NA";

       
        [DisplayName("Email")]
        [Required(ErrorMessage = "Email is required")]
        [StringLength(50, ErrorMessage = "Email cannot be longer than 50 characters.")]
        public string Email { get; set; }

        // [Required]
        [Required(ErrorMessage = "Confirm email is required")]
        [StringLength(50, ErrorMessage = "Confirm email cannot be longer than 50 characters.")]
        [DataType(DataType.Password)]
        // [Display(Name = "Confirm email")]
        [DisplayName("Confirm email")]
        [Compare("Email", ErrorMessage = "The email and confirmation email do not match.")]
        public string ConfirmEmail { get; set; }


        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string Category { get; set; }
    }

   
    public class ResetPasswordModel
    {

        //[Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
        //[Required]
        [DataType(DataType.Password)]
        [Display(Name = "Old Password")]
        public string OldPassword { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        //[RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{4,8}$",
        // ErrorMessage = "Password must meet requirements")]
        [PasswordCheck]
        public string Password { get; set; }


        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
        public string UserID { get; set; }
       
    }

    public class ResetPasswordForgotModel
    {


        public string UserID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        [PasswordCheck]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        public string Code { get; set; }

    }


    public class ForgotPasswordModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
        public string returnUrl { get; set; }
    }

    public class PasswordCheck : ValidationAttribute
    {

        public override bool IsValid(object value)
        {
            if (value == null) return true;
            var pwd = value.ToString();
            if (pwd.Length < 6)
            {
                return false;
            }
            if (pwd.Any(char.IsUpper) && pwd.Any(char.IsLower) && pwd.Any(char.IsDigit) && pwd.Any(ch => !Char.IsLetterOrDigit(ch)))
            {
                return true;
            }
            return false;


        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format("Invalid Password. Password must contains One Upper, One Lower, One Digit and Special Character.");
        }
    }


}