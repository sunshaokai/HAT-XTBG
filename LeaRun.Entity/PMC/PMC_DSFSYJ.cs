using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.PMC
{
    [Description("PMC_DSFSYJ[生产开灯定时发送邮件]")]
    [PrimaryKey("id")]
    public class PMC_DSFSYJ
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// salesord
        /// </summary>
        /// <returns></returns>
        [DisplayName("salesord")]
        public string salesord { get; set; }
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("itemnum")]
        public string itemnum { get; set; }
        /// <summary>
        /// process
        /// </summary>
        /// <returns></returns>
        [DisplayName("process")]
        public string process { get; set; }
        /// <summary>
        /// salenum
        /// </summary>
        /// <returns></returns>
        [DisplayName("salenum")]
        public string salenum { get; set; }
        /// <summary>
        /// ordertype
        /// </summary>
        /// <returns></returns>
        [DisplayName("ordertype")]
        public string ordertype { get; set; }
        /// <summary>
        /// prioritylevel
        /// </summary>
        /// <returns></returns>
        [DisplayName("prioritylevel")]
        public string prioritylevel { get; set; }
        /// <summary>
        /// zhs
        /// </summary>
        /// <returns></returns>
        [DisplayName("zhs")]
        public string zhs { get; set; }
        /// <summary>
        /// qdkd
        /// </summary>
        /// <returns></returns>
        [DisplayName("qdkd")]
        public string qdkd { get; set; }
        /// <summary>
        /// kjrpc
        /// </summary>
        /// <returns></returns>
        [DisplayName("kjrpc")]
        public string kjrpc { get; set; }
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
        /// gng
        /// </summary>
        /// <returns></returns>
        [DisplayName("gng")]
        public string gng { get; set; }
        /// <summary>
        /// gngg
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngg")]
        public string gngg { get; set; }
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
        /// pfmea
        /// </summary>
        /// <returns></returns>
        [DisplayName("pfmea")]
        public string pfmea { get; set; }
        /// <summary>
        /// jmqad
        /// </summary>
        /// <returns></returns>
        [DisplayName("jmqad")]
        public string jmqad { get; set; }
        /// <summary>
        /// sop
        /// </summary>
        /// <returns></returns>
        [DisplayName("sop")]
        public string sop { get; set; }
        /// <summary>
        /// xdd
        /// </summary>
        /// <returns></returns>
        [DisplayName("xdd")]
        public string xdd { get; set; }
        /// <summary>
        /// gngs
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngs")]
        public string gngs { get; set; }
        /// <summary>
        /// ddjqad
        /// </summary>
        /// <returns></returns>
        [DisplayName("ddjqad")]
        public string ddjqad { get; set; }
        /// <summary>
        /// materials
        /// </summary>
        /// <returns></returns>
        [DisplayName("materials")]
        public string materials { get; set; }
        /// <summary>
        /// qadpmc
        /// </summary>
        /// <returns></returns>
        [DisplayName("qadpmc")]
        public string qadpmc { get; set; }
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
        /// equipment
        /// </summary>
        /// <returns></returns>
        [DisplayName("equipment")]
        public string equipment { get; set; }
        /// <summary>
        /// pcft
        /// </summary>
        /// <returns></returns>
        [DisplayName("pcft")]
        public string pcft { get; set; }
    }
}
