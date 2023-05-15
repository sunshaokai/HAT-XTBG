using System;
using System.Web;
using System.Xml;
using Common.Wechat.Model;
using Common.Wechat.Service;
using System.IO;
using System.Collections.Generic;
using LeaRun.Repository;
using HAWebMvc.Util;
using System.Data;
using LeaRun.Utilities;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Web.Mvc;

namespace LeaRun.Entity
{
    /// <summary>
    /// 分组信息
    /// </summary>
    public class GroupJson
    {
        /// <summary>
        /// 分组id，由微信分配
        /// </summary>
        public int id { get; set; }

        /// <summary>
        /// 分组名字，UTF8编码
        /// </summary>
        public string name { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class WxModel
    {
        public string msg_signature { get; set; }
        public string timestamp { get; set; }
        public string nonce { get; set; }
        public string echostr { get; set; }
    }
    /// <summary>
    /// 接受/发送消息帮助类
    /// </summary>
    public class messageHelp
    {
        #region 被动响应消息
        //返回消息
        public string ReturnMessage(string postStr)
        {
            string responseContent = "";
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.Load(new System.IO.MemoryStream(System.Text.Encoding.GetEncoding("GB2312").GetBytes(postStr)));
            XmlNode MsgType = xmldoc.SelectSingleNode("/xml/MsgType");
            if (MsgType != null)
            {
                switch (MsgType.InnerText)
                {
                    case "event":
                        responseContent = EventHandle(xmldoc);//事件处理
                        break;
                    case "text":
                        responseContent = TextHandle(xmldoc);//接受文本消息处理
                        break;
                    default:
                        break;
                }
            }
            return responseContent;
        }
        //事件
        public string EventHandle(XmlDocument xmldoc)
        {
            string responseContent = "";
            XmlNode Event = xmldoc.SelectSingleNode("/xml/Event");
            XmlNode EventKey = xmldoc.SelectSingleNode("/xml/EventKey");
            XmlNode ToUserName = xmldoc.SelectSingleNode("/xml/ToUserName");
            XmlNode FromUserName = xmldoc.SelectSingleNode("/xml/FromUserName");
            if (Event != null)
            {
                //菜单单击事件
                if (Event.InnerText.Equals("click"))
                {
                    if (EventKey.InnerText.Equals("click_one"))//click_one
                    {
                        responseContent = string.Format(ReplyType.Message_Text,
                            FromUserName.InnerText,
                            ToUserName.InnerText,
                            DateTime.Now.Ticks,
                            "你点击的是click_one");
                    }
                    else if (EventKey.InnerText.Equals("click_two"))//click_two
                    {
                        responseContent = string.Format(ReplyType.Message_News_Main,
                            FromUserName.InnerText,
                            ToUserName.InnerText,
                            DateTime.Now.Ticks,
                            "2",
                             string.Format(ReplyType.Message_News_Item, "销售图表", "",
                             "http://www.soso.com/orderPlace.jpg",
                             "http://xtbg.herm-archer.com/CommonModule/DeskTop/ChartsIndex") +
                             string.Format(ReplyType.Message_News_Item, "点击查看", "",
                             "http://www.soso.com/orderManage.jpg",
                             "http://xtbg.herm-archer.com/CommonModule/DeskTop/ChartsIndex"));
                    }
                    else if (EventKey.InnerText.Equals("click_three"))//click_three
                    {
                        responseContent = string.Format(ReplyType.Message_News_Main,
                            FromUserName.InnerText,
                            ToUserName.InnerText,
                            DateTime.Now.Ticks,
                            "1",
                             string.Format(ReplyType.Message_News_Item, "标题", "摘要",
                             "http://www.soso.com/jieshao.jpg",
                             "http://www.soso.com/"));
                    }
                }
            }
            return responseContent;
        }
        //接受文本消息
        public string TextHandle(XmlDocument xmldoc)
        {
            string responseContent = "";
            XmlNode ToUserName = xmldoc.SelectSingleNode("/xml/ToUserName");
            XmlNode FromUserName = xmldoc.SelectSingleNode("/xml/FromUserName");
            XmlNode Content = xmldoc.SelectSingleNode("/xml/Content");
            if (Content != null)
            {
                responseContent = string.Format(ReplyType.Message_Text,
                    FromUserName.InnerText,
                    ToUserName.InnerText,
                    DateTime.Now.Ticks,
                    "欢迎使用微信公共账号，您输入的内容为：" + Content.InnerText + "\r\n<a href=\"http://www.baidu.com\">点击进入</a>");
            }
            return responseContent;
        }
        #endregion

        #region 主动发送消息
        public static void SendText()
        {
            List<Sys_SMS> messageList = DataFactory.Database().FindListBySql<Sys_SMS>("select * from sys_sms where emailsta='0'");
            if (messageList.Count > 0)
            {
                List<string> emails = new List<string>();
                int count = messageList.Count - 1;
                for (int i = 0; i < messageList.Count; i++)
                {
                    List<string> emailsNew = new List<string>();
                    if (messageList[i].EmailDoc.Contains("table"))
                    {
                        messageHelp.SendNews(messageList[i].EmailTitle, "请查看", messageList[i].EmailDoc, messageList[i].SendTo);
                    }
                    else
                    {
                        //发送文字消息
                        CorpTextMessage ctx = new CorpTextMessage
                        {
                            touser = messageList[i].SendTo,
                            toparty = "",
                            totag = "",
                            text = new Text { content = messageList[i].EmailDoc },
                            safe = 0
                        };
                        ICropMessage cm = new CropMessage();
                        CommonResult result = cm.SendMessage(ctx);
                    }
                    Base_User entity = DataFactory.Database().FindEntityByWhere<Base_User>(" and account = '" + messageList[i].SendTo + "'");

                    if (entity.Email != null && entity.Email != "")
                    {
                        emails.Add(entity.Email);
                        emailsNew.Add(entity.Email);
                    }
                    if (i == count)
                    {
                        for (int k = 0; k < emails.Count - 1; k++)
                        {
                            string deststring = emails[k];
                            for (int j = k + 1; j < emails.Count; j++)
                            {
                                if (deststring.CompareTo(emails[j]) == 0)
                                {
                                    emails.RemoveAt(j);
                                    j--;
                                    continue;
                                }
                            }
                        }
                        if (messageList[i].EmailTitle.Contains("流转异常"))
                        {
                            string insql = string.Format(@" insert into Sys_邮件通用审批 values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}')", messageList[i].MyPK, null, null, " HI,Team 请查看<br/>" + messageList[i].EmailDoc + "<br/>处罚建议：口头警告1次，并处罚：10元/次。", "流转异常原因", null, null, null, null, null, null, null, null, null, "0", "20225", "20472", "10003", DateTime.Now.ToString("yyyy-MM-dd"));
                            DataFactory.Database().FindTableBySql(insql);
  EmailUtil.SendSmtpEmailThread(emails, new string[] { "Juana.Xu@herm-archer.com", }, new string[] { "kyle.sun@herm-archer.com" }, null, messageList[i].EmailTitle, messageList[i].EmailDoc);
                        }
                      
                    }
                    if (messageList[i].EmailTitle.Contains("流转异常"))
                    {
                    }
                    else
                    {
                        EmailUtil.SendSmtpEmailThread(emailsNew, null, new string[] { "kyle.sun@herm-archer.com" }, null, messageList[i].EmailTitle, messageList[i].EmailDoc);
                    }
                    messageList[i].EmailSta = 1;
                    DataFactory.Database().Update(messageList[i]);
                }
            }
        }
        //发送已存在图文素材的图文消息
        public static void SendNews(string title, string digest, string content, string to)
        {
            List<MpNewsArticle> li = new List<MpNewsArticle>();
            MpNewsArticle mna = new MpNewsArticle();
            mna.content = content;
            mna.author = "系统管理员";
            mna.title = title;
            mna.show_cover_pic = "1";
            mna.digest = digest;
            mna.thumb_media_id = "2SxWJNo_g0VROuazsBtpLsP--pL3gmiAjph9Cr7DZauZ5Rh7a-H7fBjcbF7LLh_bo";
            li.Add(mna);
            MpNews mn = new MpNews();
            mn.articles = li;
            CorpMpnewsMessage ctx = new CorpMpnewsMessage
            {
                touser = to,
                toparty = "",
                totag = "",
                mpnews = mn,
                safe = 1
            };

            ICropMessage cm = new CropMessage();
            CommonResult result = cm.SendMessage(ctx);
        }
        public static void SendNewsCP(string title, string description, string picurl, string url, string to)
        {
            List<NewsArticle> li = new List<NewsArticle>();
            NewsArticle mna = new NewsArticle();
            mna.title = title;
            mna.description = description;
            mna.picurl = picurl;
            mna.url = url;
            li.Add(mna);
            News mn = new News();
            mn.articles = li;
            CorpNewsMessage ctx = new CorpNewsMessage
            {
                touser = to,
                toparty = "",
                totag = "",
                news = mn,
                safe = 0
            };

            ICropMessage cm = new CropMessage();
            CommonResult result = cm.SendMessage(ctx);
        }
        public static void SendTextXTXZS(string content, string to, string userid, string username)
        {
            
            List<Select_listItem> list = new List<Select_listItem>();
            Select_listItem sl = new Select_listItem();
            sl.question_key = "selectItem1";
            sl.title = "公司为您准备了一份面条请选择在哪个食堂享用:";
            sl.selected_id = "selection_id1";
            sl.option_list = new List<Option_listItem>();
            Option_listItem oli1 = new Option_listItem();
            oli1.id = "1-"+ userid;
            oli1.text = "行政食堂中餐";
            Option_listItem oli2 = new Option_listItem();
            oli2.id = "2-" + userid;
            oli2.text = "行政食堂晚餐";
            Option_listItem oli3 = new Option_listItem();
            oli3.id = "3-" + userid;
            oli3.text = "综合食堂中餐";
            Option_listItem oli4 = new Option_listItem();
            oli4.id = "4-" + userid;
            oli4.text = "综合食堂晚餐";
            Option_listItem oli5 = new Option_listItem();
            oli5.id = "5-" + userid;
            oli5.text = "河西食堂中餐";
            Option_listItem oli6 = new Option_listItem();
            oli6.id = "6-" + userid;
            oli6.text = "河西食堂晚餐";
            Option_listItem oli7 = new Option_listItem();
            oli7.id = "7-" + userid;
            oli7.text = "放弃福利";
            sl.option_list.Add(oli1);
            sl.option_list.Add(oli2);
            sl.option_list.Add(oli3);
            sl.option_list.Add(oli4);
            sl.option_list.Add(oli5);
            sl.option_list.Add(oli6);
            sl.option_list.Add(oli7);
            list.Add(sl);

            int d = 7;
            Select_listItem s2 = new Select_listItem();
            s2.question_key = "selectItem2";
            s2.title = "选择就餐日期:("+ DateTime.Now.AddDays(d + 3).ToString("MM/dd") + "前不提交视为放弃该福利)";
            s2.selected_id = "selection_id2";
            s2.option_list = new List<Option_listItem>();
            Option_listItem oli21 = new Option_listItem();
            oli21.id = DateTime.Now.AddDays(d - 3).ToShortDateString();
            oli21.text = DateTime.Now.AddDays(d - 3).ToShortDateString();
            Option_listItem oli22 = new Option_listItem();
            oli22.id = DateTime.Now.AddDays(d - 2).ToShortDateString();
            oli22.text = DateTime.Now.AddDays(d - 2).ToShortDateString();
            Option_listItem oli23 = new Option_listItem();
            oli23.id = DateTime.Now.AddDays(d - 1).ToShortDateString();
            oli23.text = DateTime.Now.AddDays(d - 1).ToShortDateString();
            Option_listItem oli24 = new Option_listItem();
            oli24.id = DateTime.Now.AddDays(d).ToShortDateString();
            oli24.text = DateTime.Now.AddDays(d).ToShortDateString();
            Option_listItem oli25 = new Option_listItem();
            oli25.id = DateTime.Now.AddDays(d+1).ToShortDateString();
            oli25.text = DateTime.Now.AddDays(d+1).ToShortDateString();
            Option_listItem oli26 = new Option_listItem();
            oli26.id = DateTime.Now.AddDays(d + 2).ToShortDateString();
            oli26.text = DateTime.Now.AddDays(d + 2).ToShortDateString();
            Option_listItem oli27 = new Option_listItem();
            oli27.id = DateTime.Now.AddDays(d + 3).ToShortDateString();
            oli27.text = DateTime.Now.AddDays(d + 3).ToShortDateString();
            s2.option_list.Add(oli21);
            s2.option_list.Add(oli22);
            s2.option_list.Add(oli23);
            s2.option_list.Add(oli24);
            s2.option_list.Add(oli25);
            s2.option_list.Add(oli26);
            s2.option_list.Add(oli27);
            list.Add(s2);
            RandomHelper rh = new RandomHelper();
            //发送文字消息
            CorpTemplateCardMessage ctx = new CorpTemplateCardMessage
            {
                agentid = "1000038",
                touser = to,
                toparty = "",
                totag = "",
                template_card = new Template_card {
                    card_type = "multiple_interaction",
                    source = new Source { icon_url = "", desc = "生日祝福" },
                    main_title = new Main_title { title = "尊敬的"+ username + "您好", desc = content },
                    task_id = rh.GetRandomInt(0, 100000).ToString(),
                    select_list = list,
                    submit_button = new Submit_button { text="提交", key="key"}
                },
                enable_id_trans = 0,
                enable_duplicate_check = 0,
                duplicate_check_interval = 1800
            };
            ICropMessage cm = new CropMessage();
            CommonResult result = cm.SendMessageXTXZS(ctx);
        }

        public static void SendTextXTXZS(string content, string to)
        {
            //发送文字消息
            CorpTextMessage ctx = new CorpTextMessage
            {
                agentid = "1000038",
                touser = to,
                toparty = "",
                totag = "",
                text = new Text { content = content },
                safe = 0
            };
            ICropMessage cm = new CropMessage();
            CommonResult result = cm.SendMessageXTXZS(ctx);

        }
        #endregion
        //写入日志
        public void WriteLog(string text)
        {
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath(".") + "\\log.txt", true);
            sw.WriteLine(text);
            sw.Close();//写入
        }
    }

    //回复类型
    public class ReplyType
    {
        /// <summary>
        /// 普通文本消息
        /// </summary>
        public static string Message_Text
        {
            get { return @"<xml>
                            <ToUserName><![CDATA[{0}]]></ToUserName>
                            <FromUserName><![CDATA[{1}]]></FromUserName>
                            <CreateTime>{2}</CreateTime>
                            <MsgType><![CDATA[text]]></MsgType>
                            <Content><![CDATA[{3}]]></Content>
                            </xml>"; }
        }
        /// <summary>
        /// 图文消息主体
        /// </summary>
        public static string Message_News_Main
        {
            get
            {
                return @"<xml>
                            <ToUserName><![CDATA[{0}]]></ToUserName>
                            <FromUserName><![CDATA[{1}]]></FromUserName>
                            <CreateTime>{2}</CreateTime>
                            <MsgType><![CDATA[news]]></MsgType>
                            <ArticleCount>{3}</ArticleCount>
                            <Articles>
                            {4}
                            </Articles>
                            </xml> ";
            }
        }
        /// <summary>
        /// 图文消息项
        /// </summary>
        public static string Message_News_Item
        {
            get
            {
                return @"<item>
                            <Title><![CDATA[{0}]]></Title> 
                            <Description><![CDATA[{1}]]></Description>
                            <PicUrl><![CDATA[{2}]]></PicUrl>
                            <Url><![CDATA[{3}]]></Url>
                            </item>";
            }
        }
    }

    public class Extattr
    {
        /// <summary>
        /// 
        /// </summary>
        public List<string> attrs { get; set; }
    }

    public class UserlistItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string userid { get; set; }
        /// <summary>
        /// kyle.Sun（孙少凯）
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<int> department { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string position { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gender { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string email { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string avatar { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int enable { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int isleader { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Extattr extattr { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int hide_mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string english_name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string telephone { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<int> order { get; set; }
    }

    public class Root
    {
        /// <summary>
        /// 
        /// </summary>
        public int errcode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string errmsg { get; set; }
        //
        public List<WX_CheckInData> checkindata { get; set; }
        //用户数据
        public List<WX_UserInfo> dept_user { get; set; }
    }


    public class Ticket
    {
        public string errcode { get; set; }
        public string errmsg { get; set; }
        public string ticket { get; set; }
        public string expires { get; set; }
    }


}
