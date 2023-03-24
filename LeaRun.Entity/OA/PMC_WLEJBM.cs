//====//=====================================================================================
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
    /// PMC_WLEJBM
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    [Description("PMC_WLEJBM")]
    [PrimaryKey("id")]
    public class PMC_WLEJBM : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }

        /// <summary>
        /// 领用部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("领用部门")]
        public string 领用部门 { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("数量")]
        public string 数量 { get; set; }
        /// <summary>
        /// 工单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工单号")]
        public string 工单号 { get; set; }
        /// <summary>
        /// 二备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("二备注")]
        public string 二备注 { get; set; }
        /// <summary>
        /// 二件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("二件码")]
        public string 二件码 { get; set; }
        /// <summary>
        /// bid
        /// </summary>
        /// <returns></returns>
        [DisplayName("bid")]
        public string bid { get; set; }

        #endregion

    }
}