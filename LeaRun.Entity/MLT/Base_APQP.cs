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
    /// Base_APQP[Base_APQP]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2022.03.27 14:05</date>
    /// </author>
    /// </summary>
    [Description("Base_APQP[Base_APQP]")]
    [PrimaryKey("id")]
    public class Base_APQP : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// PrName
        /// </summary>
        /// <returns></returns>
        [DisplayName("PrName")]
        public string PrName { get; set; }
        /// <summary>
        /// Supplier
        /// </summary>
        /// <returns></returns>
        [DisplayName("Supplier")]
        public string Supplier { get; set; }
        /// <summary>
        /// Sample
        /// </summary>
        /// <returns></returns>
        [DisplayName("Sample")]
        public string Sample { get; set; }
        /// <summary>
        /// TypePart
        /// </summary>
        /// <returns></returns>
        [DisplayName("TypePart")]
        public string TypePart { get; set; }
        /// <summary>
        /// Mateterial
        /// </summary>
        /// <returns></returns>
        [DisplayName("Mateterial")]
        public string Mateterial { get; set; }
        /// <summary>
        /// RawPart
        /// </summary>
        /// <returns></returns>
        [DisplayName("RawPart")]
        public string RawPart { get; set; }
        /// <summary>
        /// Createtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("Createtime")]
        public string Createtime { get; set; }
       
        #endregion

        
    }
}