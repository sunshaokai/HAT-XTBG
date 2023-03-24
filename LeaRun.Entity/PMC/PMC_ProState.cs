using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.PMC
{
    [Description("PMC_ProState[生产绿灯]")]
    [PrimaryKey("id")]
    public  class PMC_ProState
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 启动开灯
        /// </summary>
        /// <returns></returns>
        [DisplayName("qdkd")]
        public string qdkd { get; set; }
        /// <summary>
        /// qadpmc
        /// </summary>
        /// <returns></returns>
        [DisplayName("qadpmc")]
        public string qadpmc { get; set; }
        /// <summary>
        /// kjrpc
        /// </summary>
        /// <returns></returns>
        [DisplayName("kjrpc")]
        public string kjrpc { get; set; }
        /// <summary>
        /// Sid
        /// </summary>
        /// <returns></returns>
        [DisplayName("Sid")]
        public string Sid { get; set; }
        /// <summary>
        /// ddjqad
        /// </summary>
        /// <returns></returns>
        [DisplayName("ddjqad")]
        public string ddjqad { get; set; }
        /// <summary>
        /// gyfb
        /// </summary>
        /// <returns></returns>
        [DisplayName("gyfb")]
        public string gyfb { get; set; }
        /// <summary>
        /// tooling
        /// </summary>
        /// <returns></returns>
        [DisplayName("tooling")]
        public string tooling { get; set; }
        /// <summary>
        /// fixture
        /// </summary>
        /// <returns></returns>
        [DisplayName("fixture")]
        public string fixture { get; set; }
        /// <summary>
        /// sop
        /// </summary>
        /// <returns></returns>
        [DisplayName("sop")]
        public string sop { get; set; }
        /// <summary>
        /// pfmea
        /// </summary>
        /// <returns></returns>
        [DisplayName("pfmea")]
        public string pfmea { get; set; }
        /// <summary>
        /// procedures
        /// </summary>
        /// <returns></returns>
        [DisplayName("procedures")]
        public string procedures { get; set; }
        /// <summary>
        /// kzjh
        /// </summary>
        /// <returns></returns>
        [DisplayName("kzjh")]
        public string kzjh { get; set; }
        /// <summary>
        /// equipment
        /// </summary>
        /// <returns></returns>
        [DisplayName("equipment")]
        public string equipment { get; set; }
        /// <summary>
        /// staff
        /// </summary>
        /// <returns></returns>
        [DisplayName("staff")]
        public string staff { get; set; }
        /// <summary>
        /// environment
        /// </summary>
        /// <returns></returns>
        [DisplayName("environment")]
        public string environment { get; set; }
        /// <summary>
        /// safety
        /// </summary>
        /// <returns></returns>
        [DisplayName("safety")]
        public string safety { get; set; }
        /// <summary>
        /// drawing
        /// </summary>
        /// <returns></returns>
        [DisplayName("drawing")]
        public string drawing { get; set; }
        /// <summary>
        /// mbom
        /// </summary>
        /// <returns></returns>
        [DisplayName("mbom")]
        public string mbom { get; set; }
        /// <summary>
        /// jmqad
        /// </summary>
        /// <returns></returns>
        [DisplayName("jmqad")]
        public string jmqad { get; set; }
        /// <summary>
        /// materials
        /// </summary>
        /// <returns></returns>
        [DisplayName("materials")]
        public string materials { get; set; }
        /// <summary>
        /// gngs
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngs")]
        public string gngs { get; set; }
        /// <summary>
        /// gng
        /// </summary>
        /// <returns></returns>
        [DisplayName("gng")]
        public string gng { get; set; }
        /// <summary>
        /// xdd
        /// </summary>
        /// <returns></returns>
        [DisplayName("xdd")]
        public string xdd { get; set; }
        /// <summary>
        /// gngg
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngg")]
        public string gngg { get; set; }
        /// <summary>
        /// pc
        /// </summary>
        /// <returns></returns>
        [DisplayName("pc")]
        public string pc { get; set; }
    }
}
