using ItjobCafeApi.FeedsData.IdentityStore;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading.Tasks;
using System.Web.Http;
using ItjobCafeApi.Models.IdentityManagement;
using ItjobCafeApi.Helper;

namespace ItjobCafeApi.Controllers
{
    [RoutePrefix("api/Account")]
    public class AccountController : ApiController
    {

        public AccountController()
        {

        }

        [Route("Token")]
        public async Task<HttpResponseMessage> Token(FormDataCollection login)
        {
            HttpResponseMessage result = new HttpResponseMessage();
            if (login != null)
            {
                var user = await new UserStore().FindByNameAsync(login["username"].ToString());

                if (user == null)
                {
                    HttpError error = new HttpError("User Name is not exist.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                    //  return;
                }
                else
                {
                    if (user.Category == "C")
                    {
                        HttpError error = new HttpError("User Name is registered as A Job Seeker.");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);


                    }

                    if (user.Status == Utilities.EnumUserStatus.Banned)
                    {
                        HttpError error = new HttpError("Your account has been in-activated.");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);

                    }
                    if (user.Status == Utilities.EnumUserStatus.Pending)
                    {
                        HttpError error = new HttpError("Please Activate your Account");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);

                    }

                }

                if (user.Status == Utilities.EnumUserStatus.LockedOut)
                {
                    HttpError error = new HttpError("Your account has been locked out for 30 minutes due to multiple failed login attempts.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                }
                if (user.Status == Utilities.EnumUserStatus.LockedOut)
                {
                    HttpError error = new HttpError("Your account has been locked out for 30 minutes due to multiple failed login attempts.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                }
                if (user.Status == Utilities.EnumUserStatus.Active)
                {
                    if (PasswordCheck(user, login["Password"].ToString()))
                    {
                        var date=  System.DateTime.Now.ToShortDateString();
                        //need to check for tractionid ref
                        string securitytoken = SecurityManager.GenerateToken(user.Email, user.Password, "IPADDRESS", "USERAGENT", Convert.ToDateTime(date).Ticks);
                        result.Headers.Add("Access-token", securitytoken);
                        result.StatusCode = System.Net.HttpStatusCode.OK;
                    }
                    else
                    {

                        HttpError error = new HttpError("User Name and Password is wrong");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                    }

                }


            }
            else
            {
                HttpError error = new HttpError("Your accout is In active - Please contact administrator. ");
                return Request.CreateResponse(HttpStatusCode.BadRequest, error);
            }
            return result;
        }


        [Route("JSToken")]
        public async Task<HttpResponseMessage> JSToken(FormDataCollection login)
        {
            HttpResponseMessage result = new HttpResponseMessage();
            if (login != null)
            {
                var user = await new UserStore().FindByNameAsync(login["username"].ToString());
                
                if (user == null)
                {
                    HttpError error = new HttpError("User Name is not exist.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                    //  return;
                }
                else
                {
                    if (user.Category != "C")
                    {
                        HttpError error = new HttpError("User Name is registered as A employer.");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);


                    }

                    if (user.Status == Utilities.EnumUserStatus.Banned)
                    {
                        HttpError error = new HttpError("Your account has been in-activated.");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);

                    }
                    if (user.Status == Utilities.EnumUserStatus.Pending)
                    {
                        HttpError error = new HttpError("Please Activate your Account");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);

                    }

                }

                if (user.Status == Utilities.EnumUserStatus.LockedOut)
                {
                    HttpError error = new HttpError("Your account has been locked out for 30 minutes due to multiple failed login attempts.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                }
                if (user.Status == Utilities.EnumUserStatus.LockedOut)
                {
                    HttpError error = new HttpError("Your account has been locked out for 30 minutes due to multiple failed login attempts.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                }
                if (user.Status == Utilities.EnumUserStatus.Active)
                {
                    if (PasswordCheck(user, login["Password"].ToString()))
                    {
                        var date = System.DateTime.Now.ToShortDateString();
                        //need to check for tractionid ref
                        string securitytoken = SecurityManager.GenerateToken(user.Email, user.Password, "IPADDRESS", "USERAGENT", Convert.ToDateTime(date).Ticks);
                        result.Headers.Add("Access-token", securitytoken);
                        result.StatusCode = System.Net.HttpStatusCode.OK;
                    }
                    else
                    {

                        HttpError error = new HttpError("User Name and Password is wrong");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                    }

                }


            }
            else
            {
                HttpError error = new HttpError("Your accout is In active - Please contact administrator. ");
                return Request.CreateResponse(HttpStatusCode.BadRequest, error);
            }
            return result;
        }


        [Route("ResetPassword")]
        public async Task<HttpResponseMessage> ResetPassword(FormDataCollection login)
        {
            HttpResponseMessage result = new HttpResponseMessage();
            if (login != null)
            {
                var user =  new UserStore().FindByCode(login["Code"].ToString());

                if (user == null)
                {
                    HttpError error = new HttpError("User Name is not exist.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                    //  return;
                }
                else
                {
                    if (user.Status == Utilities.EnumUserStatus.Banned)
                    {
                        HttpError error = new HttpError("Your account has been in-activated.");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);

                    }
                    if (user.Status == Utilities.EnumUserStatus.Pending)
                    {
                        HttpError error = new HttpError("Please Activate your Account");
                        return Request.CreateResponse(HttpStatusCode.BadRequest, error);

                    }

                }

                if (user.Status == Utilities.EnumUserStatus.LockedOut)
                {
                    HttpError error = new HttpError("Your account has been locked out for 30 minutes due to multiple failed login attempts.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                }
                if (user.Status == Utilities.EnumUserStatus.LockedOut)
                {
                    HttpError error = new HttpError("Your account has been locked out for 30 minutes due to multiple failed login attempts.");
                    return Request.CreateResponse(HttpStatusCode.BadRequest, error);
                }


                if (user.Status == Utilities.EnumUserStatus.Active)
                {
                    user.Password= login["Password"].ToString();

                    await new UserStore().UpdateAsync(user);
                    return Request.CreateResponse(HttpStatusCode.OK,"Success");
                }


            }
            else
            {
                HttpError error = new HttpError("Your accout is In active - Please contact administrator. ");
                return Request.CreateResponse(HttpStatusCode.BadRequest, error);
            }
            return result;
        }


        // POST api/Account/Register
        [AllowAnonymous]
        [Route("Register")]
        public async Task<HttpResponseMessage> Register(RegisterBindingModel model)
        {
            ApplicationUser user = new ApplicationUser();
            HttpResponseMessage message = new HttpResponseMessage();
            var appuser = new UserStore().FindByName(model.Email.Trim());
            if (appuser == null)
            {

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.MobilePhone = model.MobilePhone;
                user.CompanyName = model.CompanyName;
                user.Title = model.Title;
                user.Email = model.Email.Trim();
                user.UserName = model.Email.Trim();
                user.Password = model.Password;
                user.Status = Utilities.EnumUserStatus.Pending;
                user.Category = model.Category;
                await new UserStore().CreateAsync(user);
               
                return Request.CreateResponse(HttpStatusCode.OK);

            }
            else
            {
                if (appuser.UserName.ToLower() == model.Email.Trim().ToLower())
                {
                    if (appuser.Category == "E")
                    {
                        return Request.CreateErrorResponse(HttpStatusCode.NotFound, "EE");
                    }
                    else
                    {
                        return Request.CreateErrorResponse(HttpStatusCode.NotFound, "CE");
                    }
                    
                }
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, "EmailExist");

            }
            
        }

        private bool PasswordCheck(ApplicationUser user, string password)
        {
            return user.Password == password;
        }

        [AllowAnonymous]
        [Route("GetVerificationCode")]
        public  HttpResponseMessage GetVerificationCode()
        {
            var securityCheckModel = new SecurityCheckModel();
            if (this.Request.Headers.Authorization != null)
            {
                string token = this.Request.Headers.Authorization.Parameter;

                if (!string.IsNullOrEmpty(token))
                {
                    securityCheckModel =   SecurityManager.IsTokenValid(token,"","");
                }
            }
            

            HttpResponseMessage message = new HttpResponseMessage();
            if (securityCheckModel.IsTokenValid)
            {
                var appuser1 = new UserStore().FindByName(securityCheckModel.UserID);
                if (appuser1 != null)
                {
                    var returnModel = new VerificationModel();
                    returnModel.FirstName = appuser1.FirstName;
                    returnModel.LastName = appuser1.LastName;
                    returnModel.Username = appuser1.UserName;
                    returnModel.Code = appuser1.Code;
                    returnModel.BaseUserId = appuser1.Id;
                    return Request.CreateResponse<VerificationModel>(HttpStatusCode.OK, returnModel);
                }
                else
                {
                    return Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Access denied");

                }
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.Unauthorized,"Access denied");
            }
        }

        [AllowAnonymous]
        [Route("GetUserByCode")]
        public HttpResponseMessage GetUserByCode(string code)
        {
            try
            {
                HttpResponseMessage message = new HttpResponseMessage();
                var appuser1 = new UserStore().FindByCode(code);
                if (appuser1 != null)
                {
                    var returnModel = new VerificationModel();
                    returnModel.FirstName = appuser1.FirstName;
                    returnModel.LastName = appuser1.LastName;
                    returnModel.Username = appuser1.UserName;
                    returnModel.Code = appuser1.Code;
                    return Request.CreateResponse<VerificationModel>(HttpStatusCode.OK, returnModel);
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "CodeNotExist");
            }
            catch
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, "CodeNotExist");
            }
        }


        [AllowAnonymous]
        [Route("GetUserVerificationCode")]
        public HttpResponseMessage GetUserVerificationCode(string useremail)
        {          


        
            if (!String.IsNullOrEmpty(useremail))
            {
                var appuser1 = new UserStore().FindByName(useremail);
                var returnModel = new VerificationModel();
                returnModel.FirstName = appuser1.FirstName;
                returnModel.LastName = appuser1.LastName;
                returnModel.Username = appuser1.UserName;
                returnModel.Code = appuser1.Code;
                returnModel.BaseUserId = appuser1.Id;
                return Request.CreateResponse<VerificationModel>(HttpStatusCode.OK, returnModel);
            }
            else
            {
                return Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Access denied");
            }
        }


        [AllowAnonymous]
        [Route("GetActivateAccount")]
        public HttpResponseMessage GetActivateAccount(string code)
        {
            HttpResponseMessage message = new HttpResponseMessage();
            var appuser = new UserStore().FindByCode(code);
            if (!string.IsNullOrEmpty(appuser.UserName.ToLower()))
            {
                if(code==appuser.Code)
                {
                    new UserStore().ActivateUser(code);
                    return Request.CreateResponse<string>(HttpStatusCode.OK, "Success");

                }
                else
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, "CodeNotExist");
            }
            return Request.CreateResponse<string>(HttpStatusCode.OK, "Success");

        }
    }
}
