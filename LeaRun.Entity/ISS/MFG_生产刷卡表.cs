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
    [Description("MFG_生产刷卡表[MFG_生产刷卡表]")]
    [PrimaryKey("id")]
    public class MFG_生产刷卡表 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// deivename
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备名称")]
        public string deivename { get; set; }
        
        /// <summary>
        /// sbbh
        /// </summary>
        /// <returns></returns>
        [DisplayName("sbbh")]
        public string sbbh { get; set; }
        /// <summary>
        /// isok
        /// </summary>
        /// <returns></returns>
        [DisplayName("isok")]
        public string isok { get; set; }
        /// <summary>
        /// html
        /// </summary>
        /// <returns></returns>
        [DisplayName("html")]
        public string html { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public string createtime { get; set; }
      
        [DisplayName("修改时间")]
        public string updatetime { get; set; }
       
        #endregion

        
    }
}