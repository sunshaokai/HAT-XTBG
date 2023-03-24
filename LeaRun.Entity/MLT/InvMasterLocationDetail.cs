//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2022
// Software Developers @ kyle.sun 2022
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
    /// InvMasterLocationDetail[InvMasterLocationDetail]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2022.03.27 14:05</date>
    /// </author>
    /// </summary>
    [Description("InvMasterLocationDetail[InvMasterLocationDetail]")]
    [PrimaryKey("id")]
    public class InvMasterLocationDetail : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// ItemNum
        /// </summary>
        /// <returns></returns>
        [DisplayName("ItemNum")]
        public string ItemNum { get; set; }
        /// <summary>
        /// Site
        /// </summary>
        /// <returns></returns>
        [DisplayName("Site")]
        public string Site { get; set; }
        /// <summary>
        /// QtyOnHand
        /// </summary>
        /// <returns></returns>
        [DisplayName("QtyOnHand")]
        public Single? QtyOnHand { get; set; }
        /// <summary>
        /// QtyOnHand1
        /// </summary>
        /// <returns></returns>
        [DisplayName("QtyOnHand1")]
        public Single? QtyOnHand1 { get; set; }
        /// <summary>
        /// Location
        /// </summary>
        /// <returns></returns>
        [DisplayName("Location")]
        public string Location { get; set; }
        /// <summary>
        /// LotSerial
        /// </summary>
        /// <returns></returns>
        [DisplayName("LotSerial")]
        public string LotSerial { get; set; }
        /// <summary>
        /// Refs
        /// </summary>
        /// <returns></returns>
        [DisplayName("Refs")]
        public string Refs { get; set; }
        /// <summary>
        /// InvStatus
        /// </summary>
        /// <returns></returns>
        [DisplayName("InvStatus")]
        public string InvStatus { get; set; }
        /// <summary>
        /// ExpireDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ExpireDate")]
        public string ExpireDate { get; set; }
        /// <summary>
        /// DateCreated
        /// </summary>
        /// <returns></returns>
        [DisplayName("DateCreated")]
        public string DateCreated { get; set; }
        /// <summary>
        /// 涂油日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("涂油日期")]
        public string 涂油日期 { get; set; }
        /// <summary>
        /// 失效天数
        /// </summary>
        /// <returns></returns>
        [DisplayName("失效天数")]
        public string 失效天数 { get; set; }

        /// <summary>
        /// 是否关闭
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否关闭")]
        public string 是否关闭 { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }

        /// <summary>
        /// 已包装
        /// </summary>
        /// <returns></returns>
        [DisplayName("已包装")]
        public string 已包装 { get; set; }
        /// <summary>
        /// QA涂油抽检
        /// </summary>
        /// <returns></returns>
        [DisplayName("QA涂油抽检")]
        public string QA涂油抽检 { get; set; }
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