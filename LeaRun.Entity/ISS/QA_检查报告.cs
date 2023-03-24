//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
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
    /// QA_检查报告[QA_检查报告]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.02.17 11:20</date>
    /// </author>
    /// </summary>
    [Description("QA_检查报告[QA_检查报告]")]
    [PrimaryKey("id")]
    public class QA_检查报告 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
         /// <summary>
        /// 人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员")]
        public string 人员 { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public string 日期 { get; set; }
             /// <summary>
        /// 产品件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("产品件码")]
        public string 产品件码 { get; set; }

                /// <summary>
        /// 类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("类型")]
        public string 类型 { get; set; }
        /// <summary>
        /// 工单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工单号")]
        public string 工单号 { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }

        #endregion


    }
}