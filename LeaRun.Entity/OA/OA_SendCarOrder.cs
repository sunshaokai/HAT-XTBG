//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// OA_SendCarOrder[派车单]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.23 13:32</date>
    /// </author>
    /// </summary>
    [Description("OA_SendCarOrder[派车单]")]
    [PrimaryKey("ScoId")]
    public class OA_SendCarOrder : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 派车单
        /// </summary>
        /// <returns></returns>
        [DisplayName("派车单")]
        public string ScoId { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("编号")]
        public string SendCode { get; set; }
        /// <summary>
        /// 用车申请
        /// </summary>
        /// <returns></returns>
        [DisplayName("用车申请")]
        public string AcId { get; set; }
        /// <summary>
        /// 派车辆ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("派车辆ID")]
        public string AmaId { get; set; }
        /// <summary>
        /// 驾驶员ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("驾驶员ID")]
        public string DriverUserId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人")]
        public string CreateUserId { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.ScoId = CommonHelper.GetGuid;
            this.CreateDate = Convert.ToDateTime(DateTime.Now);
            this.CreateUserId = ManageProvider.Provider.Current().UserId;

        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ScoId = KeyValue;
                                            }
        #endregion
    }
}