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
    /// PM_CostAnalysisReport
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.02.14 10:36</date>
    /// </author>
    /// </summary>
    [Description("总计划执行报表")]
    public class PM_CostAnalysisReport : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ppid
        /// </summary>
        /// <returns></returns>
        [DisplayName("piid")]
        public string piid { get; set; }
        /// <summary>
        /// piname
        /// </summary>
        /// <returns></returns>
        [DisplayName("piname")]
        public string piname { get; set; }
        /// <summary>
        /// pibudget
        /// </summary>
        /// <returns></returns>
        [DisplayName("pibudget")]
        public decimal pibudget { get; set; }
        /// <summary>
        /// ht
        /// </summary>
        /// <returns></returns>
        [DisplayName("ht")]
        public decimal ht { get; set; }
        /// <summary>
        /// bg
        /// </summary>
        /// <returns></returns>
        [DisplayName("bg")]
        public decimal bg { get; set; }
        /// <summary>
        /// js
        /// </summary>
        /// <returns></returns>
        [DisplayName("js")]
        public decimal js { get; set; }
        /// <summary>
        /// js
        /// </summary>
        /// <returns></returns>
        [DisplayName("sj")]
        public decimal sj { get; set; }
        /// <summary>
        /// fk
        /// </summary>
        /// <returns></returns>
        [DisplayName("fk")]
        public decimal fk { get; set; }
        /// <summary>
        /// sq
        /// </summary>
        /// <returns></returns>
        [DisplayName("sq")]
        public decimal sq { get; set; }
        /// <summary>
        /// zf
        /// </summary>
        /// <returns></returns>
        [DisplayName("支付金额")]
        public decimal zf { get; set; }
        /// <summary>
        /// 合同变更后成本
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同变更后成本")]
        public decimal ht_bg { get; set; }
        /// <summary>
        /// 合同变更后成本
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本超预算")]
        public decimal ht_bg_pibudget { get; set; }
        /// <summary>
        /// 合同变更后成本
        /// </summary>
        /// <returns></returns>
        [DisplayName("结算超预算")]
        public decimal js_pibudget { get; set; }
        /// <summary>
        /// picode
        /// </summary>
        /// <returns></returns>
        [DisplayName("picode")]
        public string picode { get; set; }
        /// <summary>
        /// isroot
        /// </summary>
        /// <returns></returns>
        [DisplayName("isroot")]
        public string isroot { get; set; }

        /// <summary>
        /// 层级
        /// </summary>
        /// <returns></returns>
        [DisplayName("层级")]
        public int? level { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序")]
        public int? orderid { get; set; }
        /// <summary>
        /// 叶节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("叶节点")]
        public bool? isLeaf { get; set; }
        /// <summary>
        /// 父节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("父节点")]
        public string parentid { get; set; }

        #endregion

    
    }
}