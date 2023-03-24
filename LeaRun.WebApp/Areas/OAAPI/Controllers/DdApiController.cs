using LeaRun.Entity;
using LeaRun.Entiy;
using LeaRun.Utilities;
using Newtonsoft.Json.Linq;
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
    public class DdApiController : ApiController
    {
     
        [HttpPost]
        public DingDingBackEntity DingDingCallBack(string signature, string timestamp, string nonce)
        {
            //这两句代码是为了接收body体中传入的加密json串
            Request.Content.ReadAsStreamAsync().Result.Seek(0, System.IO.SeekOrigin.Begin);
            string content = Request.Content.ReadAsStringAsync().Result;
            //反序列化json串拿去加密字符串
            JToken json = JToken.Parse(content);
            string ever = json["encrypt"].ToString();
            //实例化钉钉解密类构造参数为对应的 应用中的token、appkeys、AppKey值
            DingTalkEncryptor dingTalkEncryptor = new DingTalkEncryptor("1QFqmXEwiNDNbCkl9BWBP1mVbVUgpuMVZDzMDDEKJpTo2YDcK36BOzcMt1z", "OGRNOFLf2b8QOuuZ42D57Qt2iPu03QbRMDNSa5P9UAG", "dinglqxpszfnjjslpeej");
            //定义字符串接收解密后的值
            string returnDate = dingTalkEncryptor.getDecryptMsg(signature, timestamp, nonce, ever);
            JToken jToken = JToken.Parse(returnDate);
            //取出事件类型字段
            string EventType = jToken["EventType"].ToString();
            //这里解密以后取出的这个EventType这个参数对应的就是你所要匹配的事件了具体的事件参数类型可查看钉钉的接口文档
            //https://open.dingtalk.com/document/org/event-list-1

            //将json串中的指定值取出    
            var msg = dingTalkEncryptor.getEncryptedMap("success");
            DingDingBackEntity back = new DingDingBackEntity();
            back.msg_signature = msg["msg_signature"];
            back.encrypt = msg["encrypt"];
            back.timeStamp = msg["timeStamp"];
            back.nonce = msg["nonce"];
            // string backmsg = JsonConvert.SerializeObject(msg);
            return back;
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
    
    public class DingDingBackEntity {
        public string msg_signature { get; set; }
        public string encrypt { get; set; }
        public string timeStamp { get; set; }
        public string nonce { get; set; }
    }
}
