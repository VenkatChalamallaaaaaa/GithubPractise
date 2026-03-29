using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobs4AllApp.Utilities
{
    public static class ErrorLog
    {
        public static void LogError(Exception ex, string ContextualMessage = null)
        {
            Exception AnnotatedException = null;
            string ErrorlogEmail = System.Configuration.ConfigurationManager.AppSettings["ErrorLog"];
            if (!string.IsNullOrEmpty(ErrorlogEmail))
            {
                try
                {

                    AnnotatedException = ex;
                    string textBody = "<table border=" + 0 + " cellpadding=" + 0 + " cellspacing=" + 0 + " width = " + 400 + "><tr bgcolor='#E6E6FA'><td><b>Application Name :</b></td> <td> <b> AgileVRMSAPP </b> </td></tr> <td><b>Functional Area :</b></td> <td> <b> " + ContextualMessage + "</b> </td><tr><td><b>Error Details :</b></td> <td> <b> " + ex.Message + "</b></tr><tr><td><b>Inner Exception:</b></td> <td> <b> " + ex.InnerException + "</b></tr><tr><td><b>Statck Trace:</b></td> <td> <b> " + ex.StackTrace + "</b></tr> <tr><td><b>Source:</b></td> <td> <b> " + ex.Source + "</b></tr>" + "";
                    textBody += "</table>";

                    if (ContextualMessage != null)
                    {
                        AnnotatedException = new Exception(ContextualMessage, ex);
                        EmailService.sendEmail("Jobs4all", ErrorlogEmail, textBody, true);
                    }
                    else
                    {
                        EmailService.sendEmail("Jobs4all", ErrorlogEmail, textBody, true);

                    }
                }
                catch (Exception)
                {

                }
            }

        }

        public static void LogError(string msg, string contextualMessage = null)
        {
            var ex = new Exception(msg);
            LogError(ex, contextualMessage);
        }

    }
}
