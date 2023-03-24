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
    /// OA_SalesFXXDFormDetail[OA_SalesFXXDFormDetail]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.06.04 12:58</date>
    /// </author>
    /// </summary>
    [Description("OA_SalesFXXDFormDetail[OA_SalesFXXDFormDetail]")]
    [PrimaryKey("id")]
    public class OA_SalesFXXDFormDetail : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// Salesid
        /// </summary>
        /// <returns></returns>
        [DisplayName("Salesid")]
        public string Salesid { get; set; }
        /// <summary>
        /// SalesOrd
        /// </summary>
        /// <returns></returns>
        [DisplayName("SalesOrd")]
        public string SalesOrd { get; set; }
        /// <summary>
        /// Line
        /// </summary>
        /// <returns></returns>
        [DisplayName("Line")]
        public string Line { get; set; }
        /// <summary>
        /// Descr
        /// </summary>
        /// <returns></returns>
        [DisplayName("Descr")]
        public string Descr { get; set; }
        /// <summary>
        /// YfNum
        /// </summary>
        /// <returns></returns>
        [DisplayName("YfNum")]
        public string YfNum { get; set; }
        /// <summary>
        /// ItemNum
        /// </summary>
        /// <returns></returns>
        [DisplayName("ItemNum")]
        public string ItemNum { get; set; }
        /// <summary>
        /// REFNo
        /// </summary>
        /// <returns></returns>
        [DisplayName("REFNo")]
        public string REFNo { get; set; }
        /// <summary>
        /// REFPo
        /// </summary>
        /// <returns></returns>
        [DisplayName("REFPo")]
        public string REFPo { get; set; }
        /// <summary>
        /// ExpEndDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ExpEndDate")]
        public DateTime? ExpEndDate { get; set; }
        /// <summary>
        /// Comments
        /// </summary>
        /// <returns></returns>
        [DisplayName("Comments")]
        public string Comments { get; set; }
        /// <summary>
        /// PalletNO
        /// </summary>
        /// <returns></returns>
        [DisplayName("PalletNO")]
        public int? PalletNO { get; set; }
        /// <summary>
        /// Box
        /// </summary>
        /// <returns></returns>
        [DisplayName("Box")]
        public int? Box { get; set; }
        /// <summary>
        /// Quantity
        /// </summary>
        /// <returns></returns>
        [DisplayName("Quantity")]
        public decimal? Quantity { get; set; }
        /// <summary>
        /// NetWeight
        /// </summary>
        /// <returns></returns>
        [DisplayName("NetWeight")]
        public decimal? NetWeight { get; set; }
        /// <summary>
        /// GrossWeight
        /// </summary>
        /// <returns></returns>
        [DisplayName("GrossWeight")]
        public decimal? GrossWeight { get; set; }
        /// <summary>
        /// Volume
        /// </summary>
        /// <returns></returns>
        [DisplayName("Volume")]
        public string Volume { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}