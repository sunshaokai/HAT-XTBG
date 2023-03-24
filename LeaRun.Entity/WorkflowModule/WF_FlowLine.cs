//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2015
// Software Developers @ Learun 2015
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
    /// 流程连线表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.04.19 17:17</date>
    /// </author>
    /// </summary>
    [Description("流程连线表")]
    [PrimaryKey("FlowLineId")]
    public class WF_FlowLine : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 连线ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("连线ID")]
        public string FlowLineId { get; set; }
        /// <summary>
        /// 连线编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("连线编号")]
        public string FlowLineCode { get; set; }
        /// <summary>
        /// 流程模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程模板ID")]
        public string FlowMainId { get; set; }
        /// <summary>
        /// 来源节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("来源节点")]
        public string SourceNodeId { get; set; }
        /// <summary>
        /// 转向节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("转向节点")]
        public string GoNodeId { get; set; }
        /// <summary>
        /// SQL条件类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("SQL条件类型")]
        public int? ConditionType { get; set; }
        /// <summary>
        /// SQL条件
        /// </summary>
        /// <returns></returns>
        [DisplayName("SQL条件")]
        public string ConditionString { get; set; }
        /// <summary>
        /// SQL条件Json
        /// </summary>
        /// <returns></returns>
        [DisplayName("SQL条件Json")]
        public string ConditionJson { get; set; }
        /// <summary>
        /// SQL条件值Json
        /// </summary>
        /// <returns></returns>
        [DisplayName("SQL条件值Json")]
        public string ConditionValueJson { get; set; }
        /// <summary>
        /// 发起人包含
        /// </summary>
        /// <returns></returns>
        [DisplayName("发起人包含")]
        public string CreateInclude { get; set; }
        /// <summary>
        /// 发起人不含
        /// </summary>
        /// <returns></returns>
        [DisplayName("发起人不含")]
        public string CreateWithout { get; set; }
        /// <summary>
        /// 执行人包含
        /// </summary>
        /// <returns></returns>
        [DisplayName("执行人包含")]
        public string ExcuteInclude { get; set; }
        /// <summary>
        /// 执行人不含
        /// </summary>
        /// <returns></returns>
        [DisplayName("执行人不含")]
        public string ExcuteWithout { get; set; }
        /// <summary>
        /// 自定义方法
        /// </summary>
        /// <returns></returns>
        [DisplayName("自定义方法")]
        public string UserMethod { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remark { get; set; }
        /// <summary>
        /// 有效
        /// </summary>
        /// <returns></returns>
        [DisplayName("有效")]
        public int? Enabled { get; set; }
        /// <summary>
        /// 排序码
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序码")]
        public int? SortCode { get; set; }
        /// <summary>
        /// 删除标记
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标记")]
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
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.FlowLineId = CommonHelper.GetGuid;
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
            this.FlowLineId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}