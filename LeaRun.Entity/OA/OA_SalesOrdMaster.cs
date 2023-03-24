//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// OA_SalesOrdMaster[OA_SalesOrdMaster]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.22 14:31</date>
    /// </author>
    /// </summary>
    [Description("OA_SalesOrdMaster[OA_SalesOrdMaster]")]
    [PrimaryKey("id")]
    public class OA_SalesOrdMaster : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public string RowNum { get; set; }
        /// <summary>
        /// SalesOrd
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public string SalesOrd { get; set; }
        /// <summary>
        /// Line
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public string Line { get; set; }
        /// <summary>
        /// ShipTo
        /// </summary>
        /// <returns></returns>
        [DisplayName("ShipTo")]
        public string ShipTo { get; set; }
        /// <summary>
        /// ItemNum
        /// </summary>
        /// <returns></returns>
        [DisplayName("ItemNum")]
        public string ItemNum { get; set; }
        /// <summary>
        /// Descr
        /// </summary>
        /// <returns></returns>
        [DisplayName("Descr")]
        public string Descr { get; set; }
        /// <summary>
        /// UM
        /// </summary>
        /// <returns></returns>
        [DisplayName("UM")]
        public string UM { get; set; }
        /// <summary>
        /// QtyOrded
        /// </summary>
        /// <returns></returns>
        [DisplayName("QtyOrded")]
        public string QtyOrded { get; set; }
        /// <summary>
        /// QtyShipped
        /// </summary>
        /// <returns></returns>
        [DisplayName("QtyShipped")]
        public string QtyShipped { get; set; }
        /// <summary>
        /// QtyWf
        /// </summary>
        /// <returns></returns>
        [DisplayName("QtyWf")]
        public string QtyWf { get; set; }
        /// <summary>
        /// StockNum
        /// </summary>
        /// <returns></returns>
        [DisplayName("StockNum")]
        public string StockNum { get; set; }
        /// <summary>
        /// Comments
        /// </summary>
        /// <returns></returns>
        [DisplayName("Comments")]
        public string Comments { get; set; }
        /// <summary>
        /// OrdDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("OrdDate")]
        public DateTime? OrdDate { get; set; }
        /// <summary>
        /// OrdDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("OrdDate")]
        public DateTime? DueDate { get; set; }
        /// <summary>
        /// ExpEndDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ExpEndDate")]
        public DateTime? ExpEndDate { get; set; }
        /// <summary>
        /// YfNum
        /// </summary>
        /// <returns></returns>
        [DisplayName("YfNum")]
        public string YfNum { get; set; }

        /// <summary>
        /// isClose
        /// </summary>
        /// <returns></returns>
        [DisplayName("isClose")]
        public string isClose { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
        }
        #endregion
    }
}