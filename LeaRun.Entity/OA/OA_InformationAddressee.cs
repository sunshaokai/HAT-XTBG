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
    /// OA_InformationAddressee[OA_InformationAddressee]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.14 15:40</date>
    /// </author>
    /// </summary>
    [Description("OA_InformationAddressee[OA_InformationAddressee]")]
    [PrimaryKey("InformationAddresseeId")]
    public class OA_InformationAddressee : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// InformationAddresseeId
        /// </summary>
        /// <returns></returns>
        [DisplayName("InformationAddresseeId")]
        public string InformationAddresseeId { get; set; }
        /// <summary>
        /// InformationId
        /// </summary>
        /// <returns></returns>
        [DisplayName("InformationId")]
        public string InformationId { get; set; }
        /// <summary>
        /// AddresseeId
        /// </summary>
        /// <returns></returns>
        [DisplayName("AddresseeId")]
        public string AddresseeId { get; set; }
        /// <summary>
        /// AddresseeName
        /// </summary>
        /// <returns></returns>
        [DisplayName("AddresseeName")]
        public string AddresseeName { get; set; }
        /// <summary>
        /// AddresseeIdState
        /// </summary>
        /// <returns></returns>
        [DisplayName("AddresseeIdState")]
        public int? AddresseeIdState { get; set; }
        /// <summary>
        /// IsRead
        /// </summary>
        /// <returns></returns>
        [DisplayName("IsRead")]
        public int? IsRead { get; set; }
        /// <summary>
        /// ReadCount
        /// </summary>
        /// <returns></returns>
        [DisplayName("ReadCount")]
        public int? ReadCount { get; set; }
        /// <summary>
        /// ReadDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ReadDate")]
        public DateTime? ReadDate { get; set; }
        /// <summary>
        /// EndReadDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("EndReadDate")]
        public DateTime? EndReadDate { get; set; }
        /// <summary>
        /// Highlight
        /// </summary>
        /// <returns></returns>
        [DisplayName("Highlight")]
        public int? Highlight { get; set; }
        /// <summary>
        /// Backlog
        /// </summary>
        /// <returns></returns>
        [DisplayName("Backlog")]
        public int? Backlog { get; set; }
        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// DeleteMark
        /// </summary>
        /// <returns></returns>
        [DisplayName("DeleteMark")]
        public int? DeleteMark { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.InformationAddresseeId = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
                                }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.InformationAddresseeId = KeyValue;
                                            }
        #endregion
    }
}