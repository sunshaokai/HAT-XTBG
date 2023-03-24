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
    /// PM_zblx
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.16 13:52</date>
    /// </author>
    /// </summary>
    [Description("PM_zblx")]
    [PrimaryKey("zbid")]
    public class PM_zblx : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// zbid
        /// </summary>
        /// <returns></returns>
        [DisplayName("zbid")]
        public string zbid { get; set; }
        /// <summary>
        /// pid
        /// </summary>
        /// <returns></returns>
        [DisplayName("ptid")]
        public string ptid { get; set; }
        /// <summary>
        /// kmid
        /// </summary>
        /// <returns></returns>
        [DisplayName("kmid")]
        public string kmid { get; set; }
        /// <summary>
        /// zbfs
        /// </summary>
        /// <returns></returns>
        [DisplayName("zbfs")]
        public string zbfs { get; set; }
        /// <summary>
        /// bdj
        /// </summary>
        /// <returns></returns>
        [DisplayName("bdj")]
        public string bdj { get; set; }
        /// <summary>
        /// qdzbdw_time
        /// </summary>
        /// <returns></returns>
        [DisplayName("qdzbdw_time")]
        public DateTime? qdzbdw_time { get; set; }
        /// <summary>
        /// zb_content
        /// </summary>
        /// <returns></returns>
        [DisplayName("zb_content")]
        public string zb_content { get; set; }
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
            this.zbid = CommonHelper.GetGuid;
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
            this.zbid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}