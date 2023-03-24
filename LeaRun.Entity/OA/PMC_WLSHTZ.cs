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
    /// PMC_WLSHTZ
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    [Description("PMC_WLSHTZ")]
    [PrimaryKey("id")]
    public class PMC_WLSHTZ : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public string 日期 { get; set; }
        /// <summary>
        /// 供应商
        /// </summary>
        /// <returns></returns>
        [DisplayName("供应商")]
        public string 供应商 { get; set; }
        /// <summary>
        /// 件号
        /// </summary>
        /// <returns></returns>
        [DisplayName("件号")]
        public string 件号 { get; set; }
        /// <summary>
        /// 采购订单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("采购订单号")]
        public string 采购订单号 { get; set; }
        /// <summary>
        /// 来料数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("来料数量")]
        public string 来料数量 { get; set; }
        /// <summary>
        /// 汉捷批号
        /// </summary>
        /// <returns></returns>
        [DisplayName("汉捷批号")]
        public string 汉捷批号 { get; set; }
        /// <summary>
        /// 炉批号
        /// </summary>
        /// <returns></returns>
        [DisplayName("炉批号")]
        public string 炉批号 { get; set; }
        /// <summary>
        /// 送检日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("送检日期")]
        public string 送检日期 { get; set; }
        /// <summary>
        /// NGY
        /// </summary>
        /// <returns></returns>
        [DisplayName("NGY")]
        public string NGY { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string 状态 { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }


        /// <summary>
        /// 规格
        /// </summary>
        /// <returns></returns>
        [DisplayName("规格")]
        public string 规格 { get; set; }

        /// <summary>
        /// 型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("型号")]
        public string 型号 { get; set; }

        /// <summary>
        /// 品名
        /// </summary>
        /// <returns></returns>
        [DisplayName("品名")]
        public string 品名 { get; set; }

        #endregion

    }
}