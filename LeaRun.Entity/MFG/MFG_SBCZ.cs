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
    [Description("MFG_SBCZ[MFG_SBCZ]")]
    [PrimaryKey("id")]
    public class MFG_SBCZ : BaseEntity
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
        public string typeName { get; set; }
        /// <summary>
        /// 加工单
        /// </summary>
        /// <returns></returns>
        [DisplayName("加工单")]
        public string jgd { get; set; }
        /// <summary>
        /// 操作部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作部门")]
        public string czbm { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始时间")]
        public string starttime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束时间")]
        public string endtime { get; set; }
        /// <summary>
        /// 原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("原因")]
        public string Contexts { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string states { get; set; }
        
        #endregion


    }
}