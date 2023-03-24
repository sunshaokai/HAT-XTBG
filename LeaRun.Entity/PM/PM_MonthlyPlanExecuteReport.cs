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
    /// PM_MonthlyPlanExecutePeport
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.02.14 10:36</date>
    /// </author>
    /// </summary>
    [Description("月计划执行报表")]
    [PrimaryKey("ppid")]
    public class PM_MonthlyPlanExecuteReport : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ppid
        /// </summary>
        /// <returns></returns>
        [DisplayName("ppid")]
        public string ppid { get; set; }
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public int? id { get; set; }
        /// <summary>
        /// end_date
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划结束日期")]
        public DateTime? end_date { get; set; }
        /// <summary>
        /// percent_done
        /// </summary>
        /// <returns></returns>
        [DisplayName("完成率(%)")]
        public int? percent_done { get; set; }
        /// <summary>
        /// name
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务名称")]
        public string name { get; set; }
        /// <summary>
        /// priority
        /// </summary>
        /// <returns></returns>
        [DisplayName("priority")]
        public int? priority { get; set; }
        /// <summary>
        /// baseline_start_date
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际开始时间")]        
        public DateTime? baseline_start_date { get; set; }
        /// <summary>
        /// baseline_end_date
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际结束时间")]
        public DateTime? baseline_end_date { get; set; }
        /// <summary>
        /// parent_id
        /// </summary>
        /// <returns></returns>
        [DisplayName("parent_id")]
        public int? parent_id { get; set; }
        /// <summary>
        /// duration
        /// </summary>
        /// <returns></returns>
        [DisplayName("工期")]
        public Single? duration { get; set; }
        /// <summary>
        /// duration_unit
        /// </summary>
        /// <returns></returns>
        [DisplayName("工期单位")]
        public string duration_unit { get; set; }
        /// <summary>
        /// other_field
        /// </summary>
        /// <returns></returns>
        [DisplayName("other_field")]
        public string other_field { get; set; }
        /// <summary>
        /// pid
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划ID")]
        public string pid { get; set; }
        /// <summary>
        /// start_date
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划开始日期")]
        public DateTime? start_date { get; set; }
        /// <summary>
        /// index
        /// </summary>
        /// <returns></returns>
        [DisplayName("indexsort")]
        public int? indexsort { get; set; }
        /// <summary>
        /// warning_type
        /// </summary>
        /// <returns></returns>
        [DisplayName("预警类型")]
        public int? warning_type { get; set; }
        /// <summary>
        /// warning_days
        /// </summary>
        /// <returns></returns>
        [DisplayName("预警天数")]
        public int? warning_days { get; set; }
        /// <summary>
        /// warning_important
        /// </summary>
        /// <returns></returns>
        [DisplayName("warning_important")]
        public int? warning_important { get; set; }
        /// <summary>
        /// wbs
        /// </summary>
        /// <returns></returns>
        [DisplayName("wbs")]
        public string wbs { get; set; }
        /// <summary>
        /// zrr
        /// </summary>
        /// <returns></returns>
        [DisplayName("责任人id")]
        public string zrr { get; set; }
        /// <summary>
        /// realname
        /// </summary>
        /// <returns></returns>
        [DisplayName("责任人")]
        public string realname { get; set; }
        /// <summary>
        /// reportcontent
        /// </summary>
        /// <returns></returns>
        [DisplayName("汇报内容")]
        public string reportcontent { get; set; }
        #endregion

    
    }
}