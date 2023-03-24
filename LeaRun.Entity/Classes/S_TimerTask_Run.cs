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
    /// S_TimerTask_Run[定时任务执行记录]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.10 12:39</date>
    /// </author>
    /// </summary>
    [Description("S_TimerTask_Run[定时任务执行记录]")]
    [PrimaryKey("ID")]
    public class S_TimerTask_Run : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string ID { get; set; }
        /// <summary>
        /// 任务ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务ID")]
        public string TaskId { get; set; }
        /// <summary>
        /// 执行开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("执行开始时间")]
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 执行结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("执行结束时间")]
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 执行状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("执行状态")]
        public string RunState { get; set; }
        /// <summary>
        /// 标识
        /// </summary>
        /// <returns></returns>
        [DisplayName("标识")]
        public bool? Marks { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        /// <returns></returns>
        [DisplayName("错误信息")]
        public string ErrorInfo { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.ID = CommonHelper.GetGuid;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ID = KeyValue;
                                            }
        #endregion
    }
}