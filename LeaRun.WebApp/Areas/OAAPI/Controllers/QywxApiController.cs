using LeaRun.Entity;
using LeaRun.Entiy;
using LeaRun.Repository;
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
using System.Xml;

namespace LeaRun.WebApp.Areas.OAAPI.Controllers
{
    public class QywxApiController : ApiController
    {
        public static readonly string Token = "weixin";//与微信企业账号后台的Token设置保持一致，区分大小写。
        public static readonly string EncodingAESKey = "KJ9tvBY3taSQIbknPQV4KtiVtgK6IsXOSizhCva6SQn";//与微信企业账号后台的EncodingAESKey设置保持一致，区分大小写。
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
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(sMsg);

                    /*
                   <xml>
    <ToUserName>
        <![CDATA[ww30187eb9dcaca962]]>
    </ToUserName>
    <FromUserName>
        <![CDATA[20018416]]>
    </FromUserName>
    <MsgType>
        <![CDATA[event]]>
    </MsgType>
    <Event>
        <![CDATA[template_card_event]]>
    </Event>
    <CreateTime>1684130664</CreateTime>
    <AgentID>1000038</AgentID>
    <EventKey>
        <![CDATA[key]]>
    </EventKey>
    <TaskId>
        <![CDATA[83230]]>
    </TaskId>
    <CardType>
        <![CDATA[multiple_interaction]]>
    </CardType>
    <SelectedItems>
        <SelectedItem>
            <QuestionKey>
                <![CDATA[selectItem1]]>
            </QuestionKey>
            <OptionIds>
                <OptionId>
                    <![CDATA[1-4995]]>
                </OptionId>
            </OptionIds>
        </SelectedItem>
        <SelectedItem>
            <QuestionKey>
                <![CDATA[selectItem2]]>
            </QuestionKey>
            <OptionIds>
                <OptionId>
                    <![CDATA[2023/5/13]]>
                </OptionId>
            </OptionIds>
        </SelectedItem>
    </SelectedItems>
    <ResponseCode>
        <![CDATA[4Ul6nTPoz2PZJWpxfwfyJ_edwB3wdRVnuKLVsRpUFAs]]>
    </ResponseCode>
</xml>undefined</br>
                     */

                    //XmlNode Content = doc.SelectSingleNode("/xml/SelectedItems/SelectedItem/OptionIds/OptionId");

                    XmlNodeList topM = doc.SelectNodes("/xml/SelectedItems");
                    string opt1 = "",opt2="";
                    foreach (XmlElement element in topM)
                    {
                        opt1 = element.GetElementsByTagName("OptionId")[0].InnerText;
                        opt2 = element.GetElementsByTagName("OptionId")[1].InnerText;
                    }
                    //输出获取到的内容
                    //messageHelp.SendTextXTXZS(postString+"</br>" + opt1+"</br>"+ opt2, "20018416");
                    UpdateBirthDayInfo(opt1,opt2);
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

        public void UpdateBirthDayInfo(string KeyValue, string mtrq)
        {
            string st = "行政食堂";
            string wcxz = "中餐";
            switch (Convert.ToInt32(KeyValue.Split('-')[0]))
            {
                case 1:
                    st = "行政食堂";
                    wcxz = "中餐";
                    break;
                case 2:
                    st = "行政食堂";
                    wcxz = "晚餐";
                    break;
                case 3:
                    st = "综合食堂";
                    wcxz = "中餐";
                    break;
                case 4:
                    st = "综合食堂";
                    wcxz = "晚餐";
                    break;
                case 5:
                    st = "河西食堂";
                    wcxz = "中餐";
                    break;
                case 6:
                    st = "河西食堂";
                    wcxz = "晚餐";
                    break;
                case 7:
                    st = "放弃";
                    wcxz = "放弃";
                    break;
                default:
                    break;
            }
            string updateSql = string.Format("update Base_User_BirthDayInfo set st='{0}', wcxz='{1}',mtrq='{3}' where userid='{2}' and nf=year(getdate())", st, wcxz, KeyValue.Split('-')[1],mtrq);

            DataFactory.Database().ExecuteBySql(new System.Text.StringBuilder(updateSql));
            Base_User entity = DataFactory.Database().FindEntity<Base_User>(KeyValue.Split('-')[1]);
            if (Convert.ToInt32(KeyValue.Split('-')[0]) == 7)
            {
                messageHelp.SendTextXTXZS("尊敬的" + entity.RealName + "您好，您为了不增加食堂工作人员的压力，选择了放弃该福利，感谢您为公司做出的贡献，再次祝您生日快乐！", "20018416");
            }
            else
            {
                DateTime dt = Convert.ToDateTime(mtrq);
                //messageHelp.SendTextXTXZS("尊敬的" + entity.RealName + "您好，您已成功预定【" + DateTime.Now.Year + "年" + entity.IdentityCardNumber.Substring(10, 2) + "月" + entity.IdentityCardNumber.Substring(12, 2) + "日" + st + "-" + wcxz + "】,您在该食堂就餐的时候出示您的此信息即可享用！", "20018416");
                messageHelp.SendTextXTXZS("尊敬的" + entity.RealName + "您好，您已成功预定【" + dt.Year + "年" + dt.Month + "月" + dt.Day + "日" + st + "-" + wcxz + "】,您在该食堂就餐的时候出示您的此信息即可享用！", "20018416");
            }
        }
    }
}
