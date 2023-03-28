using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.IO;
using System.Data.SqlClient;
using System.Data;
using HAWebMvc.DaoNAdo;
namespace LeaRun.Utilities
{
    public class EmailXTUtil
    {
        private class SmtpEmail
        {
            public System.Collections.Generic.IList<string> MailTo;
            public System.Collections.Generic.IList<string> MailCC;
            public System.Collections.Generic.IList<string> MailBcc;
            public System.Collections.Generic.IList<string> Attachment;
            public string MailSubject;
            public string MailContent;
            public string FromEmail;
            public void SendEmail()
            {
                if (this.FromEmail == "")
                {
                    EmailXTUtil.SendSmtpEmail(this.MailTo, this.MailCC, this.MailBcc, this.Attachment, this.MailSubject, this.MailContent);
                }
                else
                {
                    EmailXTUtil.SendSmtpEmail(this.MailTo, this.MailCC, this.MailBcc, this.Attachment, this.MailSubject, this.MailContent, this.FromEmail);
                }
            }
        }
        private const string exchangeServer = "partner.outlook.cn";
        private const string exchangeEmail = "oa@herm-archer.com";
        private const string exchangeEmailPwd = "HAThat123";
        private const string exchangeEwsUrl = "https://partner.outlook.cn/EWS/Exchange.asmx";
        public static bool SendSmtpEmail(string mailTo, string mailSubject, string mailContent)
        {
            bool result = false;
            string host = "10.2.50.109";
            string text = "oa@herm-archer.com";
            string password = "HAThat123";
            System.Net.Mail.SmtpClient smtpClient = new System.Net.Mail.SmtpClient();
            smtpClient.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtpClient.Host = host;
            smtpClient.Credentials = new System.Net.NetworkCredential(text, password);
            System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
            mailMessage.From = new System.Net.Mail.MailAddress(text);
            mailMessage.To.Add(new System.Net.Mail.MailAddress(mailTo));
            mailMessage.CC.Add(new System.Net.Mail.MailAddress(mailTo));
            mailMessage.Bcc.Add(new System.Net.Mail.MailAddress(mailTo));
            mailMessage.Subject = mailSubject;
            mailMessage.Body = mailContent;
            System.Net.Mail.Attachment item = new System.Net.Mail.Attachment(System.AppDomain.CurrentDomain.BaseDirectory + "/Upload/template/空模板.xlsx");
            mailMessage.Attachments.Add(item);
            mailMessage.BodyEncoding = System.Text.Encoding.UTF8;
            mailMessage.IsBodyHtml = true;
            mailMessage.Priority = System.Net.Mail.MailPriority.Low;
            try
            {
                smtpClient.Send(mailMessage);
                result = true;
            }
            catch (System.Net.Mail.SmtpException var_7_F6)
            {
            }
            return result;
        }
        public static bool SendSmtpEmail(System.Collections.Generic.IList<string> mailTo, System.Collections.Generic.IList<string> mailCC, System.Collections.Generic.IList<string> mailBcc, System.Collections.Generic.IList<string> attachment, string mailSubject, string mailContent)
        {
            bool result = false;
            System.Net.Mail.SmtpClient smtpClient = new System.Net.Mail.SmtpClient();
            smtpClient.EnableSsl = true;
            smtpClient.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtpClient.Host = "partner.outlook.cn";
            //smtpClient.Host = "mail.herm-archer.com";
            smtpClient.Port = 587;
            smtpClient.Credentials = new System.Net.NetworkCredential("oa@herm-archer.com", "HAThat123");
            System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
            mailMessage.From = new System.Net.Mail.MailAddress("oa@herm-archer.com");
            if (mailTo != null && mailTo.Count > 0)
            {
                for (int i = 0; i < mailTo.Count; i++)
                {
                    mailMessage.To.Add(new System.Net.Mail.MailAddress(mailTo[i]));
                }
            }
            if (mailCC != null && mailCC.Count > 0)
            {
                for (int i = 0; i < mailCC.Count; i++)
                {
                    mailMessage.CC.Add(new System.Net.Mail.MailAddress(mailCC[i]));
                }
            }
            if (mailBcc != null && mailBcc.Count > 0)
            {
                for (int i = 0; i < mailBcc.Count; i++)
                {
                    mailMessage.Bcc.Add(new System.Net.Mail.MailAddress(mailBcc[i]));
                }
            }
            mailMessage.Subject = mailSubject;
            mailMessage.Body = mailContent;
            if (attachment != null && attachment.Count > 0)
            {
                for (int i = 0; i < attachment.Count; i++)
                {
                    System.Net.Mail.Attachment item = new System.Net.Mail.Attachment(attachment[i]);
                    mailMessage.Attachments.Add(item);
                }
            }
            mailMessage.BodyEncoding = System.Text.Encoding.UTF8;
            mailMessage.IsBodyHtml = true;
            mailMessage.Priority = System.Net.Mail.MailPriority.Normal;
            try
            {
                smtpClient.Send(mailMessage);
                result = true;
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                EmailXTUtil.SendSmtpEmail(mailTo, mailCC, mailBcc, attachment, mailSubject, mailContent);
                string s = "";
                if (mailTo != null && mailTo.Count > 0)
                {
                    for (int i = 0; i < mailTo.Count; i++)
                    {
                        s += "88" + mailTo[i] + "##";
                    }
                }
            }
            finally
            {
                if (mailMessage.Attachments != null && mailMessage.Attachments.Count > 0)
                {
                    for (int i = 0; i < mailMessage.Attachments.Count; i++)
                    {
                        mailMessage.Attachments[i].Dispose();
                    }
                }
            }
            return result;
        }

        public static bool SendSmtpEmail(System.Collections.Generic.IList<string> mailTo, System.Collections.Generic.IList<string> mailCC, System.Collections.Generic.IList<string> mailBcc, System.Collections.Generic.IList<string> attachment, string mailSubject, string mailContent, string fromEmail)
        {
            bool result = false;
            System.Net.Mail.SmtpClient smtpClient = new System.Net.Mail.SmtpClient();
            smtpClient.EnableSsl = true;
            smtpClient.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            //smtpClient.Host = "mail.herm-archer.com";
            smtpClient.Host = "partner.outlook.cn";
            smtpClient.Port = 587;
            string text = "oa@herm-archer.com";
            if (fromEmail != "")
            {
                text = fromEmail;
            }
            smtpClient.Credentials = new System.Net.NetworkCredential(text, "HAThat123");
            System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
            mailMessage.From = new System.Net.Mail.MailAddress(text);
            if (mailTo != null && mailTo.Count > 0)
            {
                for (int i = 0; i < mailTo.Count; i++)
                {
                    mailMessage.To.Add(new System.Net.Mail.MailAddress(mailTo[i]));
                }
            }
            if (mailCC != null && mailCC.Count > 0)
            {
                for (int i = 0; i < mailCC.Count; i++)
                {
                    mailMessage.CC.Add(new System.Net.Mail.MailAddress(mailCC[i]));
                }
            }
            if (mailBcc != null && mailBcc.Count > 0)
            {
                for (int i = 0; i < mailBcc.Count; i++)
                {
                    mailMessage.Bcc.Add(new System.Net.Mail.MailAddress(mailBcc[i]));
                }
            }
            mailMessage.Subject = mailSubject;
            mailMessage.Body = mailContent;
            if (attachment != null && attachment.Count > 0)
            {
                for (int i = 0; i < attachment.Count; i++)
                {
                    System.Net.Mail.Attachment item = new System.Net.Mail.Attachment(attachment[i]);
                    mailMessage.Attachments.Add(item);
                }
            }
            mailMessage.BodyEncoding = System.Text.Encoding.UTF8;
            mailMessage.IsBodyHtml = true;
            mailMessage.Priority = System.Net.Mail.MailPriority.Normal;
            try
            {
                smtpClient.Send(mailMessage);
                result = true;
            }
            catch (System.Net.Mail.SmtpException ex)
            {
            }
            finally
            {
                if (mailMessage.Attachments != null && mailMessage.Attachments.Count > 0)
                {
                    for (int i = 0; i < mailMessage.Attachments.Count; i++)
                    {
                        mailMessage.Attachments[i].Dispose();
                    }
                }
            }
            return result;
        }
        public static bool SendSmtpEmailThread(IList<string> mailTo, IList<string> mailCC, IList<string> mailBcc, IList<string> attachment, string mailSubject, string mailContent)
        {

            System.Threading.Thread thread = new System.Threading.Thread(new System.Threading.ThreadStart(new EmailXTUtil.SmtpEmail
            {
                MailTo = mailTo,
                MailCC = mailCC,
                MailBcc = mailBcc,
                Attachment = attachment,
                MailSubject = mailSubject,
                MailContent = mailContent,
                FromEmail = ""
            }.SendEmail));
            thread.Start();
            return true;
        }
        public static bool SendSmtpEmailThread(System.Collections.Generic.IList<string> mailTo, System.Collections.Generic.IList<string> mailCC, System.Collections.Generic.IList<string> mailBcc, System.Collections.Generic.IList<string> attachment, string mailSubject, string mailContent, string fromEmail)
        {
            System.Threading.Thread thread = new System.Threading.Thread(new System.Threading.ThreadStart(new EmailXTUtil.SmtpEmail
            {
                MailTo = mailTo,
                MailCC = mailCC,
                MailBcc = mailBcc,
                Attachment = attachment,
                MailSubject = mailSubject,
                MailContent = mailContent,
                FromEmail = fromEmail
            }.SendEmail));
            thread.Start();
            return true;
        }
    }
}
