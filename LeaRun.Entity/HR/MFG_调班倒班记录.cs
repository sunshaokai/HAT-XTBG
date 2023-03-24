using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HR
{
    // <summary>
    /// MFG_调班倒班记录[调班倒班记录]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.14 14:18</date>
    /// </author>
    /// </summary>
    [Description("MFG_调班倒班记录[调班倒班记录]")]
    [PrimaryKey("调班记录ID")]
    public class MFG_调班倒班记录 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 调班记录ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("调班记录ID")]
        public string 调班记录ID { get; set; }
        /// <summary>
        /// 调班人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("调班人员")]
        public string 调班人员 { get; set; }
        /// <summary>
        /// 调班班次
        /// </summary>
        /// <returns></returns>
        [DisplayName("调班班次")]
        public string 调班班次 { get; set; }
        /// <summary>
        /// 调班日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("调班日期")]
        public string 调班日期 { get; set; }
        /// <summary>
        /// Device
        /// </summary>
        /// <returns></returns>
        [DisplayName("Device")]
        public string Device { get; set; }
        /// <summary>
        /// Manager
        /// </summary>
        /// <returns></returns>
        [DisplayName("Manager")]
        public string Manager { get; set; }
        /// <summary>
        /// Catagory
        /// </summary>
        /// <returns></returns>
        [DisplayName("Catagory")]
        public string Catagory { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.调班记录ID = CommonHelper.GetGuid;
        }

        
        #endregion
    }
}
