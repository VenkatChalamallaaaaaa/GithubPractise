using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace Jobs4AllApp.Utilities
{
    public static class EmailTemplates
    {
        public static string UserRegistrationEmail(string firstName, string lastname, string verifictionlink)
        {
            var baseurl = new ApiClient().GetBaseUrl();

            var callbackUrl = baseurl + "/Account/Login?Code=" + verifictionlink;
            string temp = "Dear " + firstName + " " + lastname + " , <br/><br/>";
            temp = temp + "Welcome to Job4all.Us ! Please confirm your email address by clicking the link below.  ";
            temp = temp + "<br/><br/>";
            temp = temp + "<a href=\"" + callbackUrl + "\">Confirm my email</a>";

            temp = temp + "<br/><br/>";
            temp = temp + "Thank you.";
            return temp;
        }

      
            public static string jobSeekerRegistrationEmail(string firstName, string lastname, string verifictionlink)
            {
                var baseurl = new ApiClient().GetBaseUrl();

                var callbackUrl = baseurl + "/Account/JSLogin?Code=" + verifictionlink;
                string temp = "Dear " + firstName + " " + lastname + " , <br/><br/>";
                temp = temp + "Welcome to Job4all.Us ! Please confirm your email address by clicking the link below.  ";
                temp = temp + "<br/><br/>";
                temp = temp + "<a href=\"" + callbackUrl + "\">Confirm my email</a>";

                temp = temp + "<br/><br/>";
                temp = temp + "Thank you.";
                return temp;
            }

            public static string JobSeekerRegistrationEmail(string firstName, string lastname)
        {
            var baseurl = new ApiClient().GetBaseUrl();

           // var callbackUrl = baseurl + "/Account/Login?Code=" + verifictionlink;
            string temp = "Dear " + firstName + " " + lastname + " , <br/><br/>";
            temp = temp + "Thank you for registering with JOBS4ALL, we will send job notifications as soon as possible. And  your resume will be distributes to the best employers in the USA ";

          //  temp = temp + "Please validate your email account by clicking this link  <a href=\"" + callbackUrl + "\">here</a>";

            temp = temp + "<br/><br/>";
            temp = temp + "Thank you.";
            temp = temp + "<br/><br/>";
            temp = temp + "Jobs4All Support Team.";
            return temp;
        }

        public static string JobSeekerRegistrationUpdateEmail(string firstName, string lastname)
        {
            var baseurl = new ApiClient().GetBaseUrl();

            // var callbackUrl = baseurl + "/Account/Login?Code=" + verifictionlink;
            string temp = "Dear " + lastname + " " + firstName + " , <br/><br/>";
            temp = temp + "You already exist in our jobs database. And Current uploaded profile has been updated successfully. ";

            //  temp = temp + "Please validate your email account by clicking this link  <a href=\"" + callbackUrl + "\">here</a>";

            temp = temp + "<br/><br/>";
            temp = temp + "Thank you.";
            temp = temp + "<br/><br/>";
            temp = temp + "Jobs4All.Us Support Team.";
            return temp;
        }


        public static string ResetPasswordEmail(string firstName, string lastname, string verifictionlink)
        {
            var baseurl = new ApiClient().GetBaseUrl();

            var callbackUrl = baseurl + "/Account/ResetPassword?Code=" + verifictionlink;
            string temp = "Dear " + firstName + " " + lastname + " , <br/><br/>";
            temp = temp + "Please Reset your email Password by clicking this link.   <a href=\"" + callbackUrl + "\">here</a>";

            temp = temp + "<br/><br/>";
            temp = temp + "Thank you.";
            temp = temp + "<br/><br/>";
            temp = temp + "Jobs4All.Us Support Team.";
            return temp;
        }

        public static string EmailTaskStatusChange(string taskName = "", string PreStatus = "", string currentStatus = "")
        {
            StringBuilder Emailtemplate = new StringBuilder();
            Emailtemplate.Append("");
            Emailtemplate.Append("<table width='600px'  bgcolor='#E6E6FA' >");
            Emailtemplate.Append("<tr bgcolor='#E6E6FA'><td>JobID:</td><td>" + taskName + " </td></tr>");
           

            Emailtemplate.Append("</table>");
            return Emailtemplate.ToString();
        }

        public static string UserPaymentTransacationDetails(string firstName, string lastname, string price , string url,string J4ATranscationID)
        {
            var baseurl = new ApiClient().GetBaseUrl();

            var callbackUrl = baseurl + "/Account/Login";//?Code=" + J4ATranscationID;
            var J4AUrl = "https://jobs4all.us/";
            string temp =  "<b>Transcation Id:</b>  " + J4ATranscationID  + "<br/>";
            temp = temp + "<b>Date Processed:</b>  " + DateTime.Now + "<br/>";         
            temp = temp + "<b>Amount:</b> " + price + "<br/><br/>";
            temp = temp + "<b>Dear</b> " + lastname + " " + firstName + ", <br/><br/>";
            temp = temp + "Thank you for choosing Jobs4all. We appreciate your business and have successfully processed the credit/debit card payment for your job posting in the amount listed above." + " " + ", <br/><br/>";
            temp = temp + "<a href=\"" + callbackUrl + "\">Sing-in</a> any time to manage your job postings, Thanks again for choosing <a href=\"" + J4AUrl + "\">Jobs4all.us!.</a>" + ", <br/><br/>";
            temp = temp + "<a href=\"" + url + "\">JobPostedlink</a>";
            temp = temp + "Thank you.";
            temp = temp + "<br/><br/>";
            temp = temp + "Jobs4All.Us Support Team.";
            ;

            /*temp = temp + "<a href=\"" + callbackUrl + "\">Click here</a>"*/
            ;

            temp = temp + "<br/><br/>";
            temp = temp + "Sincerely,";
            temp = temp + "<br/><br/>";
            temp = temp + "Jobs4All.Us Support Team.";
            return temp;





        
}


    }
}