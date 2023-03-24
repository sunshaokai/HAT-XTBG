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
    /// FileModule_pxjh[FileModule_pxjh]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.01.08 09:31</date>
    /// </author>
    /// </summary>
    [Description("FileModule_pxjh[FileModule_pxjh]")]
    [PrimaryKey("id")]
    public class FileModule_pxjh : BaseEntity

    {

        #region 获取/设置 字段值 
        /// <summary> 
        /// id 
        /// </summary> 
        /// <returns></returns> 

        [DisplayName("id")]

        public string id { get; set; }

        /// <summary> 
        /// K_sqbm 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_sqbm")]

        public string K_sqbm { get; set; }

        /// <summary> 
        /// K_sqr 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_sqr")]

        public string K_sqr { get; set; }

        /// <summary> 
        /// K_sqrq 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_sqrq")]

        public string K_sqrq { get; set; }

        /// <summary> 
        /// K_sqbmlx 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_sqbmlx")]
        public string K_sqbmlx { get; set; }
        /// <summary> 
        /// K_bz1 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_bz1")]
        public string K_bz1 { get; set; }
        /// <summary> 
        /// K_bz2 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_bz2")]
        public string K_bz2 { get; set; }
        /// <summary> 
        /// K_bz3 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_bz3")]
        public string K_bz3 { get; set; }
        /// <summary> 
        /// K_qz1 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_qz1")]
        public string K_qz1 { get; set; }
        /// <summary> 
        /// K_qz2 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_qz2")]
        public string K_qz2 { get; set; }
        /// <summary> 
        /// K_qz3 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_qz3")]
        public string K_qz3 { get; set; }
        /// <summary> 
        /// K_rq1 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_rq1")]
        public string K_rq1 { get; set; }
        /// <summary> 
        /// K_rq2 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_rq2")]
        public string K_rq2 { get; set; }
        /// <summary> 
        /// K_rq3 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_rq3")]
        public string K_rq3 { get; set; }
        /// <summary> 
        /// K_dename 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("K_dename")]
        public string K_dename { get; set; }

        /// <summary>
        /// B_sqstatime
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_sqstatime")]
        public string B_sqstatime { get; set; }
        /// <summary>
        /// B_sqendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_sqendtime")]
        public string B_sqendtime { get; set; }
        /// <summary>
        /// B_sqstatimeto
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_sqstatimeto")]
        public string B_sqstatimeto { get; set; }
        /// <summary>
        /// B_sqendtimeto
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_sqendtimeto")]
        public string B_sqendtimeto { get; set; }
        /// <summary>
        /// K_bh
        /// </summary>
        /// <returns></returns>
        [DisplayName("K_bh")]
        public string K_bh { get; set; }
        #endregion

    }

}
