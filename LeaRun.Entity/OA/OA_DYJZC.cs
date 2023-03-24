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
    /// OA_DYJZC[OA_DYJZC]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.06.25 14:09</date>
    /// </author>
    /// </summary>
    [Description("OA_DYJZC[OA_DYJZC]")]
    [PrimaryKey("id")]
    public class OA_DYJZC : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// assetnumber
        /// </summary>
        /// <returns></returns>
        [DisplayName("assetnumber")]
        public string assetnumber { get; set; }
        /// <summary>
        /// printertype
        /// </summary>
        /// <returns></returns>
        [DisplayName("printertype")]
        public string printertype { get; set; }
        /// <summary>
        /// printername
        /// </summary>
        /// <returns></returns>
        [DisplayName("printername")]
        public string printername { get; set; }
        /// <summary>
        /// displaynumber
        /// </summary>
        /// <returns></returns>
        [DisplayName("displaynumber")]
        public string displaynumber { get; set; }
        /// <summary>
        /// printerip
        /// </summary>
        /// <returns></returns>
        [DisplayName("printerip")]
        public string printerip { get; set; }
        /// <summary>
        /// keeperid
        /// </summary>
        /// <returns></returns>
        [DisplayName("keeperid")]
        public string keeperid { get; set; }
        /// <summary>
        /// keepr
        /// </summary>
        /// <returns></returns>
        [DisplayName("keepr")]
        public string keepr { get; set; }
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