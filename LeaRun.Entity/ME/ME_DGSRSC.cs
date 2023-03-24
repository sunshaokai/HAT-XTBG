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
    /// ME_DGSRSC[ME_DGSRSC]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.09.23 15:57</date>
    /// </author>
    /// </summary>
    [Description("ME_DGSRSC[ME_DGSRSC]")]
    [PrimaryKey("id")]
    public class ME_DGSRSC : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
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
        /// <summary>
        /// l8
        /// </summary>
        /// <returns></returns>
        [DisplayName("l8")]
        public string l8 { get; set; }
        /// <summary>
        /// l9
        /// </summary>
        /// <returns></returns>
        [DisplayName("l9")]
        public string l9 { get; set; }
        /// <summary>
        /// l10
        /// </summary>
        /// <returns></returns>
        [DisplayName("l10")]
        public string l10 { get; set; }
        /// <summary>
        /// l11
        /// </summary>
        /// <returns></returns>
        [DisplayName("l11")]
        public string l11 { get; set; }
        /// <summary>
        /// l12
        /// </summary>
        /// <returns></returns>
        [DisplayName("l12")]
        public string l12 { get; set; }
        /// <summary>
        /// l13
        /// </summary>
        /// <returns></returns>
        [DisplayName("l13")]
        public string l13 { get; set; }
        /// <summary>
        /// l14
        /// </summary>
        /// <returns></returns>
        [DisplayName("l14")]
        public string l14 { get; set; }
        /// <summary>
        /// l15
        /// </summary>
        /// <returns></returns>
        [DisplayName("l15")]
        public string l15 { get; set; }
        /// <summary>
        /// l16
        /// </summary>
        /// <returns></returns>
        [DisplayName("l16")]
        public string l16 { get; set; }
        /// <summary>
        /// l17
        /// </summary>
        /// <returns></returns>
        [DisplayName("l17")]
        public string l17 { get; set; }
        /// <summary>
        /// l18
        /// </summary>
        /// <returns></returns>
        [DisplayName("l18")]
        public string l18 { get; set; }
        /// <summary>
        /// l19
        /// </summary>
        /// <returns></returns>
        [DisplayName("l19")]
        public string l19 { get; set; }
        /// <summary>
        /// l20
        /// </summary>
        /// <returns></returns>
        [DisplayName("l20")]
        public string l20 { get; set; }
        /// <summary>
        /// l21
        /// </summary>
        /// <returns></returns>
        [DisplayName("l21")]
        public string l21 { get; set; }
        /// <summary>
        /// l22
        /// </summary>
        /// <returns></returns>
        [DisplayName("l22")]
        public string l22 { get; set; }
        /// <summary>
        /// l23
        /// </summary>
        /// <returns></returns>
        [DisplayName("l23")]
        public string l23 { get; set; }
        /// <summary>
        /// l24
        /// </summary>
        /// <returns></returns>
        [DisplayName("l24")]
        public string l24 { get; set; }
        /// <summary>
        /// l25
        /// </summary>
        /// <returns></returns>
        [DisplayName("l25")]
        public string l25 { get; set; }
        /// <summary>
        /// l26
        /// </summary>
        /// <returns></returns>
        [DisplayName("l26")]
        public string l26 { get; set; }
        /// <summary>
        /// writetime
        /// </summary>
        /// <returns></returns>
        [DisplayName("writetime")]
        public DateTime? writetime { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.writetime = DateTime.Now;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.writetime = DateTime.Now;

        }
        #endregion
    }
}