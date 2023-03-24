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
    /// HR_PayHD[HR_PayHD]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.07 10:54</date>
    /// </author>
    /// </summary>
    [Description("HR_SQTY[HR_SQTY]")]
    [PrimaryKey("id")]
    public class HR_SQTY : BaseEntity
    {
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns> 
        [DisplayName("姓名")]
        public string Name1 { get; set; }
        /// <summary>
        /// 申请职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请职位")]
        public string Position { get; set; }
        /// <summary>
        /// 职位名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位名称")]
        public string Positionname { get; set; }
        /// <summary>
        /// 职位等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位等级")]
        public string Positiontype { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门")]
        public string Department { get; set; }
        /// <summary>
        /// 基本工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("基本工资")]
        public string GZ1 { get; set; }
        /// <summary>
        /// 绩效工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("绩效工资")]
        public string GZ2 { get; set; }
        /// <summary> 
        /// 各项补贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("各项补贴")]
        public string GZ3 { get; set; }
        /// <summary> 
        /// 职务津贴试用
        /// </summary>
        /// <returns></returns>
        [DisplayName("职务津贴试用")]
        public string zwjtss { get; set; }
        /// <summary> 
        /// 工资总额
        /// </summary>
        /// <returns></returns>
        [DisplayName("工资总额")]
        public string GZ4 { get; set; }
        /// <summary>
        /// 基本工资正
        /// </summary>
        /// <returns></returns>
        [DisplayName("基本工资正")]
        public string GZ5 { get; set; }
        /// <summary> 
        /// 绩效工资正
        /// </summary>
        /// <returns></returns>
        [DisplayName("绩效工资正")]
        public string GZ6 { get; set; }
        /// <summary> 
        /// 职务津贴正
        /// </summary>
        /// <returns></returns>
        [DisplayName("职务津贴正")]
        public string zwjtzz { get; set; }
        /// <summary>
        /// 各项补贴正
        /// </summary>
        /// <returns></returns>
        [DisplayName("各项补贴正")]
        public string GZ7 { get; set; }
        /// <summary>
        /// 工资总额正 
        /// </summary>
        /// <returns></returns>
        [DisplayName("工资总额正")]
        public string GZ8 { get; set; }
        /// <summary>
        /// 时间 
        /// </summary>
        /// <returns></returns>
        [DisplayName("时间")]
        public string time1 { get; set; }
        /// <summary>
        /// 时间 
        /// </summary>
        /// <returns></returns>
        [DisplayName("时间")]
        public string time2 { get; set; }
        /// <summary>
        /// 时间 
        /// </summary>
        /// <returns></returns>
        [DisplayName("时间")]
        public string time3 { get; set; }
        /// <summary>
        /// 时间 
        /// </summary>
        /// <returns></returns>
        [DisplayName("时间")]
        public string time4 { get; set; }
        /// <summary>
        /// 试用期月份
        /// </summary>
        [DisplayName("试用期月份")]
        public string SyName { get; set; }
    }
}