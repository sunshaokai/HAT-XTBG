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
    /// PM_zbjh
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.16 09:23</date>
    /// </author>
    /// </summary>
    [Description("PM_zbjh")]
    [PrimaryKey("zid")]
    public class PM_zbjh : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// zid
        /// </summary>
        /// <returns></returns>
        [DisplayName("zid")]
        public string zid { get; set; }
        /// <summary>
        /// ptid
        /// </summary>
        /// <returns></returns>
        [DisplayName("ptid")]
        public string ptid { get; set; }
        /// <summary>
        /// piid
        /// </summary>
        /// <returns></returns>
        [DisplayName("piid")]
        public string piid { get; set; }
        /// <summary>
        /// zb_time
        /// </summary>
        /// <returns></returns>
        [DisplayName("zb_time")]
        public DateTime? zb_time { get; set; }
        /// <summary>
        /// jc_time
        /// </summary>
        /// <returns></returns>
        [DisplayName("jc_time")]
        public DateTime? jc_time { get; set; }
        /// <summary>
        /// operateid
        /// </summary>
        /// <returns></returns>
        [DisplayName("operateid")]
        public string operateid { get; set; }
        /// <summary>
        /// remark
        /// </summary>
        /// <returns></returns>
        [DisplayName("remark")]
        public string remark { get; set; }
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
            this.zid = CommonHelper.GetGuid;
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
            this.zid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}