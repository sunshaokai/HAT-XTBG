//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// 消息
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.11.20 09:49</date>
    /// </author>
    /// </summary>
    [Description("消息")]
    [PrimaryKey("MyPK")]
    public class Sys_SMS : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// MyPK
        /// </summary>
        /// <returns></returns>
        [DisplayName("MyPK")]
        public string MyPK { get; set; }
        /// <summary>
        /// 发送人(可以为空)
        /// </summary>
        /// <returns></returns>
        [DisplayName("发送人(可以为空)")]
        public string Sender { get; set; }
        /// <summary>
        /// 发送给(可以为空)
        /// </summary>
        /// <returns></returns>
        [DisplayName("发送给(可以为空)")]
        public string SendTo { get; set; }
        /// <summary>
        /// 写入时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("写入时间")]
        public string RDT { get; set; }
        /// <summary>
        /// 手机号(可以为空)
        /// </summary>
        /// <returns></returns>
        [DisplayName("手机号(可以为空)")]
        public string Mobile { get; set; }
        /// <summary>
        /// 消息状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("消息状态")]
        public int? MobileSta { get; set; }
        /// <summary>
        /// 短信信息
        /// </summary>
        /// <returns></returns>
        [DisplayName("短信信息")]
        public string MobileInfo { get; set; }
        /// <summary>
        /// Email(可以为空)
        /// </summary>
        /// <returns></returns>
        [DisplayName("Email(可以为空)")]
        public string Email { get; set; }
        /// <summary>
        /// EmaiSta消息状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("EmaiSta消息状态")]
        public int? EmaiSta { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        /// <returns></returns>
        [DisplayName("标题")]
        public string EmailTitle { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("内容")]
        public string EmailDoc { get; set; }
        /// <summary>
        /// 发送时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("发送时间")]
        public string SendDT { get; set; }
        /// <summary>
        /// 是否读取?
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否已读取?")]
        public int? IsRead { get; set; }
        /// <summary>
        /// 是否提示?
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否已提示?")]
        public int? IsAlert { get; set; }
        /// <summary>
        /// 消息标记(用于防止发送重复)
        /// </summary>
        /// <returns></returns>
        [DisplayName("消息标记(用于防止发送重复)")]
        public string MsgFlag { get; set; }
        /// <summary>
        /// 消息类型(CC抄送,ToDo待办)
        /// </summary>
        /// <returns></returns>
        [DisplayName("消息类型(CC抄送,ToDo待办)")]
        public string MsgType { get; set; }
        /// <summary>
        /// EmailSta
        /// </summary>
        /// <returns></returns>
        [DisplayName("EmailSta")]
        public int? EmailSta { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.MyPK = CommonHelper.GetGuid;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.MyPK = KeyValue;
                                            }
        #endregion
    }
}