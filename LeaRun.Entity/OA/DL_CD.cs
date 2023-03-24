//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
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
    /// DL_CD[DL_CD]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.03.13 19:23</date>
    /// </author>
    /// </summary>
    [Description("DL_CD[DL_CD]")]
    [PrimaryKey("id")]
    public class DL_CD : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// st
        /// </summary>
        /// <returns></returns>
        [DisplayName("st")]
        public string st { get; set; }
        /// <summary>
        /// rq
        /// </summary>
        /// <returns></returns>
        [DisplayName("rq")]
        public DateTime? rq { get; set; }
        /// <summary>
        /// c1
        /// </summary>
        /// <returns></returns>
        [DisplayName("c1")]
        public string c1 { get; set; }
        /// <summary>
        /// c2
        /// </summary>
        /// <returns></returns>
        [DisplayName("c2")]
        public string c2 { get; set; }
        /// <summary>
        /// c3
        /// </summary>
        /// <returns></returns>
        [DisplayName("c3")]
        public string c3 { get; set; }
        /// <summary>
        /// c4
        /// </summary>
        /// <returns></returns>
        [DisplayName("c4")]
        public string c4 { get; set; }
        /// <summary>
        /// c5
        /// </summary>
        /// <returns></returns>
        [DisplayName("c5")]
        public string c5 { get; set; }
        /// <summary>
        /// c6
        /// </summary>
        /// <returns></returns>
        [DisplayName("c6")]
        public string c6 { get; set; }
        /// <summary>
        /// c7
        /// </summary>
        /// <returns></returns>
        [DisplayName("c7")]
        public string c7 { get; set; }
        /// <summary>
        /// c8
        /// </summary>
        /// <returns></returns>
        [DisplayName("c8")]
        public string c8 { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
                                            }
        #endregion
    }
}