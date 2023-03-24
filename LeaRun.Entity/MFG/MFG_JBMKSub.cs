//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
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
    /// MFG_JBMKSub[MFG_JBMKSub]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.10.13 15:55</date>
    /// </author>
    /// </summary>
    [Description("MFG_JBMKSub[MFG_JBMKSub]")]
    [PrimaryKey("id")]
    public class MFG_JBMKSub : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 产能
        /// </summary>
        /// <returns></returns>
        [DisplayName("产能")]
        public string cn { get; set; }
        

        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// 安全
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全")]
        public string aq { get; set; }
        /// <summary>
        /// 特殊要求
        /// </summary>
        /// <returns></returns>
        [DisplayName("特殊要求")]
        public string tsyq { get; set; }
        /// <summary>
        /// 是否完成
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否完成")]
        public string sfwc { get; set; }
        /// <summary>
        /// 交接时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("交接时间")]
        public DateTime? rqsj { get; set; }
        /// <summary>
        /// qrrid
        /// </summary>
        /// <returns></returns>
        [DisplayName("qrrid")]
        public string qrrid { get; set; }
        /// <summary>
        /// 确认人
        /// </summary>
        /// <returns></returns>
        [DisplayName("确认人")]
        public string qrr { get; set; }
        /// <summary>
        /// 确认时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("确认时间")]
        public DateTime? qrsj { get; set; }
        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// CreateUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserId")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// ModifyUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserId")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserName")]
        public string ModifyUserName { get; set; }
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
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}