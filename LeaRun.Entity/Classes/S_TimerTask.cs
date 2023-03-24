//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// S_TimerTask[定时任务表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.14 14:33</date>
    /// </author>
    /// </summary>
    [Description("S_TimerTask[定时任务表]")]
    [PrimaryKey("id")]
    public class S_TimerTask : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string id { get; set; }
        /// <summary>
        /// 邮件编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("邮件编号")]
        public string TaskNumber { get; set; }
        /// <summary>
        /// 任务名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务名称")]
        public string TaskName { get; set; }
        /// <summary>
        /// 任务类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务类型")]
        public string TaskType { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("执行时间")]
        public string TaskTime { get; set; }
        /// <summary>
        /// 类名
        /// </summary>
        /// <returns></returns>
        [DisplayName("类名")]
        public string ClassName { get; set; }
        /// <summary>
        /// 方法名
        /// </summary>
        /// <returns></returns>
        [DisplayName("方法名")]
        public string MethodName { get; set; }
        /// <summary>
        /// 标识
        /// </summary>
        /// <returns></returns>
        [DisplayName("标识")]
        public bool? Marks { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务状态")]
        public string TaskState { get; set; }
        /// <summary>
        /// 通知类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("通知类型")]
        public string MessageType { get; set; }
        /// <summary>
        /// 程序集名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("程序集名称")]
        public string AssemblyName { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("生效日期")]
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// 失效日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("失效日期")]
        public DateTime? EndDate { get; set; }
        /// <summary>
        /// 提醒人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("提醒人员")]
        public string MessageUsers { get; set; }
        /// <summary>
        /// 操作
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作")]
        public string CZ { get; set; }
        /// <summary>
        /// MessageUsersName
        /// </summary>
        /// <returns></returns>
        [DisplayName("MessageUsersName")]
        public string MessageUsersName { get; set; }
        /// <summary>
        /// 超送人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("超送人员")]
        public string MessageSend { get; set; }
        /// <summary>
        /// MessageSendName
        /// </summary>
        /// <returns></returns>
        [DisplayName("MessageSendName")]
        public string MessageSendName { get; set; }
        /// <summary>
        /// 密送人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("密送人员")]
        public string MessageBccSend { get; set; }
        /// <summary>
        /// MessageBccSendName
        /// </summary>
        /// <returns></returns>
        [DisplayName("MessageBccSendName")]
        public string MessageBccSendName { get; set; }
        /// <summary>
        /// Context
        /// </summary>
        /// <returns></returns>
        [DisplayName("Context")]
        public string Context { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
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