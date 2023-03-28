using LeaRun.Entity;
using LeaRun.Entiy;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace LeaRun.WebApp.Areas.OAAPI.Controllers
{
    public class WxApiController : ApiController
    {
        public static readonly string Token = "weixin";//与微信企业账号后台的Token设置保持一致，区分大小写。
        public static readonly string EncodingAESKey = "moI5yarUh5jifbeJ1xEMJf6jGJp7QL9wCDBWDsGN5pe";//与微信企业账号后台的EncodingAESKey设置保持一致，区分大小写。
        public static readonly string EncodingAESKey2 = "KJ9tvBY3taSQIbknPQV4KtiVtgK6IsXOSizhCva6SQn";//与微信企业账号后台的EncodingAESKey设置保持一致，区分大小写。
        public static readonly string CorpId = "ww30187eb9dcaca962";//与微信企业账号后台的EncodingAESKey设置保持一致，区分大小写。
        //public static readonly string EncodingAESKey = "mgVXm01xy6XNwyQiqsQk1QBfAEwT7pQp3SMHEPyrGjd";//与微信企业账号后台的EncodingAESKey设置保持一致，区分大小写。
        //public static readonly string CorpId = "wwa3834040cbb42f23";//与微信企业账号后台的EncodingAESKey设置保持一致，区分大小写。
        [HttpPost]
        [HttpGet]
        public void GetHttpResult()
        {
            //最好进行URL解码
            string msg_signature = HttpContext.Current.Request["msg_signature"] ;
            string timestamp =HttpContext.Current.Request["timestamp"];
            string nonce = HttpContext.Current.Request["nonce"];
            string echostr = HttpContext.Current.Request["echostr"];

            //messageHelp.SendText();
            //messageHelp.SendNews();
            //WeiXinHelper.GetUserMessageList();
            //WeiXinHelper.GetUserCheckInDataList();
            if (HttpContext.Current.Request.HttpMethod == "GET")
            {
                //get method - 仅在微信后台填写URL验证时触发

                WXBizMsgCrypt wxcpt = new WXBizMsgCrypt(Token, EncodingAESKey, CorpId);
                int ret = 0;
                string sEchoStr = "";
                ret = wxcpt.VerifyURL(msg_signature, timestamp, nonce, echostr, ref sEchoStr);
                if (ret == 0)
                {
                    HttpContext.Current.Response.Write(sEchoStr);
                }
                HttpContext.Current.Response.End();
            }
            else
            {
                //post method - 当有用户想公众账号发送消息时触发
                string postString = string.Empty;
                using (Stream stream = HttpContext.Current.Request.InputStream)
                {
                    Byte[] postBytes = new Byte[stream.Length];
                    stream.Read(postBytes, 0, (Int32)stream.Length);
                    postString = Encoding.UTF8.GetString(postBytes);
                    WXBizMsgCrypt wxcpt = new WXBizMsgCrypt(Token, EncodingAESKey, CorpId);
                    string sMsg = "";  // 解析之后的明文  
                    int flag = wxcpt.DecryptMsg(msg_signature, timestamp, nonce, postString, ref sMsg);
                    if (flag == 0)
                    {
                        postString = sMsg;
                    }

                    Handle(postString, wxcpt, timestamp, nonce);
                }
            }
        }
        /// <summary>
        /// 处理信息并应答
        /// </summary>
        private void Handle(string postStr, WXBizMsgCrypt wxcpt, string timestamp, string nonce)
        {
            messageHelp help = new messageHelp();
            string responseContent = help.ReturnMessage(postStr);

            string encryptResponse = "";//加密后的文字  
            string sMsg = responseContent;//加密前的文字  
            int isok = wxcpt.EncryptMsg(sMsg, timestamp, nonce, ref encryptResponse);

            HttpContext.Current.Response.ContentEncoding = Encoding.UTF8;
            HttpContext.Current.Response.Write(encryptResponse);
            //必须要加，坑啊，我日
            HttpContext.Current.Response.End();
        }

        //  创建日志
        ///-----------------------------------------------------------------------------
        /// <summary>创建错误日志 在c:\ErrorLog\</summary>
        /// <param name="message">记录信息
        /// <returns></returns>
        ///-----------------------------------------------------------------------------
        public static void WriteLogFile(string message)
        {
            string strPath;                                                  //文件的路径
            DateTime dt = DateTime.Now;
            try
            {
                strPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Log");          //winform工程\bin\目录下 创建日志文件夹 

                if (Directory.Exists(strPath) == false)                          //工程目录下 Log目录 '目录是否存在,为true则没有此目录
                {
                    Directory.CreateDirectory(strPath);                       //建立目录　Directory为目录对象
                }
                strPath = strPath + "\\" + dt.ToString("yyyy");

                if (Directory.Exists(strPath) == false)
                {
                    Directory.CreateDirectory(strPath);
                }
                strPath = strPath + "\\" + dt.Year.ToString() + "-" + dt.Month.ToString() + ".txt";

                StreamWriter FileWriter = new StreamWriter(strPath, true);        //创建日志文件
                FileWriter.WriteLine("[" + dt.ToString("yyyy-MM-dd HH:mm:ss") + "]  " + message);
                FileWriter.Close();  //关闭StreamWriter对象
            }
            catch (Exception ex)
            {
                string str = ex.Message.ToString();
            }
        }

    }
}
