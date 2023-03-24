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
    /// PM_PlanMonth
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.03.14 09:35</date>
    /// </author>
    /// </summary>
    [Description("PM_PlanMonth")]
    [PrimaryKey("planid")]
    public class PM_PlanMonth : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// planid
        /// </summary>
        /// <returns></returns>
        [DisplayName("planid")]
        public string planid { get; set; }
        /// <summary>
        /// planname
        /// </summary>
        /// <returns></returns>
        [DisplayName("planname")]
        public string planname { get; set; }
        /// <summary>
        /// ptid
        /// </summary>
        /// <returns></returns>
        [DisplayName("ptid")]
        public string ptid { get; set; }
        /// <summary>
        /// status
        /// </summary>
        /// <returns></returns>
        [DisplayName("status")]
        public string status { get; set; }
        /// <summary>
        /// planyear
        /// </summary>
        /// <returns></returns>
        [DisplayName("planyear")]
        public string planyear { get; set; }
        /// <summary>
        /// planmonth
        /// </summary>
        /// <returns></returns>
        [DisplayName("planmonth")]
        public string planmonth { get; set; }
        /// <summary>
        /// version
        /// </summary>
        /// <returns></returns>
        [DisplayName("version")]
        public string version { get; set; }
        /// <summary>
        /// versionremark
        /// </summary>
        /// <returns></returns>
        [DisplayName("versionremark")]
        public string versionremark { get; set; }
        /// <summary>
        /// DeleteMark
        /// </summary>
        /// <returns></returns>
        [DisplayName("DeleteMark")]
        public int? DeleteMark { get; set; }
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
            this.planid = CommonHelper.GetGuid;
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
            //this.planid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}