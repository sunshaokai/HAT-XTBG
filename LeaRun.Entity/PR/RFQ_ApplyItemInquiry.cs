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
    /// RFQ_ApplyItemInquiry[RFQ_ApplyItemInquiry]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.12.07 10:16</date>
    /// </author>
    /// </summary>
    [Description("RFQ_ApplyItemInquiry[RFQ_ApplyItemInquiry]")]
    [PrimaryKey("ID")]
    public class RFQ_ApplyItemInquiry : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// ParentID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ParentID")]
        public string ParentID { get; set; }
        /// <summary>
        /// Supp
        /// </summary>
        /// <returns></returns>
        [DisplayName("Supp")]
        public string Supp { get; set; }
        /// <summary>
        /// OrdNum
        /// </summary>
        /// <returns></returns>
        [DisplayName("OrdNum")]
        public string OrdNum { get; set; }
        /// <summary>
        /// Unit
        /// </summary>
        /// <returns></returns>
        [DisplayName("Unit")]
        public string Unit { get; set; }
        /// <summary>
        /// UnitPrice
        /// </summary>
        /// <returns></returns>
        [DisplayName("UnitPrice")]
        public string UnitPrice { get; set; }
        /// <summary>
        /// SumOfPrice
        /// </summary>
        /// <returns></returns>
        [DisplayName("SumOfPrice")]
        public string SumOfPrice { get; set; }
        /// <summary>
        /// TaxRate
        /// </summary>
        /// <returns></returns>
        [DisplayName("TaxRate")]
        public string TaxRate { get; set; }
        /// <summary>
        /// Taxes
        /// </summary>
        /// <returns></returns>
        [DisplayName("Taxes")]
        public string Taxes { get; set; }
        /// <summary>
        /// Total
        /// </summary>
        /// <returns></returns>
        [DisplayName("Total")]
        public string Total { get; set; }
        /// <summary>
        /// Payment
        /// </summary>
        /// <returns></returns>
        [DisplayName("Payment")]
        public string Payment { get; set; }
        /// <summary>
        /// Attachment
        /// </summary>
        /// <returns></returns>
        [DisplayName("Attachment")]
        public string Attachment { get; set; }

        /// <summary>
        /// 是否为最优
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否为最优")]
        public int IsBest { get; set; }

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