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
    /// task
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.02.14 10:36</date>
    /// </author>
    /// </summary>
    [Description("task")]
    [PrimaryKey("ppid")]
    public class task : BaseEntity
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
        [DisplayName("end_date")]
        public DateTime? end_date { get; set; }
        /// <summary>
        /// percent_done
        /// </summary>
        /// <returns></returns>
        [DisplayName("percent_done")]
        public int? percent_done { get; set; }
        /// <summary>
        /// name
        /// </summary>
        /// <returns></returns>
        [DisplayName("name")]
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
        [DisplayName("baseline_start_date")]
        public DateTime? baseline_start_date { get; set; }
        /// <summary>
        /// baseline_end_date
        /// </summary>
        /// <returns></returns>
        [DisplayName("baseline_end_date")]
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
        [DisplayName("duration")]
        public Single? duration { get; set; }
        /// <summary>
        /// duration_unit
        /// </summary>
        /// <returns></returns>
        [DisplayName("duration_unit")]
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
        [DisplayName("pid")]
        public int? pid { get; set; }
        /// <summary>
        /// start_date
        /// </summary>
        /// <returns></returns>
        [DisplayName("start_date")]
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
        [DisplayName("warning_type")]
        public int? warning_type { get; set; }
        /// <summary>
        /// warning_days
        /// </summary>
        /// <returns></returns>
        [DisplayName("warning_days")]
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
        [DisplayName("zrr")]
        public string zrr { get; set; }
        /// <summary>
        /// realname
        /// </summary>
        /// <returns></returns>
        [DisplayName("realname")]
        public string realname { get; set; }
        /// <summary>
        /// 节点类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("节点类型")]
        public string ptype { get; set; }
        /// <summary>
        /// 叶节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("叶节点")]
        public bool? isLeaf { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.ppid = CommonHelper.GetGuid;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ppid = KeyValue;
                                            }
        #endregion
    }
}