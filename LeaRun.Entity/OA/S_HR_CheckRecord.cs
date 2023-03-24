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
    /// S_HR_CheckRecord[人事考勤表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.12 08:20</date>
    /// </author>
    /// </summary>
    [Description("S_HR_CheckRecord[人事考勤表]")]
    [PrimaryKey("ID")]
    public class S_HR_CheckRecord : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string ID { get; set; }
        /// <summary>
        /// 考勤编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("考勤编号")]
        public string CheckCode { get; set; }
        /// <summary>
        /// 考勤日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("考勤日期")]
        public string CheckDate { get; set; }
        /// <summary>
        /// 上班时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("上班时间")]
        public string StartTime { get; set; }
        /// <summary>
        /// 上班状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("上班状态")]
        public string StartState { get; set; }
        /// <summary>
        /// 下班时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("下班时间")]
        public string EndTime { get; set; }
        /// <summary>
        /// 下班状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("下班状态")]
        public string EndState { get; set; }
        /// <summary>
        /// 标识
        /// </summary>
        /// <returns></returns>
        [DisplayName("标识")]
        public bool? Marks { get; set; }
        /// <summary>
        /// 考勤地点(1老厂2新厂)
        /// </summary>
        /// <returns></returns>
        [DisplayName("考勤地点(1老厂2新厂)")]
        public string AddressId { get; set; }
        /// <summary>
        /// 门禁卡号
        /// </summary>
        /// <returns></returns>
        [DisplayName("门禁卡号")]
        public string ControlCode { get; set; }
        /// <summary>
        /// 员工ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工ID")]
        public string UserId { get; set; }
        /// <summary>
        /// StartAddress
        /// </summary>
        /// <returns></returns>
        [DisplayName("StartAddress")]
        public string StartAddress { get; set; }
        /// <summary>
        /// EndAddress
        /// </summary>
        /// <returns></returns>
        [DisplayName("EndAddress")]
        public string EndAddress { get; set; }
        /// <summary>
        /// Comments
        /// </summary>
        /// <returns></returns>
        [DisplayName("Comments")]
        public string Comments { get; set; }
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