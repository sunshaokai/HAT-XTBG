using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Common.Wechat.Service;
using LeaRun.Repository;
using LeaRun.Entity;
using Common.Wechat.Model;
using LeaRun.Utilities;
using LeaRun.Entity.WX.Models;

namespace LeaRun.Entiy
{
    /// <summary>
    /// 微信工具类
    /// </summary>
    public class WeiXinHelper
    {
        #region 获取关注者OpenID集合
        /// <summary>
        /// 获取关注者OpenID集合
        /// </summary>
        public static List<string> GetOpenIDs(string access_token)
        {
            List<string> result = new List<string>();


            List<string> openidList = GetOpenIDs(access_token, null);
            result.AddRange(openidList);


            while (openidList.Count > 0)
            {
                openidList = GetOpenIDs(access_token, openidList[openidList.Count - 1]);
                result.AddRange(openidList);
            }


            return result;
        }


        /// <summary>
        /// 获取关注者OpenID集合
        /// </summary>
        public static List<string> GetOpenIDs(string access_token, string next_openid)
        {
            // 设置参数
            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/user/list?access_token={0}&department_id=2&fetch_child=1&status=0", access_token);
            string returnStr = RequestUrlGet(url);
            int count = int.Parse(GetJsonValue(returnStr, "userlist"));
            if (count > 0)
            {
                string startFlg = "\"openid\":[";
                int start = returnStr.IndexOf(startFlg) + startFlg.Length;
                int end = returnStr.IndexOf("]", start);
                string openids = returnStr.Substring(start, end - start).Replace("\"", "");
                return openids.Split(',').ToList<string>();
            }
            else
            {
                return new List<string>();
            }
        }
        #endregion


        #region 获取Json字符串某节点的值
        /// <summary>
        /// 获取Json字符串某节点的值
        /// </summary>
        public static string GetJsonValue(string jsonStr, string key)
        {
            string result = string.Empty;
            if (!string.IsNullOrEmpty(jsonStr))
            {
                key = "\"" + key.Trim('"') + "\"";
                int index = jsonStr.IndexOf(key) + key.Length + 1;
                if (index > key.Length + 1)
                {
                    //先截逗号，若是最后一个，截“｝”号，取最小值
                    int end = jsonStr.IndexOf('}', index);


                    result = jsonStr.Substring(index, end - index);
                    result = result.Trim(new char[] { '"', ' ', '\'' }); //过滤引号或空格
                }
            }
            return result;
        }
        #endregion


        #region 请求Url
        #region 请求Url，不发送数据
        /// <summary>
        /// 请求Url，不发送数据
        /// </summary>
        public static string RequestUrl(string url)
        {
            return RequestUrl(url, "POST");
        }
        public static string RequestUrlGet(string url)
        {
            return RequestUrl(url, "GET");
        }
        #endregion


        #region 请求Url，不发送数据
        /// <summary>
        /// 请求Url，不发送数据
        /// </summary>
        public static string RequestUrl(string url, string method)
        {
            // 设置参数
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            CookieContainer cookieContainer = new CookieContainer();
            request.CookieContainer = cookieContainer;
            request.AllowAutoRedirect = true;
            request.Method = method;
            request.ContentType = "text/html";
            request.Headers.Add("charset", "utf-8");

            //发送请求并获取相应回应数据
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //直到request.GetResponse()程序才开始向目标网页发送Post请求
            Stream responseStream = response.GetResponseStream();
            StreamReader sr = new StreamReader(responseStream, Encoding.UTF8);
            //返回结果网页（html）代码
            string content = sr.ReadToEnd();
            return content;
        }
        #endregion


        #region 请求Url，发送数据
        /// <summary>
        /// 请求Url，发送数据
        /// </summary>
        public static string PostUrl(string url, string postData)
        {
            byte[] data = Encoding.UTF8.GetBytes(postData);


            // 设置参数
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            CookieContainer cookieContainer = new CookieContainer();
            request.CookieContainer = cookieContainer;
            request.AllowAutoRedirect = true;
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = data.Length;
            Stream outstream = request.GetRequestStream();
            outstream.Write(data, 0, data.Length);
            outstream.Close();


            //发送请求并获取相应回应数据
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //直到request.GetResponse()程序才开始向目标网页发送Post请求
            Stream instream = response.GetResponseStream();
            StreamReader sr = new StreamReader(instream, Encoding.UTF8);
            //返回结果网页（html）代码
            string content = sr.ReadToEnd();
            return content;
        }
        #endregion
        #endregion


        #region Http下载文件
        /// <summary>
        /// Http下载文件
        /// </summary>
        public static string HttpDownloadFile(string url, string path)
        {
            // 设置参数
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;


            //发送请求并获取相应回应数据
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //直到request.GetResponse()程序才开始向目标网页发送Post请求
            Stream responseStream = response.GetResponseStream();


            //创建本地文件写入流
            Stream stream = new FileStream(path, FileMode.Create);


            byte[] bArr = new byte[1024];
            int size = responseStream.Read(bArr, 0, (int)bArr.Length);
            while (size > 0)
            {
                stream.Write(bArr, 0, size);
                size = responseStream.Read(bArr, 0, (int)bArr.Length);
            }
            stream.Close();
            responseStream.Close();
            return path;
        }
        #endregion


        #region Http上传文件
        /// <summary>
        /// Http上传文件
        /// </summary>
        public static string HttpUploadFile(string url, string path)
        {
            // 设置参数
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            string endPath = System.Web.HttpContext.Current.Server.MapPath(path);
            CookieContainer cookieContainer = new CookieContainer();
            request.CookieContainer = cookieContainer;
            request.AllowAutoRedirect = true;
            request.Method = "POST";
            string boundary = DateTime.Now.Ticks.ToString("X"); // 随机分隔线
            request.ContentType = "multipart/form-data;charset=utf-8;boundary=" + boundary;
            byte[] itemBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "\r\n");
            byte[] endBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");


            int pos = path.LastIndexOf("\\");
            string fileName = path.Substring(pos + 1);


            //请求头部信息 
            StringBuilder sbHeader = new StringBuilder(string.Format("Content-Disposition:form-data;name=\"file\";filename=\"{0}\"\r\nContent-Type:application/octet-stream\r\n\r\n", fileName));
            byte[] postHeaderBytes = Encoding.UTF8.GetBytes(sbHeader.ToString());


            FileStream fs = new FileStream(endPath, FileMode.Open, FileAccess.Read);
            byte[] bArr = new byte[fs.Length];
            fs.Read(bArr, 0, bArr.Length);
            fs.Close();


            Stream postStream = request.GetRequestStream();
            postStream.Write(itemBoundaryBytes, 0, itemBoundaryBytes.Length);
            postStream.Write(postHeaderBytes, 0, postHeaderBytes.Length);
            postStream.Write(bArr, 0, bArr.Length);
            postStream.Write(endBoundaryBytes, 0, endBoundaryBytes.Length);
            postStream.Close();


            //发送请求并获取相应回应数据
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //直到request.GetResponse()程序才开始向目标网页发送Post请求
            Stream instream = response.GetResponseStream();
            StreamReader sr = new StreamReader(instream, Encoding.UTF8);
            //返回结果网页（html）代码
            string content = sr.ReadToEnd();
            return content;
        }
        #endregion


        #region  获取所有关注者的用户信息
        /// <summary>
        /// 获取所有关注者的用户信息
        /// </summary>
        /// <returns></returns>
        public static void GetUserMessageList()
        {
            //第一步获取accessToken
            string accessToken = CropToken.AccessTokenTxl;

            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/user/list_id?access_token={0}", accessToken);
            string returnStr = RequestUrlGet(url);
            Root Entity = JsonConvert.DeserializeObject<Root>(returnStr);

            for (int i = 0; i < Entity.dept_user.Count; i++)
            {
                WX_UserInfo ui = DataFactory.Database().FindEntityByWhere<WX_UserInfo>(" and userid='" + Entity.dept_user[i].userid + "'");
                if (ui.userid == "" || ui.userid == null)
                {
                    int count = DataFactory.Database().Insert<WX_UserInfo>(Entity.dept_user[i]);
                }
            }
        }
        #endregion

        /// <summary>
        /// 通讯录管理 成员管理 创建成员
        /// </summary>
        public static void PutNewUser()
        {
            String jsonStr = getUserJsonStr();

            //设置请求企业微信的凭证
            string accessToken = CropToken.AccessTokenTxl;
            //设置请求地址
            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/user/create?access_token={0}", accessToken);
            //此方法是完整的http协议请求和响应
            string response = PostUrl(url, jsonStr);
            //解析响应结果
            Root result = JsonConvert.DeserializeObject<Root>(response);
            int responseCode = result.errcode;
            string responseMsg = result.errmsg;

            //同步到WX_UserInfo表

        }


        public static String getUserJsonStr()
        {
            StringBuilder sBuilder = new StringBuilder();
            sBuilder.Append("{");
            sBuilder.Append("\"userid\": \"jax.aa\",");
            sBuilder.Append("\"name\": \"测试\",");
            sBuilder.Append("\"department\": [1],");
            sBuilder.Append("\"position\": \"333\",");
            sBuilder.Append("\"mobile\": \"13800000000\",");
            sBuilder.Append("\"email\": \"ljdflakj@herm-archer.com\",");
            sBuilder.Append("\"enable\": " + 1 + ",");
            sBuilder.Append("\"extattr\": {}");
            sBuilder.Append("}");
            return sBuilder.ToString();
        }



        #region 获取实时的打卡数据
        /// <summary>
        /// 获取实时的打卡数据
        /// </summary>
        /// <returns></returns>
        public static void GetUserCheckInDataList()
        {
            //第一步获取accessToken
            string accessToken = CropToken.AccessTokenDK;
            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/checkin/getcheckindata?access_token={0}", accessToken);

            CorpDkBase cdb = new CorpDkBase();
            cdb.opencheckindatatype = "3";
            cdb.starttime = DateTimeHelper.GetTimeStamp(Convert.ToDateTime("2023-03-01"));
            cdb.endtime = DateTimeHelper.GetTimeStamp(DateTime.Now);
            //cdb.starttime = "1575180362";
            //cdb.endtime = "1577685962";
            List<string> userli = new List<string>();
            userli.Add("20018416");
            cdb.useridlist = userli;

            string returnStr = PostUrl(url, JsonHelper.ToJson(cdb));
            Root Entity = JsonConvert.DeserializeObject<Root>(returnStr);

            for (int i = 0; i < Entity.checkindata.Count; i++)
            {
                WX_CheckInData ui = DataFactory.Database().FindEntityByWhere<WX_CheckInData>(" and checkin_time='" + Entity.checkindata[i].checkin_time + "'");
                if (ui.checkin_time == "" || ui.checkin_time == null)
                {
                    int count = DataFactory.Database().Insert<WX_CheckInData>(Entity.checkindata[i]);
                }
            }
        }
        #endregion

        #region 获取票据验证使用
        public static Ticket GetTicket()
        {
            string access_token = CropToken.AccessTokenSYS;
            string url = "https://qyapi.weixin.qq.com/cgi-bin/get_jsapi_ticket?access_token=" + access_token;
            string returnStr = RequestUrlGet(url);
            Ticket Entity = JsonConvert.DeserializeObject<Ticket>(returnStr);
            return Entity;
        }
        public static Ticket GetGDZCSYSTicket()
        {
            string access_token = CropToken.AccessTokenGDZCSYS;
            string url = "https://qyapi.weixin.qq.com/cgi-bin/get_jsapi_ticket?access_token=" + access_token;
            string returnStr = RequestUrlGet(url);
            Ticket Entity = JsonConvert.DeserializeObject<Ticket>(returnStr);
            return Entity;
        }
        #endregion

        #region 发送普通邮件到企业微信邮箱
        /// <summary>
        /// 发送普通邮件到企业微信邮箱
        /// </summary>
        public static void SendEmailQW(IList<string> mailTo, IList<string> mailCc, IList<string> mailBcc, IList<attachment> attachmentList, string mailSubject, string mailContent)
        {
            QywxEmail email = new QywxEmail();
            email.to = new EmailAddress();
            if (mailTo != null)
            {
                email.to.emails = new List<string> { };
                email.to.userids = mailTo;
            }
            else
            {
                email.to.emails = new List<string> { };
                email.to.userids = new List<string> {  };
            }
            email.cc = new EmailAddress();
            if (mailCc != null)
            {
                email.cc.emails = new List<string> { };
                email.cc.userids = mailCc;
            }
            else
            {
                email.cc.emails = new List<string> { };
                email.cc.userids = new List<string> { };
            }
            email.bcc = new EmailAddress();
            if (mailBcc != null)
            {
                email.bcc.emails = new List<string> { };
                email.bcc.userids = mailBcc;
            }
            else
            {
                email.bcc.emails = new List<string> { };
                email.bcc.userids = new List<string> {  };
            }
           
            email.subject = mailSubject;
            email.content = mailContent;
            email.attachment_list = new List<attachment>();
            if (attachmentList != null)
            {
                foreach (var attachment in attachmentList)
                {
                    attachment attachmentTemp = new attachment();
                    attachmentTemp.file_name = attachment.file_name;
                    attachmentTemp.content = DocumentToBase64Str(attachment.content);
                    email.attachment_list.Add(attachmentTemp);
                }
            }
            
            string jsonStr = JsonConvert.SerializeObject(email);

            //设置请求企业微信的凭证
            string accessToken = CropToken.AccessTokenXTXZS;
            //设置请求地址
            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/exmail/app/compose_send?access_token={0}", accessToken);
            //此方法是完整的http协议请求和响应
            //jsonStr = "{\"to\":{\"emails\":[],\"userids\":[\"20018416\"]},\"cc\":{\"emails\":[],\"userids\":[]},\"bcc\":{\"emails\":[],\"userids\":[]},\"subject\":\"【开发申请单通知】\",\"content\":\"您申请：【OA问题】ISS经理已安排人员处理。处理人：孙少凯\",\"attachment_list\":[{ \"file_name\": \"a.txt\",\"content\": \"BASE64_CONTENT\"},{ \"file_name\": \"b.txt\",\"content\": \"BASE64_CONTENT\"}]}";
            string response = PostUrl(url, jsonStr);
            //解析响应结果
            Root result = JsonConvert.DeserializeObject<Root>(response);
            int responseCode = result.errcode;
            string responseMsg = result.errmsg;
        }
        //文件全路径：fileName
        public static string DocumentToBase64Str(string fileName)
        {
            FileStream filestream = new FileStream(fileName, FileMode.Open);

            byte[] bt = new byte[filestream.Length];
            //调用read读取方法
            filestream.Read(bt, 0, bt.Length);
            string base64Str = Convert.ToBase64String(bt);
            filestream.Close();
            return base64Str;
        }

        #endregion
    }
}