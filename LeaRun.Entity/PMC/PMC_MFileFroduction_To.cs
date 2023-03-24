//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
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
    /// PMC_MFileFroduction_To[PMC_MFileFroduction_To]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.09.11 11:11</date>
    /// </author>
    /// </summary>
    [Description("PMC_MFileFroduction_To[PMC_MFileFroduction_To]")]
    [PrimaryKey("id")]
    public class PMC_MFileFroduction_To : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string id { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// 事项号
        /// </summary>
        /// <returns></returns>
        [DisplayName("事项号")]
        public string Matter { get; set; }
        /// <summary>
        /// 前置号
        /// </summary>
        /// <returns></returns>
        [DisplayName("前置号")]
        public string Preposition { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("内容")]
        public string Contont { get; set; }
        /// <summary>
        /// 责任部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("责任部门")]
        public string Responsibledepartment { get; set; }
        /// <summary>
        /// 责任人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("责任人员")]
        public string ResponsiblePerson { get; set; }
        /// <summary>
        /// 审批部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批部门")]
        public string ApprovalDepartment { get; set; }
        /// <summary>
        /// 审批人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批人员")]
        public string ApprovalPerson { get; set; }
        /// <summary>
        /// 灯色
        /// </summary>
        /// <returns></returns>
        [DisplayName("灯色")]
        public string LampColor { get; set; }
        /// <summary>
        /// 原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("原因")]
        public string Reason { get; set; }
        /// <summary>
        /// 文件上传
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件上传")]
        public string uploadify { get; set; }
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
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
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