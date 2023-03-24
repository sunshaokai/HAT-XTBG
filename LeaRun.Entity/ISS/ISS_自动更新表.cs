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
    /// <summary>
    /// MFG_生产刷卡表[MFG_生产刷卡表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.02.17 11:20</date>
    /// </author>
    /// </summary>
    [Description("ISS_自动更新表")]
    [PrimaryKey("id")]
    public class ISS_自动更新表 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 系统名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("系统名称")]
        public string 系统名称 { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public string 日期 { get; set; }
        /// <summary>
        /// 程序集
        /// </summary>
        /// <returns></returns>
        [DisplayName("程序集")]
        public string 程序集 { get; set; }
        /// <summary>
        /// 进程名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("进程名称")]
        public string 进程名称 { get; set; }

        /// <summary>
        /// 服务器地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("服务器地址")]
        public string 服务器地址 { get; set; }

        [DisplayName("本地地址")]
        public string 本地地址 { get; set; }
        
        [DisplayName("更新次数")]
        public string 更新次数 { get; set; }

        [DisplayName("设备数量")]
        public string 设备数量 { get; set; }

        [DisplayName("版本号")]
        public string 版本号 { get; set; }

        [DisplayName("备注")]
        public string 备注 { get; set; }

        [DisplayName("作者")]
        public string 作者 { get; set; }


        #endregion


    }
}