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
    /// UIZT_deviceid_data[UIZT_deviceid_data]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.2.15 22:23</date>
    /// </author>
    /// </summary>
    [Description("UIZT_deviceid_data[UIZT_deviceid_data]")]
    [PrimaryKey("id")]
    public class UIZT_deviceid_data : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// deviceid
        /// </summary>
        /// <returns></returns>
        [DisplayName("deviceid")]
        public int? deviceid { get; set; }
        /// <summary>
        /// orgid
        /// </summary>
        /// <returns></returns>
        [DisplayName("orgid")]
        public int? orgid { get; set; }
        /// <summary>
        /// orgname
        /// </summary>
        /// <returns></returns>
        [DisplayName("orgname")]
        public string orgname { get; set; }
        /// <summary>
        /// Address
        /// </summary>
        /// <returns></returns>
        [DisplayName("Address")]
        public int? Address { get; set; }
        /// <summary>
        /// ValueType
        /// </summary>
        /// <returns></returns>
        [DisplayName("ValueType")]
        public int? ValueType { get; set; }
        /// <summary>
        /// IndexOfType
        /// </summary>
        /// <returns></returns>
        [DisplayName("IndexOfType")]
        public int? IndexOfType { get; set; }
        /// <summary>
        /// devname
        /// </summary>
        /// <returns></returns>
        [DisplayName("devname")]
        public string devname { get; set; }
        /// <summary>
        /// CurValue
        /// </summary>
        /// <returns></returns>
        [DisplayName("CurValue")]
        public string CurValue { get; set; }
        /// <summary>
        /// LinkState
        /// </summary>
        /// <returns></returns>
        [DisplayName("LinkState")]
        public int? LinkState { get; set; }
        /// <summary>
        /// RecvTime
        /// </summary>
        /// <returns></returns>
        [DisplayName("RecvTime")]
        public DateTime? RecvTime { get; set; }
        /// <summary>
        /// Description
        /// </summary>
        /// <returns></returns>
        [DisplayName("Description")]
        public string Description { get; set; }
    
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.RecvTime = DateTime.Now;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.RecvTime = DateTime.Now;
        }
        #endregion
    }
}