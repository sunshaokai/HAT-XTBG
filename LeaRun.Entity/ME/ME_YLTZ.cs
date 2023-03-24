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
    /// ME_YLTZ[ME_YLTZ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.09.21 14:23</date>
    /// </author>
    /// </summary>
    [Description("ME_YLTZ[ME_YLTZ]")]
    [PrimaryKey("id")]
    public class ME_YLTZ : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// lx
        /// </summary>
        /// <returns></returns>
        [DisplayName("lx")]
        public string lx { get; set; }
        /// <summary>
        /// kh
        /// </summary>
        /// <returns></returns>
        [DisplayName("kh")]
        public string kh { get; set; }
        /// <summary>
        /// writedate
        /// </summary>
        /// <returns></returns>
        [DisplayName("writedate")]
        public DateTime? writedate { get; set; }
        /// <summary>
        /// khjm
        /// </summary>
        /// <returns></returns>
        [DisplayName("khjm")]
        public string khjm { get; set; }
        /// <summary>
        /// l1
        /// </summary>
        /// <returns></returns>
        [DisplayName("l1")]
        public string l1 { get; set; }
        /// <summary>
        /// l2
        /// </summary>
        /// <returns></returns>
        [DisplayName("l2")]
        public string l2 { get; set; }
        /// <summary>
        /// l3
        /// </summary>
        /// <returns></returns>
        [DisplayName("l3")]
        public string l3 { get; set; }
        /// <summary>
        /// l4
        /// </summary>
        /// <returns></returns>
        [DisplayName("l4")]
        public string l4 { get; set; }
        /// <summary>
        /// l5
        /// </summary>
        /// <returns></returns>
        [DisplayName("l5")]
        public string l5 { get; set; }
        /// <summary>
        /// l6
        /// </summary>
        /// <returns></returns>
        [DisplayName("l6")]
        public string l6 { get; set; }
        /// <summary>
        /// l7
        /// </summary>
        /// <returns></returns>
        [DisplayName("l7")]
        public string l7 { get; set; }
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