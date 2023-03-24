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
    /// OA_ApplicationCar[OA_ApplicationCar]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.21 17:13</date>
    /// </author>
    /// </summary>
    [Description("OA_ApplicationCar[OA_ApplicationCar]")]
    [PrimaryKey("AcId")]
    public class OA_ApplicationCar : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 用车申请
        /// </summary>
        /// <returns></returns>
        [DisplayName("用车申请")]
        public string AcId { get; set; }
        /// <summary>
        /// 用车开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("用车开始时间")]
        public DateTime? ApplicationStartDate { get; set; }
        /// <summary>
        /// 用车结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("用车结束时间")]
        public DateTime? ApplicationEndDate { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        /// <returns></returns>
        [DisplayName("标题")]
        public string Title { get; set; }
        /// <summary>
        /// 用车事由
        /// </summary>
        /// <returns></returns>
        [DisplayName("用车事由")]
        public string CarCause { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remarks { get; set; }
        /// <summary>
        /// 公司id
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司id")]
        public string CompanyId { get; set; }
        /// <summary>
        /// 部门id
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门id")]
        public string DepartmentId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否已经派车")]
        public int? IsSendCar { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.AcId = CommonHelper.GetGuid;
            this.CreateDate = Convert.ToDateTime(DateTime.Now);
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
                    }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.AcId = KeyValue;
                                            }
        #endregion
    }
}