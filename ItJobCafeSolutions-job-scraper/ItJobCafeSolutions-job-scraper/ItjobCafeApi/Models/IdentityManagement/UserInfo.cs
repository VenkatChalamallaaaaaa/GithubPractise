using ItjobCafeApi.Utilities;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models.IdentityManagement
{
    public class UserInfo: IUser<string>
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public EnumUserStatus Status { get; set; }
    }

    public class CustomUser
    {
        public string Id { get; set; }       
        public string FirstName { get; set; }       
        public string LastName { get; set; }    
        public string Title { get; set; }   
        public string MobilePhone { get; set; }    
        public string CompanyName { get; set; }     
        public string UserName { get; set; }
        public string Email { get; set; }      
        public string ConfirmEmail { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

    }
}