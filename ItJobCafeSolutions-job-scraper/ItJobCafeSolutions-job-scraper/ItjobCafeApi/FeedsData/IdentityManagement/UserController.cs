using ItjobCafeApi.Models.IdentityManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using ParameterInfo = ItjobCafeApi.Models.IdentityManagement.ParameterInfo;

namespace ItjobCafeApi.FeedsData.IdentityManagement
{
    public static class UserController
    {
        public static int NewUser(ApplicationUser objUser)
        {
            List<ParameterInfo> parameters = new List<ParameterInfo>();
            parameters.Add(new ParameterInfo() { ParameterName = "Id", ParameterValue = objUser.Id });
            parameters.Add(new ParameterInfo() { ParameterName = "FirstName", ParameterValue = objUser.FirstName });
            parameters.Add(new ParameterInfo() { ParameterName = "LastName", ParameterValue = objUser.LastName });
            parameters.Add(new ParameterInfo() { ParameterName = "UserName", ParameterValue = objUser.UserName });
            parameters.Add(new ParameterInfo() { ParameterName = "Email", ParameterValue = objUser.Email });
            parameters.Add(new ParameterInfo() { ParameterName = "Title", ParameterValue = objUser.Title });
            parameters.Add(new ParameterInfo() { ParameterName = "MobilePhone", ParameterValue = objUser.MobilePhone });
            parameters.Add(new ParameterInfo() { ParameterName = "CompanyName", ParameterValue = objUser.CompanyName });
            parameters.Add(new ParameterInfo() { ParameterName = "Password", ParameterValue = objUser.Password });
            parameters.Add(new ParameterInfo() { ParameterName = "Status", ParameterValue = objUser.Status });
            parameters.Add(new ParameterInfo() { ParameterName = "Category", ParameterValue = objUser.Category });
            int success = SqlHelper.ExecuteQuery("NewUser", parameters);
            return success;
        }

        public static int DeleteUser(ApplicationUser objUser)
        {
            List<ParameterInfo> parameters = new List<ParameterInfo>();
            parameters.Add(new ParameterInfo() { ParameterName = "Id", ParameterValue = objUser.Id });
            int success = SqlHelper.ExecuteQuery("DeleteUser", parameters);
            return success;
        }

        public static ApplicationUser GetUser(string id)
        {
            List<ParameterInfo> parameters = new List<ParameterInfo>();
            parameters.Add(new ParameterInfo() { ParameterName = "Id", ParameterValue = id });
            ApplicationUser oUser = SqlHelper.GetRecord<ApplicationUser>("GetUser", parameters);
            return oUser;
        }

        public static ApplicationUser GetUserByCode(string code)
        {
            List<ParameterInfo> parameters = new List<ParameterInfo>();
            parameters.Add(new ParameterInfo() { ParameterName = "code", ParameterValue = code });
            ApplicationUser oUser = SqlHelper.GetRecord<ApplicationUser>("GetUserByCode", parameters);
            return oUser;
        }

        public static ApplicationUser GetUserByUsername(string userName)
        {
            List<ParameterInfo> parameters = new List<ParameterInfo>();
            parameters.Add(new ParameterInfo() { ParameterName = "Username", ParameterValue = userName });
            ApplicationUser oUser = SqlHelper.GetRecord<ApplicationUser>("GetUserByUsername", parameters);
            return oUser;
        }

        public static int UpdateUser(ApplicationUser objUser)
        {
            List<ParameterInfo> parameters = new List<ParameterInfo>();
           
            parameters.Add(new ParameterInfo() { ParameterName = "UserName", ParameterValue = objUser.UserName });
            parameters.Add(new ParameterInfo() { ParameterName = "Password", ParameterValue = objUser.Password });    


            int success = SqlHelper.ExecuteQuery("UpdateUser", parameters);
            return success;
        }

        public static int ActivateUser(string code)
        {
            List<ParameterInfo> parameters = new List<ParameterInfo>();
            parameters.Add(new ParameterInfo() { ParameterName = "Code", ParameterValue =code });
            int success = SqlHelper.ExecuteQuery("ActivateUser", parameters);
            return success;                
        }
    }
}
