using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Model
{
    /// <summary>
    /// 不同的应用secret需要单独获取token
    /// </summary>
    public class WechatCommonPara
    {
        /// <summary>
        /// corpid 企业Id
        /// </summary>
        public static readonly string CorpId = System.Configuration.ConfigurationManager.AppSettings["corpid"];

        /// <summary>
        /// corpsecret 管理组的凭证密钥
        /// </summary>
        public static readonly string CorpSecret = System.Configuration.ConfigurationManager.AppSettings["corpsecret"];

        /// <summary>
        /// corpsecret 管理组的凭证密钥
        /// </summary>
        public static readonly string TXLSecret = System.Configuration.ConfigurationManager.AppSettings["txlsecret"];
        /// <summary>
        /// corpsecret 管理组的凭证密钥
        /// </summary>
        public static readonly string XTXZSSecret = System.Configuration.ConfigurationManager.AppSettings["xtxzssecret"];
        /// <summary>
        /// corpsecret 管理组的凭证密钥
        /// </summary>
        public static readonly string DKSecret = System.Configuration.ConfigurationManager.AppSettings["dksecret"];

        /// <summary>
        /// corpsecret 管理组的凭证密钥
        /// </summary>
        public static readonly string SYSSecret = System.Configuration.ConfigurationManager.AppSettings["syssecret"];

        /// <summary>
        /// 固定资产扫一扫
        /// </summary>
        public static readonly string GDZCSYSSecret = System.Configuration.ConfigurationManager.AppSettings["gdzcsyssecret"];
        /// <summary>
        /// agentid 企业应用的id，整型。可在应用的设置页面查看
        /// </summary>
        public static readonly string AgentId = System.Configuration.ConfigurationManager.AppSettings["agentid"];
    }
}
