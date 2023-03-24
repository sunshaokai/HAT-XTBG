//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2022
// Software Developers @ kyle.sun 2022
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
    /// Base_APQPTO[Base_APQPTO]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2022.03.27 14:05</date>
    /// </author>
    /// </summary>
    [Description("Base_APQPTO[Base_APQPTO]")]
    [PrimaryKey("id")]
    public class Base_APQPTO : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// bid
        /// </summary>
        /// <returns></returns>
        [DisplayName("bid")]
        public string bid { get; set; }
        /// <summary>
        /// ItemNo
        /// </summary>
        /// <returns></returns>
        [DisplayName("ItemNo")]
        public string ItemNo { get; set; }
        /// <summary>
        /// ItemStatDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ItemStatDate")]
        public string ItemStatDate { get; set; }
        /// <summary>
        /// Originalsue
        /// </summary>
        /// <returns></returns>
        [DisplayName("Originalsue")]
        public string Originalsue { get; set; }
        /// <summary>
        /// Supplier
        /// </summary>
        /// <returns></returns>
        [DisplayName("Supplier")]
        public string Supplier { get; set; }
        /// <summary>
        /// Bmtonde
        /// </summary>
        /// <returns></returns>
        [DisplayName("Bmtonde")]
        public string Bmtonde { get; set; }
        /// <summary>
        /// NewStaus
        /// </summary>
        /// <returns></returns>
        [DisplayName("NewStaus")]
        public string NewStaus { get; set; }
        /// <summary>
        /// Status
        /// </summary>
        /// <returns></returns>
        [DisplayName("Status")]
        public string Status { get; set; }
        /// <summary>
        /// Type
        /// </summary>
        /// <returns></returns>
        [DisplayName("Type")]
        public string Type { get; set; }
      
       
        #endregion

        
    }
}