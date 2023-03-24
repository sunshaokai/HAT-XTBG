using Microsoft.Exchange.WebServices.Data;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.IO;
using System.Data.SqlClient;

namespace LeaRun.Business
{
    public class XTEmailUtil
    {
        private class ExchangeEmail
        {
            public string MailTo;
            public string MailSubject;
            public string MailContent;
            public string MailCc;
            public string MailBcc;
            public void SendEmail()
            {
                XTEmailUtil.SendExchangeEmail(this.MailTo, this.MailSubject, this.MailContent);
            }
            public void SendEmailCc()
            {
                XTEmailUtil.SendExchangeEmail(this.MailTo, this.MailCc, this.MailBcc, this.MailSubject, this.MailContent);
            }
        }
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
                    XTEmailUtil.SendSmtpEmail(this.MailTo, this.MailCC, this.MailBcc, this.Attachment, this.MailSubject, this.MailContent);
                }
                else
                {
                    XTEmailUtil.SendSmtpEmail(this.MailTo, this.MailCC, this.MailBcc, this.Attachment, this.MailSubject, this.MailContent, this.FromEmail);
                }
            }
        }
        //private const string exchangeServer = "mail.herm-archer.com";
        //private const string exchangeServer = "partner.outlook.cn";
        private const string exchangeServer = "partner.outlook.cn";
        private const string exchangeEmail = "oa@herm-archer.com";
        private const string exchangeEmailPwd = "HAThat123";
        //private const string exchangeEwsUrl = "https://mail.herm-archer.com/EWS/Exchange.asmx";
        private const string exchangeEwsUrl = "https://partner.outlook.cn/EWS/Exchange.asmx";
        public static bool SendExchangeEmail(string mailTo, string mailSubject, string mailContent)
        {
            ExchangeService exchangeService = new ExchangeService();
            string userName = "oa@herm-archer.com".Split(new char[]
            {
                '@'
            })[0];
            string password = "HAThat123";
            string domain = "oa@herm-archer.com".Split(new char[]
            {
                '@'
            })[1];
            string emailAddress = "oa@herm-archer.com";
            exchangeService.Credentials = new System.Net.NetworkCredential(userName, password, domain);
            exchangeService.TraceEnabled = true;
            try
            {
                exchangeService.AutodiscoverUrl(emailAddress);
            }
            catch (Exception)
            {
            }
           
            EmailMessage emailMessage = new EmailMessage(exchangeService);
            emailMessage.Subject = mailSubject;
            emailMessage.Body = mailContent;
            string[] array = mailTo.Split(new char[]
            {
                ';'
            });
            for (int i = 0; i < array.Length; i++)
            {
                if (!string.IsNullOrEmpty(array[i].Trim()))
                {
                    emailMessage.ToRecipients.Add(array[i]);
                }
            }
            emailMessage.Save();
            emailMessage.SendAndSaveCopy();
            return true;
        }
        public static bool SendExchangeEmail(string mailTo, string mailCc, string mailBcc, string mailSubject, string mailContent)
        {
            ExchangeService exchangeService = new ExchangeService();
            string userName = "oa@herm-archer.com".Split(new char[]
            {
                '@'
            })[0];
            string password = "HAThat123";
            string domain = "oa@herm-archer.com".Split(new char[]
            {
                '@'
            })[1];
            string emailAddress = "oa@herm-archer.com";
            exchangeService.Credentials = new System.Net.NetworkCredential(userName, password, domain);
            exchangeService.TraceEnabled = true;
            exchangeService.AutodiscoverUrl(emailAddress);
            EmailMessage emailMessage = new EmailMessage(exchangeService);
            emailMessage.Subject = mailSubject;
            emailMessage.Body = mailContent;
            string[] array = mailTo.Split(new char[]
            {
                ';'
            });
            for (int i = 0; i < array.Length; i++)
            {
                if (!string.IsNullOrEmpty(array[i].Trim()))
                {
                    emailMessage.ToRecipients.Add(array[i]);
                }
            }
            if (!string.IsNullOrEmpty(mailCc))
            {
                string[] array2 = mailCc.Split(new char[]
                {
                    ';'
                });
                for (int i = 0; i < array2.Length; i++)
                {
                    if (!string.IsNullOrEmpty(array2[i].Trim()))
                    {
                        emailMessage.CcRecipients.Add(array2[i]);
                    }
                }
            }
            if (!string.IsNullOrEmpty(mailBcc))
            {
                string[] array3 = mailBcc.Split(new char[]
                {
                    ';'
                });
                for (int i = 0; i < array3.Length; i++)
                {
                    if (!string.IsNullOrEmpty(array3[i].Trim()))
                    {
                        emailMessage.BccRecipients.Add(array3[i]);
                    }
                }
            }
            emailMessage.Save();
            emailMessage.SendAndSaveCopy();
            return true;
        }
        public static bool SendExchangeEmail(System.Collections.Generic.IList<string> mailTo, string mailSubject, string mailContent)
        {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            for (int i = 0; i < mailTo.Count; i++)
            {
                if (!string.IsNullOrEmpty(mailTo[i].Trim()))
                {
                    if (i != 0)
                    {
                        stringBuilder.Append(";");
                    }
                    stringBuilder.Append(mailTo[i].Trim());
                }
            }
            return XTEmailUtil.SendExchangeEmail(stringBuilder.ToString(), mailSubject, mailContent);
        }
        public static bool SendExchangeEmail(System.Collections.Generic.IList<string> mailTo, System.Collections.Generic.IList<string> mailCc, System.Collections.Generic.IList<string> mailBcc, string mailSubject, string mailContent)
        {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            System.Text.StringBuilder stringBuilder2 = new System.Text.StringBuilder();
            System.Text.StringBuilder stringBuilder3 = new System.Text.StringBuilder();
            for (int i = 0; i < mailTo.Count; i++)
            {
                if (!string.IsNullOrEmpty(mailTo[i].Trim()))
                {
                    if (i != 0)
                    {
                        stringBuilder.Append(";");
                    }
                    stringBuilder.Append(mailTo[i].Trim());
                }
            }
            if (mailCc != null)
            {
                for (int i = 0; i < mailCc.Count; i++)
                {
                    if (!string.IsNullOrEmpty(mailCc[i].Trim()))
                    {
                        if (i != 0)
                        {
                            stringBuilder2.Append(";");
                        }
                        stringBuilder2.Append(mailCc[i].Trim());
                    }
                }
            }
            if (mailBcc != null)
            {
                for (int i = 0; i < mailBcc.Count; i++)
                {
                    if (!string.IsNullOrEmpty(mailBcc[i].Trim()))
                    {
                        if (i != 0)
                        {
                            stringBuilder3.Append(";");
                        }
                        stringBuilder3.Append(mailBcc[i].Trim());
                    }
                }
            }
            return XTEmailUtil.SendExchangeEmail(stringBuilder.ToString(), stringBuilder2.ToString(), stringBuilder3.ToString(), mailSubject, mailContent);
        }
        public static bool SendExchangeEmailThread(string mailTo, string mailSubject, string mailContent)
        {
            System.Threading.Thread thread = new System.Threading.Thread(new System.Threading.ThreadStart(new XTEmailUtil.ExchangeEmail
            {
                MailTo = mailTo,
                MailSubject = mailSubject,
                MailContent = mailContent
            }.SendEmail));
            thread.Start();
            return true;
        }
        public static bool SendExchangeEmailThread(string mailTo, string mailCc, string mailBcc, string mailSubject, string mailContent)
        {
            System.Threading.Thread thread = new System.Threading.Thread(new System.Threading.ThreadStart(new XTEmailUtil.ExchangeEmail
            {
                MailTo = mailTo,
                MailCc = mailCc,
                MailBcc = mailBcc,
                MailSubject = mailSubject,
                MailContent = mailContent
            }.SendEmailCc));
            thread.Start();
            return true;
        }
        public static bool SendExchangeEmailThread(System.Collections.Generic.IList<string> mailTo, string mailSubject, string mailContent)
        {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            for (int i = 0; i < mailTo.Count; i++)
            {
                if (!string.IsNullOrEmpty(mailTo[i].Trim()))
                {
                    if (i != 0)
                    {
                        stringBuilder.Append(";");
                    }
                    stringBuilder.Append(mailTo[i].Trim());
                }
            }
            return XTEmailUtil.SendExchangeEmailThread(stringBuilder.ToString(), mailSubject, mailContent);
        }
        public static bool SendExchangeEmailThread(System.Collections.Generic.IList<string> mailTo, System.Collections.Generic.IList<string> mailCc, System.Collections.Generic.IList<string> mailBcc, string mailSubject, string mailContent)
        {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            System.Text.StringBuilder stringBuilder2 = new System.Text.StringBuilder();
            System.Text.StringBuilder stringBuilder3 = new System.Text.StringBuilder();
            for (int i = 0; i < mailTo.Count; i++)
            {
                if (!string.IsNullOrEmpty(mailTo[i].Trim()))
                {
                    if (i != 0)
                    {
                        stringBuilder.Append(";");
                    }
                    stringBuilder.Append(mailTo[i].Trim());
                }
            }
            if (mailCc != null)
            {
                for (int i = 0; i < mailCc.Count; i++)
                {
                    if (!string.IsNullOrEmpty(mailCc[i].Trim()))
                    {
                        if (i != 0)
                        {
                            stringBuilder2.Append(";");
                        }
                        stringBuilder2.Append(mailCc[i].Trim());
                    }
                }
            }
            if (mailBcc != null)
            {
                for (int i = 0; i < mailBcc.Count; i++)
                {
                    if (!string.IsNullOrEmpty(mailBcc[i].Trim()))
                    {
                        if (i != 0)
                        {
                            stringBuilder3.Append(";");
                        }
                        stringBuilder3.Append(mailBcc[i].Trim());
                    }
                }
            }
            return XTEmailUtil.SendExchangeEmailThread(stringBuilder.ToString(), stringBuilder2.ToString(), stringBuilder3.ToString(), mailSubject, mailContent);
        }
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
            catch (System.Net.Mail.SmtpException )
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
            smtpClient.Credentials = new System.Net.NetworkCredential("xt@herm-archer.com", "HAThat123");
            System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
            mailMessage.From = new System.Net.Mail.MailAddress("xt@herm-archer.com");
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
                string s = "";
                if (mailTo != null && mailTo.Count > 0)
                {
                    for (int i = 0; i < mailTo.Count; i++)
                    {
                       s+="88"+mailTo[i]+"##";
                    }
                }
                LogUtil.GetInstance().WriteLog(s+"      ****"+ex.ToString()+"/r/n"+ex.StackTrace);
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
                LogUtil.GetInstance().WriteLog(ex.ToString());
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
        //public int i = 0;
        public static bool SendSmtpEmailThread(IList<string> mailTo, IList<string> mailCC, IList<string> mailBcc, IList<string> attachment, string mailSubject, string mailContent)
        {
            try
            {
                System.Threading.Thread thread = new System.Threading.Thread(new System.Threading.ThreadStart(new XTEmailUtil.SmtpEmail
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
            catch (Exception )
            {

                throw;
            }
           
        }
        public static bool SendSmtpEmailThread(System.Collections.Generic.IList<string> mailTo, System.Collections.Generic.IList<string> mailCC, System.Collections.Generic.IList<string> mailBcc, System.Collections.Generic.IList<string> attachment, string mailSubject, string mailContent, string fromEmail)
        {
            System.Threading.Thread thread = new System.Threading.Thread(new System.Threading.ThreadStart(new XTEmailUtil.SmtpEmail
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
        public static void TestMail()
        {
            ExchangeService exchangeService = new ExchangeService(ExchangeVersion.Exchange2013);
            string username = "oa@herm-archer.com".Split(new char[]
            {
                '@'
            })[0];
            string domain = "oa@herm-archer.com".Split(new char[]
            {
                '@'
            })[1];
            exchangeService.Credentials = new WebCredentials(username, "HAThat123", domain);
            exchangeService.Url = new System.Uri("https://partner.outlook.cn/EWS/Exchange.asmx");
            exchangeService.AutodiscoverUrl("oa@herm-archer.com");
            SearchFilter searchFilter = new SearchFilter.IsEqualTo(EmailMessageSchema.IsRead, false);
            FindItemsResults<Item> findItemsResults = exchangeService.FindItems(WellKnownFolderName.Inbox, searchFilter, new ItemView(10));
            foreach (Item current in findItemsResults.Items)
            {
                EmailMessage emailMessage = EmailMessage.Bind(exchangeService, current.Id);
                if (!emailMessage.IsRead)
                {
                    string conversationTopic = emailMessage.ConversationTopic;
                    MessageBody body = emailMessage.Body;
                    string address = emailMessage.From.Address;
                    emailMessage.IsRead = true;
                    emailMessage.Update(ConflictResolutionMode.AlwaysOverwrite);
                }
            }
        }
    }
}
