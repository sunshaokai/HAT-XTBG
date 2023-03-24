//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
    /// Base_PRZT[Base_PRZT]
    /// <author>
    ///		<name></name>
    ///		<date>2021.04.05 14:36</date>
    /// </author>
    /// </summary>
    [Description("Base_PRZT[Base_PRZT]")]
    [PrimaryKey("ID")]
    public class Base_PRZT : BaseEntity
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
        /// prh
        /// </summary>
        /// <returns></returns>
        [DisplayName("prh")]
        public string prh { get; set; }

        /// <summary>
        /// pos
        /// </summary>
        /// <returns></returns>
        [DisplayName("pos")]
        public string pos { get; set; }
        /// <summary>
        /// jylr
        /// </summary>
        /// <returns></returns>
        [DisplayName("jylr")]
        public string jylr { get; set; }
        /// <summary>
        /// sqbm
        /// </summary>
        /// <returns></returns>
        [DisplayName("sqbm")]
        public string sqbm { get; set; }
        /// <summary>
        /// sl
        /// </summary>
        /// <returns></returns>
        [DisplayName("sl")]
        public string sl { get; set; }
        /// <summary>
        /// dw
        /// </summary>
        /// <returns></returns>
        [DisplayName("dw")]
        public string dw { get; set; }
        /// <summary>
        /// pzrq
        /// </summary>
        /// <returns></returns>
        [DisplayName("pzrq")]
        public string pzrq { get; set; }
        /// <summary>
        /// yqwcrq
        /// </summary>
        /// <returns></returns>
        [DisplayName("yqwcrq")]
        public string yqwcrq { get; set; }
        /// <summary>
        /// yjwcrq
        /// </summary>
        /// <returns></returns>
        [DisplayName("yjwcrq")]
        public string yjwcrq { get; set; }
        /// <summary>
        /// mqzt
        /// </summary>
        /// <returns></returns>
        [DisplayName("mqzt")]
        public string mqzt { get; set; }
        /// <summary>
        /// sjwcrq
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjwcrq")]
        public string sjwcrq { get; set; }
        /// <summary>
        /// zrt
        /// </summary>
        /// <returns></returns>
        [DisplayName("zrt")]
        public string zrt { get; set; }
        /// <summary>
        /// zsl
        /// </summary>
        /// <returns></returns>
        [DisplayName("zsl")]
        public string zsl { get; set; }


           /// <summary>
        /// bhgsl
        /// </summary>
        /// <returns></returns>
        [DisplayName("bhgsl")]
        public string bhgsl { get; set; }

            /// <summary>
        /// sysl
        /// </summary>
        /// <returns></returns>
        [DisplayName("sysl")]
        public string sysl { get; set; }
        /// <summary>
        /// prcon
        /// </summary>
        /// <returns></returns>
        [DisplayName("prcon")]
        public string prcon { get; set; }
        /// <summary>
        /// workorder
        /// </summary>
        /// <returns></returns>
        [DisplayName("workorder")]
        public string workorder { get; set; }


        /// <summary>
        /// statea
        /// </summary>
        /// <returns></returns>
        [DisplayName("statea")]
        public string statea { get; set; }

        ///// <summary>
        ///// state
        ///// </summary>
        ///// <returns></returns>
        //[DisplayName("state")]
        //public string state { get; set; }
        #endregion


    }
}