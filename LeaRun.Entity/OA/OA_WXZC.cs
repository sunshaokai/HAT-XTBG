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
    /// OA_WXZC[OA_WXZC]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.06.21 15:46</date>
    /// </author>
    /// </summary>
    [Description("OA_WXZC[OA_WXZC]")]
    [PrimaryKey("id")]
    public class OA_WXZC : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// softname
        /// </summary>
        /// <returns></returns>
        [DisplayName("softname")]
        public string softname { get; set; }
        /// <summary>
        /// softcomment
        /// </summary>
        /// <returns></returns>
        [DisplayName("softcomment")]
        public string softcomment { get; set; }
        /// <summary>
        /// softnumber
        /// </summary>
        /// <returns></returns>
        [DisplayName("softnumber")]
        public string softnumber { get; set; }
        /// <summary>
        /// unit
        /// </summary>
        /// <returns></returns>
        [DisplayName("unit")]
        public string unit { get; set; }
        /// <summary>
        /// tobuytime
        /// </summary>
        /// <returns></returns>
        [DisplayName("tobuytime")]
        public DateTime? tobuytime { get; set; }
        /// <summary>
        /// keeper
        /// </summary>
        /// <returns></returns>
        [DisplayName("keeper")]
        public string keeper { get; set; }
        /// <summary>
        /// cryptographic
        /// </summary>
        /// <returns></returns>
        [DisplayName("cryptographic")]
        public string cryptographic { get; set; }
        /// <summary>
        /// license
        /// </summary>
        /// <returns></returns>
        [DisplayName("license")]
        public string license { get; set; }
        /// <summary>
        /// number
        /// </summary>
        /// <returns></returns>
        [DisplayName("number")]
        public string number { get; set; }
        /// <summary>
        /// Other
        /// </summary>
        /// <returns></returns>
        [DisplayName("Other")]
        public string Other { get; set; }
        /// <summary>
        /// Other
        /// </summary>
        /// <returns></returns>
        [DisplayName("Trialdepartment")]
        public string Trialdepartment { get; set; }
        /// <summary>
        /// Other
        /// </summary>
        /// <returns></returns>
        [DisplayName("Softwareprice")]
        public string Softwareprice { get; set; }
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