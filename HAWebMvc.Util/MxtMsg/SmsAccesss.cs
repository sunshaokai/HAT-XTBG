using System;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
namespace HAWebMvc.Util.MxtMsg
{
    public class SmsAccesss
    {
        private static System.Net.HttpWebRequest httpWReq;
        private static System.Net.HttpWebResponse httpWResp;
        private static System.Net.CookieContainer cookie = null;
        private string _UserId = "";
        private string _UserAccount = "";
        private string _UserPassword = "";
        private string _UserToken = "";
        private string _UserSmsNums = "";
        public string UserId
        {
            get
            {
                return this._UserId;
            }
            set
            {
                this._UserId = value;
            }
        }
        public string UserAccount
        {
            get
            {
                return this._UserAccount;
            }
            set
            {
                this._UserAccount = value;
            }
        }
        public string UserPassword
        {
            get
            {
                return this._UserPassword;
            }
            set
            {
                this._UserPassword = value;
            }
        }
        public string UserToken
        {
            get
            {
                return this._UserToken;
            }
            set
            {
                this._UserToken = value;
            }
        }
        public string UserSmsNums
        {
            get
            {
                return this._UserSmsNums;
            }
            set
            {
                this._UserSmsNums = value;
            }
        }
        public System.Net.CookieContainer Cookie
        {
            get
            {
                if (SmsAccesss.cookie == null)
                {
                    SmsAccesss.cookie = new System.Net.CookieContainer();
                }
                return SmsAccesss.cookie;
            }
        }
        public bool Login()
        {
            string uri = string.Concat(new string[]
            {
                "http://www.mxtong.net.cn:8080/GateWay/Services.asmx/UserLogin?UserID=",
                this.UserId,
                "&Account=",
                this.UserAccount,
                "&Password=",
                this.UserPassword
            });
            string webResponse = this.GetWebResponse(uri);
            bool result;
            if (webResponse != "")
            {
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(webResponse);
                XmlElement documentElement = xmlDocument.DocumentElement;
                XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
                xmlNamespaceManager.AddNamespace("sms", "LoginReturns");
                XmlNode xmlNode = xmlDocument.SelectSingleNode("//sms:RetCode", xmlNamespaceManager);
                XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//sms:Token", xmlNamespaceManager);
                XmlNode xmlNode3 = xmlDocument.SelectSingleNode("//sms:SmsStock", xmlNamespaceManager);
                if (xmlNode.InnerText == "Sucess")
                {
                    result = true;
                    this._UserToken = xmlNode2.InnerText;
                    this.UserSmsNums = xmlNode3.InnerText;
                }
                else
                {
                    result = false;
                }
            }
            else
            {
                result = false;
            }
            return result;
        }
        public void UserLoginOut()
        {
            string uri = "http://www.mxtong.net.cn:8080/GateWay/Services.asmx/UserLogOff?Token=" + this.UserToken;
            this.GetWebResponse(uri);
        }
        public string SmsStock()
        {
            this.Login();
            return this.UserSmsNums;
        }
        public SendMsg SendMsg(string mobile, string msgcontent, string sendtime, int intype, string PostFixNumber)
        {
            SendMsg sendMsg = new SendMsg();
            string uri = string.Concat(new object[]
            {
                "http://www.mxtong.net.cn:8080/gateway/Services.asmx/DirectSend?UserID=",
                this.UserId,
                "&Account=",
                this.UserAccount,
                "&Password=",
                this.UserPassword,
                "&Phones=",
                mobile,
                "&Content=",
                msgcontent,
                "&SendTime=",
                sendtime,
                "&SendType=",
                intype,
                "&PostFixNumber=",
                PostFixNumber
            });
            string webResponse = this.GetWebResponse(uri);
            string rtustr;
            if (webResponse != "")
            {
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(webResponse);
                XmlElement documentElement = xmlDocument.DocumentElement;
                XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
                xmlNamespaceManager.AddNamespace("sms", "JobSendedDescription");
                XmlNode xmlNode = xmlDocument.SelectSingleNode("//sms:Message", xmlNamespaceManager);
                XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//sms:RetCode", xmlNamespaceManager);
                XmlNode xmlNode3 = xmlDocument.SelectSingleNode("//sms:JobID", xmlNamespaceManager);
                XmlNode xmlNode4 = xmlDocument.SelectSingleNode("//sms:OKPhoneCounts", xmlNamespaceManager);
                XmlNode xmlNode5 = xmlDocument.SelectSingleNode("//sms:StockReduced", xmlNamespaceManager);
                XmlNode xmlNode6 = xmlDocument.SelectSingleNode("//sms:ErrPhones", xmlNamespaceManager);
                if (xmlNode2.InnerText == "Sucess")
                {
                    sendMsg.ErrPhones = xmlNode6.InnerText.Trim();
                    sendMsg.JobID = int.Parse(xmlNode3.InnerText.Trim());
                    sendMsg.OKPhoneCounts = int.Parse(xmlNode4.InnerText.ToString());
                    sendMsg.RetCode = xmlNode2.InnerText.Trim();
                    sendMsg.StockReduced = int.Parse(xmlNode5.InnerText.Trim());
                    rtustr = "发送成功!";
                }
                else
                {
                    sendMsg.Message = xmlNode.InnerText.Trim();
                    rtustr = "发送失败!" + xmlNode.InnerText;
                }
            }
            else
            {
                rtustr = "发送失败!服务器异常错误!";
            }
            sendMsg.Rtustr = rtustr;
            return sendMsg;
        }
        public string ChangeUserPassword(string OldPassword, string NewPassword)
        {
            this.Login();
            string uri = string.Concat(new string[]
            {
                "http://www.mxtong.net.cn:8080/GateWay/Services.asmx/PasswordChange?Token=",
                this.UserToken,
                "&oldPSW=",
                OldPassword,
                "&newPSW=",
                NewPassword
            });
            string webResponse = this.GetWebResponse(uri);
            string result;
            if (webResponse != null)
            {
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(webResponse);
                XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
                xmlNamespaceManager.AddNamespace("sms", "CommonReturn");
                XmlNode xmlNode = xmlDocument.SelectSingleNode("//sms:RetCode", xmlNamespaceManager);
                XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//sms:Message", xmlNamespaceManager);
                if (xmlNode.InnerText == "Sucess")
                {
                    result = "密码修改成功!";
                }
                else
                {
                    result = "密码修改失败!" + xmlNode2.InnerText;
                }
            }
            else
            {
                result = "服务器错误,密码修改失败!";
            }
            this.UserLoginOut();
            return result;
        }
        public string GetReplyMsg()
        {
            string text = "false";
            string uri = string.Concat(new string[]
            {
                "http://www.mxtong.net.cn:8080/GateWay/Services.asmx/DirectFetchSMS?UserID=",
                this.UserId,
                "&Account=",
                this.UserAccount,
                "&Password=",
                this.UserPassword
            });
            string webResponse = this.GetWebResponse(uri);
            string result;
            try
            {
                if (webResponse != null)
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(webResponse);
                    XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
                    xmlNamespaceManager.AddNamespace("sms", "http://tempuri.org/");
                    XmlNode xmlNode = xmlDocument.SelectSingleNode("//sms:RetCode", xmlNamespaceManager);
                    if (xmlNode.InnerText == "Sucess")
                    {
                        string innerText = xmlDocument.SelectSingleNode("//sms:SMSGroup", xmlNamespaceManager).InnerText;
                        string value = xmlDocument.SelectSingleNode("//sms:SMSGroup", xmlNamespaceManager).Attributes["Phone"].Value;
                        string value2 = xmlDocument.SelectSingleNode("//sms:SMSGroup", xmlNamespaceManager).Attributes["RecDateTime"].Value;
                        string value3 = xmlDocument.SelectSingleNode("//sms:SMSGroup", xmlNamespaceManager).Attributes["PostFixNumber"].Value;
                        text = string.Concat(new string[]
                        {
                            innerText,
                            "|",
                            value,
                            "|",
                            value2,
                            "|",
                            value3
                        });
                    }
                    else
                    {
                        text = "false";
                    }
                }
                else
                {
                    text = "false";
                }
            }
            catch (System.Exception)
            {
                result = text;
                return result;
            }
            result = text;
            return result;
        }
        private string GetWebResponse(string uri)
        {
            string result = "";
            SmsAccesss.httpWReq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(uri);
            SmsAccesss.httpWReq.CookieContainer = this.Cookie;
            SmsAccesss.httpWResp = (System.Net.HttpWebResponse)SmsAccesss.httpWReq.GetResponse();
            using (System.IO.StreamReader streamReader = new System.IO.StreamReader(SmsAccesss.httpWResp.GetResponseStream(), System.Text.Encoding.GetEncoding("utf-8")))
            {
                result = streamReader.ReadToEnd();
            }
            SmsAccesss.httpWResp.Close();
            return result;
        }
    }
}
