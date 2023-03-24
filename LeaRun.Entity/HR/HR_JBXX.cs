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
    /// OA_information[OA_information]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.27 12:56</date>
    /// </author>
    /// </summary>
    [Description("HR_JBXX[HR_JBXX]")]
    [PrimaryKey("id")]
    public class HR_JBXX : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 填表日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表日期")]
        public string time { get; set; }
        /// <summary>
        /// 申请职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请职位")]
        public string sqzw { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string xm { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        /// <returns></returns>
        [DisplayName("性别")]
        public string xb { get; set; }
        /// <summary>
        /// 出身年月
        /// </summary>
        /// <returns></returns>
        [DisplayName("出身年月")]
        public string cstime { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("联系电话")]
        public string dhhm { get; set; }
        /// <summary>
        /// 民族
        /// </summary>
        /// <returns></returns>
        [DisplayName("民族")]
        public string mingz { get; set; }
        /// <summary>
        /// 籍贯
        /// </summary>
        /// <returns></returns>
        [DisplayName("籍贯")]
        public string jg { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("婚姻状况")]
        public string hyzk { get; set; }
        /// <summary>
        /// 子女状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("子女状况")]
        public string zinvzk { get; set; }
        /// <summary>
        /// 身份证号码
        /// </summary>
        /// <returns></returns>
        [DisplayName("身份证号码")]
        public string sfz { get; set; }
        /// <summary>
        /// 健康状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("健康状况")]
        public string jkzk { get; set; }
        /// <summary>
        /// 工作写尺码
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作写尺码")]
        public int? gzxcm { get; set; }
        /// <summary>
        /// 婚育计划
        /// </summary>
        /// <returns></returns>
        [DisplayName("婚育计划")]
        public string jh { get; set; }
        /// <summary>
        /// 婚育计划
        /// </summary>
        /// <returns></returns>
        [DisplayName("户籍地址")]
        public string hjdz { get; set; }
        /// <summary>
        /// E_mail
        /// </summary>
        /// <returns></returns>
        [DisplayName("E_mail")]
        public string email { get; set; }
        /// <summary>
        /// 现居住地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("现居住地址")]
        public string jzdiz { get; set; }

        #endregion


    }
}