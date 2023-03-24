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
    /// MFG_ProductInfo[MFG_ProductInfo]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.16 09:19</date>
    /// </author>
    /// </summary>
    [Description("MFG_ProductInfo[MFG_ProductInfo]")]
    [PrimaryKey("id")]
    public class MFG_ProductInfo : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public int id { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工号")]
        public string workId { get; set; }

        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工单号")]
        public string jobNum { get; set; }

        /// <summary>
        /// 工作数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作数量")]
        public int? workNum { get; set; }
        /// <summary>
        /// 刷卡日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("刷卡日期")]
        public DateTime? dateTime { get; set; }
        #endregion

    }
}