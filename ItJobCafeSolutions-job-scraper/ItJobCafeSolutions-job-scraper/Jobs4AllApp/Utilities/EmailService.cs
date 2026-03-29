using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace Jobs4AllApp.Utilities
{
    public static class EmailService
    {

        public static void sendEmail(string sTitle, string AddressTo, string messagebody, bool htmlMode = false)
        {
            try
            {
                string fromAddress = System.Configuration.ConfigurationManager.AppSettings["SMTPFromAddress"];
                if (!string.IsNullOrEmpty(fromAddress))
                {
                    MailMessage message = new MailMessage(
                    fromAddress,
                    AddressTo,
                    sTitle,
                    messagebody);
                    message.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();

                    smtp.Send(message);
                }

            }
            catch (Exception ex)
            {
                //  ErrorLog.LogError(ex, " Problem in sending Mails");
            }

        }

        public static void sendEmailToUsers(string sTitle, string AddressTo, string messagebody, bool htmlMode = false, Attachment attachment = null)
        {
            try
            {
                string fromAddress = System.Configuration.ConfigurationManager.AppSettings["SMTPFromAddress"];
                if (!string.IsNullOrEmpty(fromAddress))
                {
                    MailMessage message = new MailMessage(
                    fromAddress,
                    AddressTo,
                    sTitle,

                    messagebody);
                    if (attachment != null)
                    {
                        message.Attachments.Add(attachment);
                    }
                    message.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();

                    smtp.Send(message);
                }

            }
            catch (Exception ex)
            {
                //  ErrorLog.LogError(ex, " Problem in sending Mails");
            }

        }






        public static void sendEmailToEmployer(string sTitle, string AddressTo, string messagebody, bool htmlMode = false, Attachment attachment = null)
        {
            try
            {
                string fromAddress = System.Configuration.ConfigurationManager.AppSettings["SMTPFromAddress"];
                if (!string.IsNullOrEmpty(fromAddress))
                {
                    MailMessage message = new MailMessage(
                    fromAddress,
                    AddressTo,
                    sTitle,
                    //firstName,
                    //lastName,
                    //J4ATranscationID,

                    messagebody);
                    if (attachment != null)
                    {
                        message.Attachments.Add(attachment);
                    }
                    message.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();

                    smtp.Send(message);
                }

            }
            catch (Exception ex)
            {
                //  ErrorLog.LogError(ex, " Problem in sending Mails");
            }

        }


        public static void sendEmailWithAttachment(string sTitle, string AddressTo, string messagebody, bool htmlMode = false, Attachment attachment = null, bool encode = false)
        {
            try
            {
                string fromAddress = System.Configuration.ConfigurationManager.AppSettings["SMTPFromAddress"];
                var sendingMessage = string.Empty;
                if (!string.IsNullOrEmpty(fromAddress))
                {
                    MailMessage message = new MailMessage(
                    fromAddress,
                    AddressTo,
                    sTitle,

                    messagebody);
                    if (attachment != null)
                    {

                        message.Attachments.Add(attachment);
                    }
                    message.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();

                    smtp.Send(message);
                }

            }
            catch (Exception ex)
            {
                //ServiceLog.WriteErrorLog(ex);
            }

        }

    }
}
