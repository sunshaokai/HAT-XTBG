using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Model
{
    /// <summary>
    /// 文本消息类
    /// </summary>
    public class CorpTemplateCardMessage : CorpMessageBase
    {
        public Template_card template_card { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int enable_id_trans { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int enable_duplicate_check { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int duplicate_check_interval { get; set; }
        public CorpTemplateCardMessage()
            : base("template_card")
        { 
        }
    }

    public class Template_card
    {
        /// <summary>
        /// 
        /// </summary>
        public string card_type { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Source source { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Main_title main_title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string task_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Select_listItem> select_list { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Submit_button submit_button { get; set; }
    }
    public class Source
    {
        /// <summary>
        /// 图片的url
        /// </summary>
        public string icon_url { get; set; }
        /// <summary>
        /// 企业微信
        /// </summary>
        public string desc { get; set; }
    }

    public class Main_title
    {
        /// <summary>
        /// 欢迎使用企业微信
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 您的好友正在邀请您加入企业微信
        /// </summary>
        public string desc { get; set; }
    }

    public class Option_listItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 选择器选项1
        /// </summary>
        public string text { get; set; }
    }

    public class Select_listItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string question_key { get; set; }
        /// <summary>
        /// 选择器标签1
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string selected_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Option_listItem> option_list { get; set; }
    }
    public class Submit_button
    {
        /// <summary>
        /// 提交
        /// </summary>
        public string text { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string key { get; set; }
    }
}
