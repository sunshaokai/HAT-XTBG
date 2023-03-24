//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// OA_CCLC[出差流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.04 14:00</date>
    /// </author>
    /// </summary>
    [Description("SCJH_PR")]
    [PrimaryKey("id")]
    public class SCJH_PR : BaseEntity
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
        /// State
        /// </summary>
        /// <returns></returns>
        [DisplayName("State")]
        public string State { get; set; }
        /// <summary>
        /// Time0
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time0")]
        public string Time0 { get; set; }
        /// <summary>
        /// Time1
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time1")]
        public string Time1 { get; set; }
        /// <summary>
        /// Time2
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time2")]
        public string Time2 { get; set; }
        /// <summary>
        /// Time3
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time3")]
        public string Time3 { get; set; }
        /// <summary>
        /// Time4
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time4")]
        public string Time4 { get; set; }
        /// <summary>
        /// Time5
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time5")]
        public string Time5 { get; set; }
        /// <summary>
        /// Time6
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time6")]
        public string Time6 { get; set; }
        /// <summary>
        /// Time7
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time7")]
        public string Time7 { get; set; }
        /// <summary>
        /// Time8
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time8")]
        public string Time8 { get; set; }
        /// <summary>
        /// Time9
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time9")]
        public string Time9 { get; set; }
        /// <summary>
        /// Time10
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time10")]
        public string Time10 { get; set; }
        /// <summary>
        /// Time11
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time11")]
        public string Time11 { get; set; }
        /// <summary>
        /// Time12
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time12")]
        public string Time12 { get; set; }
        /// <summary>
        /// Time13
        /// </summary>
        /// <returns></returns>
        [DisplayName("Time13")]
        public string Time13 { get; set; }
        /// <summary>
        /// Name
        /// </summary>
        /// <returns></returns>
        [DisplayName("Name")]
        public string Name { get; set; }
        /// <summary>
        /// B_name0
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name0")]
        public string B_name0 { get; set; }
        /// <summary>
        /// B_name1
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name1")]
        public string B_name1 { get; set; }
        /// <summary>
        /// B_name2
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name2")]
        public string B_name2 { get; set; }
        /// <summary>
        /// B_name3
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name3")]
        public string B_name3 { get; set; }
        /// <summary>
        /// B_name4
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name4")]
        public string B_name4 { get; set; }
        /// <summary>
        /// B_name5
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name5")]
        public string B_name5 { get; set; }
        /// <summary>
        /// B_name6
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name6")]
        public string B_name6 { get; set; }
        /// <summary>
        /// B_name7
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name7")]
        public string B_name7 { get; set; }
        /// <summary>
        /// B_name8
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name8")]
        public string B_name8 { get; set; }
        /// <summary>
        /// B_name9
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name9")]
        public string B_name9 { get; set; }
        /// <summary>
        /// B_name10
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name10")]
        public string B_name10 { get; set; }
        /// <summary>
        /// B_name11
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name11")]
        public string B_name11 { get; set; }
        /// <summary>
        /// B_name12
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name12")]
        public string B_name12 { get; set; }
        /// <summary>
        /// B_name13
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_name13")]
        public string B_name13 { get; set; }
        /// <summary>
        /// Z_name0
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name0")]
        public string Z_name0 { get; set; }
        /// <summary>
        /// Z_name1
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name1")]
        public string Z_name1 { get; set; }
        /// <summary>
        /// Z_name2
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name2")]
        public string Z_name2 { get; set; }
        /// <summary>
        /// Z_name3
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name3")]
        public string Z_name3 { get; set; }
        /// <summary>
        /// Z_name4
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name4")]
        public string Z_name4 { get; set; }
        /// <summary>
        /// Z_name5
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name5")]
        public string Z_name5 { get; set; }
        /// <summary>
        /// Z_name6
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name6")]
        public string Z_name6 { get; set; }
        /// <summary>
        /// Z_name7
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name7")]
        public string Z_name7 { get; set; }
        /// <summary>
        /// Z_name8
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name8")]
        public string Z_name8 { get; set; }
        /// <summary>
        /// Z_name9
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name9")]
        public string Z_name9 { get; set; }
        /// <summary>
        /// Z_name10
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name10")]
        public string Z_name10 { get; set; }
        /// <summary>
        /// Z_name11
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name11")]
        public string Z_name11 { get; set; }
        /// <summary>
        /// Z_name12
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name12")]
        public string Z_name12 { get; set; }
        /// <summary>
        /// Z_name13
        /// </summary>
        /// <returns></returns>
        [DisplayName("Z_name13")]
        public string Z_name13 { get; set; }
        /// <summary>
        /// Y_name0
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name0")]
        public string Y_name0 { get; set; }
        /// <summary>
        /// Y_name1
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name1")]
        public string Y_name1 { get; set; }
        /// <summary>
        /// Y_name2
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name2")]
        public string Y_name2 { get; set; }
        /// <summary>
        /// Y_name3
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name3")]
        public string Y_name3 { get; set; }
        /// <summary>
        /// Y_name4
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name4")]
        public string Y_name4 { get; set; }
        /// <summary>
        /// Y_name5
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name5")]
        public string Y_name5 { get; set; }
        /// <summary>
        /// Y_name6
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name6")]
        public string Y_name6 { get; set; }
        /// <summary>
        /// Y_name7
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name7")]
        public string Y_name7 { get; set; }
        /// <summary>
        /// Y_name8
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name8")]
        public string Y_name8 { get; set; }
        /// <summary>
        /// Y_name9
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name9")]
        public string Y_name9 { get; set; }
        /// <summary>
        /// Y_name10
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name10")]
        public string Y_name10 { get; set; }
        /// <summary>
        /// Y_name11
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name11")]
        public string Y_name11 { get; set; }
        /// <summary>
        /// Y_name12
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name12")]
        public string Y_name12 { get; set; }
        /// <summary>
        /// Y_name13
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_name13")]
        public string Y_name13 { get; set; }

        #endregion


    }
}