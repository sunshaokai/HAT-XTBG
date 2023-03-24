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
    /// 车辆档案
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.21 10:08</date>
    /// </author>
    /// </summary>
    [Description("OA_AutomobileArchives[OA_AutomobileArchives]")]
    [PrimaryKey("AmaId")]
    public class OA_AutomobileArchives : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 车辆档案
        /// </summary>
        /// <returns></returns>
        [DisplayName("车辆档案")]
        public string AmaId { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        /// <returns></returns>
        [DisplayName("车牌号")]
        public string LicensePlateNum { get; set; }
        /// <summary>
        /// 车辆品牌
        /// </summary>
        /// <returns></returns>
        [DisplayName("车辆品牌")]
        public string VehicleBrand { get; set; }
        /// <summary>
        /// 车辆型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("车辆型号")]
        public string VehicleModel { get; set; }
        /// <summary>
        /// 车辆颜色
        /// </summary>
        /// <returns></returns>
        [DisplayName("车辆颜色")]
        public string VehicleColor { get; set; }
        /// <summary>
        /// 座位数
        /// </summary>
        /// <returns></returns>
        [DisplayName("座位数")]
        public int? SeatNum { get; set; }
        /// <summary>
        /// 发动机号
        /// </summary>
        /// <returns></returns>
        [DisplayName("发动机号")]
        public string EngineNum { get; set; }
        /// <summary>
        /// 车架号
        /// </summary>
        /// <returns></returns>
        [DisplayName("车架号")]
        public string FrameNum { get; set; }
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
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remarks { get; set; }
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
        /// 行驶公里数
        /// </summary>
        /// <returns></returns>
        [DisplayName("行驶公里数")]
        public int? Travelkilometer { get; set; }
        /// <summary>
        /// 保险到期日
        /// </summary>
        /// <returns></returns>
        [DisplayName("保险到期日")]
        public DateTime? InsuranceMaturityDate { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.AmaId = CommonHelper.GetGuid;
            this.CreateDate = Convert.ToDateTime(DateTime.Now);
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.AmaId = KeyValue;
        }
        #endregion
    }
}