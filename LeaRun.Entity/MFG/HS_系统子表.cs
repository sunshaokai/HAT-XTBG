//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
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
    /// MFG_SCLHSub[MFG_SCLHSub]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.10.22 09:11</date>
    /// </author>
    /// </summary>
    [Description("HS_系统子表[HS_系统子表]")]
    [PrimaryKey("id")]
    public class HS_系统子表 : BaseEntity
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
        /// lhmc
        /// </summary>
        /// <returns></returns>
        [DisplayName("lhmc")]
        public string lhmc { get; set; }
        /// <summary>
        /// xhbm
        /// </summary>
        /// <returns></returns>
        [DisplayName("xhbm")]
        public string xhbm { get; set; }
        /// <summary>
        /// type
        /// </summary>
        /// <returns></returns>
        [DisplayName("type")]
        public string type { get; set; }
        /// <summary>
        /// time
        /// </summary>
        /// <returns></returns>
        [DisplayName("time")]
        public string time { get; set; }
       
        #endregion
        
    }
}