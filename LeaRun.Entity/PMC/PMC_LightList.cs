using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.PMC
{
    [Description("PMC_ProductionGreenLight[生产绿灯]")]
    [PrimaryKey("id")]
    public class PMC_LightList : BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 开灯顺序
        /// </summary>
        /// <returns></returns>
        [DisplayName("kdsx")]
        public string kdsx { get; set; }
        /// <summary>
        /// 事项顺序
        /// </summary>
        /// <returns></returns>
        [DisplayName("sxsx")]
        public string sxsx { get; set; }
        /// <summary>
        /// 前置顺序
        /// </summary>
        /// <returns></returns>
        [DisplayName("qzsx")]
        public string qzsx { get; set; }
        /// <summary>
        /// 前置顺序list
        /// </summary>
        /// <returns></returns>
        [DisplayName("qzsxlist")]
        public string qzsxlist { get; set; }
        /// <summary>
        /// nr
        /// </summary>
        /// <returns></returns>
        [DisplayName("nr")]
        public string nr { get; set; }
        /// <summary>
        /// zrbm
        /// </summary>
        /// <returns></returns>
        [DisplayName("zrbm")]
        public string zrbm { get; set; }
        /// <summary>
        /// zrr
        /// </summary>
        /// <returns></returns>
        [DisplayName("zrr")]
        public string zrr { get; set; }
        /// <summary>
        /// pzbm
        /// </summary>
        /// <returns></returns>
        [DisplayName("pzbm")]
        public string pzbm { get; set; }
        /// <summary>
        /// pzr
        /// </summary>
        /// <returns></returns>
        [DisplayName("pzr")]
        public string pzr { get; set; }
        /// <summary>
        /// proName
        /// </summary>
        /// <returns></returns>
        [DisplayName("proName")]
        public string proName { get; set; }
        /// <summary>
        /// DSYJ
        /// </summary>
        /// <returns></returns>
        [DisplayName("DSYJ")]
        public string DSYJ { get; set; }
        
    }
}
