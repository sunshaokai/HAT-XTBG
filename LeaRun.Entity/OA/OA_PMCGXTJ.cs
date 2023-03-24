using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("OA_PMCSCPG[OA_PMCSCPG]")]
    [PrimaryKey("id")]
    public class OA_PMCGXTJ : BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// mainId
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainId")]
        public string mainId { get; set; }
        /// <summary>
        /// 工序
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_GX")]
        public string S_GX { get; set; }

        /// <summary>
        /// 机台添加
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_NR")]
        public string S_NR { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SBMC")]
        public string S_SBMC { get; set; }
        /// <summary>
        /// 产品类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_CPL")]
        public string S_CPL { get; set; }
    }
}
