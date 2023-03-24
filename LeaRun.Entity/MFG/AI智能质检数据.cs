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
    [Description("AI智能质检数据[AI智能质检数据]")]
    [PrimaryKey("id")]
    public class AI智能质检数据 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// shmc
        /// </summary>
        /// <returns></returns>
        [DisplayName("shmc")]
        public string shmc { get; set; }
        /// <summary>
        /// sbbh
        /// </summary>
        /// <returns></returns>
        [DisplayName("sbbh")]
        public string sbbh { get; set; }
        /// <summary>
        /// s1
        /// </summary>
        /// <returns></returns>
        [DisplayName("s1")]
        public string s1 { get; set; }  
        /// <summary>
        /// s2
        /// </summary>
        /// <returns></returns>
        [DisplayName("s2")]
        public string s2 { get; set; }
        /// <summary>
        /// s3
        /// </summary>
        /// <returns></returns>
        [DisplayName("s3")]
        public string s3 { get; set; }
        /// <summary>
        /// s4
        /// </summary>
        /// <returns></returns>
        [DisplayName("s4")]
        public string s4 { get; set; }

        /// <summary>
        /// x1
        /// </summary>
        /// <returns></returns>
        [DisplayName("x1")]
        public string x1 { get; set; }
        /// <summary>
        /// x2
        /// </summary>
        /// <returns></returns>
        [DisplayName("x2")]
        public string x2 { get; set; }
        /// <summary>
        /// x3
        /// </summary>
        /// <returns></returns>
        [DisplayName("x3")]
        public string x3 { get; set; }
        /// <summary>
        /// x4
        /// </summary>
        /// <returns></returns>
        [DisplayName("x4")]
        public string x4 { get; set; }

        /// <summary>
        /// sj
        /// </summary>
        /// <returns></returns>
        [DisplayName("sj")]
        public string sj { get; set; }

        #endregion

    }
}