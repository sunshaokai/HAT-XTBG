using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.PMC
{
    [Description("PMC_ProStateALL[生产绿灯]")]
    [PrimaryKey("id")]
    public  class PMC_ProStateALL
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
        public string qdkdALL { get; set; }
        /// <summary>
        /// kjrpcALL
        /// </summary>
        /// <returns></returns>
        [DisplayName("kjrpcALL")]
        public string kjrpcALL { get; set; }
        /// <summary>
        /// qadpmc
        /// </summary>
        /// <returns></returns>
        [DisplayName("qadpmc")]
        public string qadpmcALL { get; set; }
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
        public string ddjqadALL { get; set; }
        /// <summary>
        /// gyfb
        /// </summary>
        /// <returns></returns>
        [DisplayName("gyfb")]
        public string gyfbALL { get; set; }
        /// <summary>
        /// tooling
        /// </summary>
        /// <returns></returns>
        [DisplayName("tooling")]
        public string toolingALL { get; set; }
        /// <summary>
        /// fixture
        /// </summary>
        /// <returns></returns>
        [DisplayName("fixture")]
        public string fixtureALL { get; set; }
        /// <summary>
        /// sop
        /// </summary>
        /// <returns></returns>
        [DisplayName("sop")]
        public string sopALL { get; set; }
        /// <summary>
        /// pfmea
        /// </summary>
        /// <returns></returns>
        [DisplayName("pfmea")]
        public string pfmeaALL { get; set; }
        /// <summary>
        /// procedures
        /// </summary>
        /// <returns></returns>
        [DisplayName("procedures")]
        public string proceduresALL { get; set; }
        /// <summary>
        /// kzjh
        /// </summary>
        /// <returns></returns>
        [DisplayName("kzjh")]
        public string kzjhALL { get; set; }
        /// <summary>
        /// equipment
        /// </summary>
        /// <returns></returns>
        [DisplayName("equipment")]
        public string equipmentALL { get; set; }
        /// <summary>
        /// staff
        /// </summary>
        /// <returns></returns>
        [DisplayName("staff")]
        public string staffALL { get; set; }
        /// <summary>
        /// environment
        /// </summary>
        /// <returns></returns>
        [DisplayName("environment")]
        public string environmentALL { get; set; }
        /// <summary>
        /// safety
        /// </summary>
        /// <returns></returns>
        [DisplayName("safety")]
        public string safetyALL { get; set; }
        /// <summary>
        /// drawing
        /// </summary>
        /// <returns></returns>
        [DisplayName("drawing")]
        public string drawingALL { get; set; }
        /// <summary>
        /// mbom
        /// </summary>
        /// <returns></returns>
        [DisplayName("mbom")]
        public string mbomALL { get; set; }
        /// <summary>
        /// jmqad
        /// </summary>
        /// <returns></returns>
        [DisplayName("jmqad")]
        public string jmqadALL { get; set; }
        /// <summary>
        /// materials
        /// </summary>
        /// <returns></returns>
        [DisplayName("materials")]
        public string materialsALL { get; set; }
        /// <summary>
        /// gngs
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngs")]
        public string gngsALL { get; set; }
        /// <summary>
        /// gng
        /// </summary>
        /// <returns></returns>
        [DisplayName("gng")]
        public string gngALL { get; set; }
        /// <summary>
        /// xdd
        /// </summary>
        /// <returns></returns>
        [DisplayName("xdd")]
        public string xddALL { get; set; }
        /// <summary>
        /// gngg
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngg")]
        public string gnggALL { get; set; }
   
    }
}
