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
    /// 流程任务表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.04.23 23:54</date>
    /// </author>
    /// </summary>
    [Description("流程任务表")]
    [PrimaryKey("FlowTaskId")]
    public class WF_Task : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 流程任务ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程任务ID")]
        public string FlowTaskId { get; set; }
        /// <summary>
        /// 流程实例ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程实例ID")]
        public string InstanceId { get; set; }
        /// <summary>
        /// 流程模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程模板ID")]
        public string FlowMainId { get; set; }
        /// <summary>
        /// 表单模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单模板ID")]
        public string FrmMainId { get; set; }
        /// <summary>
        /// 任务ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务ID")]
        public string TaskId { get; set; }
        /// <summary>
        /// 当前步骤
        /// </summary>
        /// <returns></returns>
        [DisplayName("当前步骤")]
        public string StepId { get; set; }
        /// <summary>
        /// 任务执行人
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务执行人")]
        public string ExcuteObjectId { get; set; }
        /// <summary>
        /// 任务执行人名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务执行人名称")]
        public string ExcuteObjectName { get; set; }
        /// <summary>
        /// 任务下达时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务下达时间")]
        public DateTime? TastStartTime { get; set; }
        /// <summary>
        /// 任务过期时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务过期时间")]
        public DateTime? TaskEndTime { get; set; }
        /// <summary>
        /// 前一步骤
        /// </summary>
        /// <returns></returns>
        [DisplayName("前一步骤")]
        public string BeforeStepId { get; set; }
        /// <summary>
        /// 上一步骤
        /// </summary>
        /// <returns></returns>
        [DisplayName("上一步骤")]
        public string LastStepId { get; set; }
        /// <summary>
        /// 上一步骤执行人
        /// </summary>
        /// <returns></returns>
        [DisplayName("上一步骤执行人")]
        public string LastStepUserId { get; set; }
        /// <summary>
        /// 实际执行人
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际执行人")]
        public string ExcuteUserId { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("执行时间")]
        public DateTime? ExcuteTime { get; set; }
        /// <summary>
        /// 执行结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("执行结果")]
        public int? ExcuteResult { get; set; }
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
        /// <summary>
        /// 流程标题
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程标题")]
        public string FlowTitle { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.FlowTaskId = CommonHelper.GetGuid;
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
            this.FlowTaskId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}