//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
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
    /// OA_FirstSubject[OA_FirstSubject]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.07.22 13:35</date>
    /// </author>
    /// </summary>
    [Description("MFG_刀具登记[MFG_刀具登记]")]
    [PrimaryKey("id")]
    public class MFG_刀具登记 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string id { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备名称")]
        public string sbm { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备编号")]
        public string sbb { get; set; }
        /// <summary>
        /// 登记日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记日期")]
        public string djrq { get; set; }
        /// <summary>
        /// 登记人
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记人")]
        public string djr { get; set; }
       
        #endregion

        
    }
}