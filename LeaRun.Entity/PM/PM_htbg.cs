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
    /// 合同变更表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.08 14:50</date>
    /// </author>
    /// </summary>
    [Description("合同变更表")]
    [PrimaryKey("bgid")]
    public class PM_htbg : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 变更ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("变更ID")]
        public string bgid { get; set; }
        /// <summary>
        /// 合同ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同ID")]
        public string ciid { get; set; }
        /// <summary>
        /// 预估变更金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("预估变更金额")]
        public decimal ygbgje { get; set; }
        /// <summary>
        /// 确认金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("确认金额")]
        public decimal qrje { get; set; }
        /// <summary>
        /// 填报日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("填报日期")]
        public DateTime? addtime { get; set; }
        /// <summary>
        /// 经办人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("经办人ID")]
        public string operateid { get; set; }
        /// <summary>
        /// 变更原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("变更原因")]
        public string reason { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remark { get; set; }
        /// <summary>
        /// 编制人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("编制人ID")]
        public string userid { get; set; }
        /// <summary>
        /// 是否审批
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否审批")]
        public bool? ismark { get; set; }
        /// <summary>
        /// 科目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("科目ID")]
        public string piid { get; set; }
        /// <summary>
        /// 删除标志
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标志")]
        public int? DeleteMark { get; set; }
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
        public int? Status { get; set; }
        public int? WorkID { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.bgid = CommonHelper.GetGuid;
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
            this.bgid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}