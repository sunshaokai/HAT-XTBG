using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Collections.Generic;
using System.Net;
using Common.Wechat.Service;

namespace LeaRun.Entiy
{
    /// <summary>
    /// wxHelper 的摘要说明
    /// </summary>
    public partial class wxHelper
    {
        /// <summary>
        /// 签名生成时间
        /// </summary>
        public static string dtime = "";
        /// <summary>
        /// 签名提交url地址
        /// </summary>
        public static string url = "";
        /// <summary>
        /// 生成签名的时间戳
        /// </summary>
        public static string time = "";
        /// <summary>
        /// 生成签名的随机串
        /// </summary>
        public static string randstr = "";
        /// <summary>
        /// 签名
        /// </summary>
        public static string signstr = "";
        /// <summary>
        /// appid
        /// </summary>
        private readonly static string appid = "ww538b57607894d576";
        /// <summary>
        /// secret
        /// </summary>
        private readonly static string secret = "XRj8blWCnx8QmJMlAeNGRu4LkAfphpwrejw8dn6TCuI";

        public wxHelper()
        {
            //
            // TODO: 在此处添加构造函数逻辑
            //
        }


        /// <summary>
        /// 获得accesstoken
        /// </summary>
        /// <returns></returns>
        public static string AccessToken()
        {
            return SendRequest("https://qyapi.weixin.qq.com/cgi-bin/gettoken?corpid=" + appid + "&corpsecret=" + secret, Encoding.UTF8);


        }

        /// <summary>
        /// 根据accesstoken获得ticket
        /// </summary>
        /// <returns></returns>
        public static string GetTicket()
        {
            string access_token = CropToken.AccessTokenSYS;
            string url1 = "https://qyapi.weixin.qq.com/cgi-bin/get_jsapi_ticket?access_token=" + access_token;
            string requstStr = SendRequest(url1, Encoding.UTF8);
            string file = HttpContext.Current.Server.MapPath("wendy111.txt");
            string content = requstStr;
            if (File.Exists(file) == true)
            {
                FileStream myFs = new FileStream(file, FileMode.Open);
                StreamWriter mySw = new StreamWriter(myFs);
                mySw.Write(content); mySw.Close(); myFs.Close();
            }
            else
            {
                FileStream myFs = new FileStream(file, FileMode.Create);
                StreamWriter mySw = new StreamWriter(myFs);
                mySw.Write(content); mySw.Close(); myFs.Close();
            }
            string ticket = requstStr.Substring(requstStr.IndexOf("ticket") + 9, requstStr.LastIndexOf(',') - 1 - requstStr.IndexOf("ticket") - 9);// 获得json参数没搞，懂的自己优化


            return ticket;
        }

        /// <summary>
        /// 获取jssdk所需签名
        /// </summary>
        /// <returns></returns>
        public static string GetSignature(string link, string noncestr, int timestamp)
        {

            DateTime dti = DateTime.Now;
            dtime = dti.ToString("yyyy-MM-dd HH:mm:ss");
            string ticket = GetTicket();
            time = "1510124527";
            randstr = noncestr;

            string string1 = "jsapi_ticket=" + ticket + "&noncestr=" + noncestr + "&timestamp=" + timestamp + "&url=" + link;
            url = string1;

            string signature = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(string1, "SHA1");
            return signature.ToLower(); // 生成后一定转换为小写
        }

        /// <summary>   
        /// Get方式获取url地址输出内容   
        /// </summary> /// <param name="url">url</param>   
        /// <param name="encoding">返回内容编码方式，例如：Encoding.UTF8</param>   
        public static string SendRequest(string url, Encoding encoding)
        {
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
            webRequest.Method = "GET";
            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            StreamReader sr = new StreamReader(webResponse.GetResponseStream(), encoding);
            string str = sr.ReadToEnd();
            return str;

        }



        /// <summary>
        /// 获得微信权限信息，格式：时间戳,随机数,签名
        /// </summary>
        /// <param name="link"></param>
        /// <returns></returns>
        public static string GetWXInfo(string link)
        {
            DateTime dti = DateTime.Now;
            dtime = dti.ToString("yyyy-MM-dd HH:mm:ss");
            string noncestr = dti.ToString("yyyyMMddHHmmss");
            int timestamp = 1510124527;
            string ticket = GetTicket();
            time = "1510124527";
            randstr = noncestr;
            signstr = GetSignature(link, noncestr, timestamp);
            //string file = HttpContext.Current.Server.MapPath("wendy111.txt");
            //string content =  ticket+ "====="+signstr;
            //if (File.Exists(file) == true)
            //{
            //    FileStream myFs = new FileStream(file, FileMode.Open);
            //    StreamWriter mySw = new StreamWriter(myFs);
            //    mySw.Write(content); mySw.Close(); myFs.Close();
            //}
            //else
            //{
            //    FileStream myFs = new FileStream(file, FileMode.Create);
            //    StreamWriter mySw = new StreamWriter(myFs);
            //    mySw.Write(content); mySw.Close(); myFs.Close();
            //} 
            return time + "," + randstr + "," + signstr;
        }
    }
}