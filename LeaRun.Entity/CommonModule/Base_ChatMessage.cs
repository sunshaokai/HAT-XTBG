//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
    /// Base_ChatMessage[Base_ChatMessage]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.10 08:41</date>
    /// </author>
    /// </summary>
    [Description("Base_ChatMessage[Base_ChatMessage]")]
    [PrimaryKey("id")]
    public class Base_ChatMessage : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 发消息人员id
        /// </summary>
        /// <returns></returns>
        [DisplayName("发消息人员id")]
        public string fromid { get; set; }
        /// <summary>
        /// 接收消息人员id
        /// </summary>
        /// <returns></returns>
        [DisplayName("接收消息人员id")]
        public string toid { get; set; }
        /// <summary>
        /// 消息内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("消息内容")]
        public string message { get; set; }
        /// <summary>
        /// 图片路径
        /// </summary>
        /// <returns></returns>
        [DisplayName("图片路径")]
        public string imagepath { get; set; }
        /// <summary>
        /// 文件路径
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件路径")]
        public string filepath { get; set; }
        /// <summary>
        /// 消息类型1单聊2群聊
        /// </summary>
        /// <returns></returns>
        [DisplayName("消息类型1单聊2群聊")]
        public int? type { get; set; }
        /// <summary>
        /// 默认0
        /// </summary>
        /// <returns></returns>
        [DisplayName("默认0")]
        public int? groupid { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string CreateUserName { get; set; }

        /// <summary>
        /// 是否已读
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否已读")]
        public int isread { get; set; }

        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
                                            }
        #endregion
    }
}