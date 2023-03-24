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
    /// OA_GYSCPXX[OA_GYSCPXX]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.10 09:50</date>
    /// </author>
    /// </summary>
    [Description("OA_GYSCPXX[OA_GYSCPXX]")]
    [PrimaryKey("id")]
    public class OA_GYSCPXX : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 供应商名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("供应商名称")]
        public string SupplierName { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("供应商代码")]
        public string SupplierCode { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("产品名称")]
        public string ItemName { get; set; }
        /// <summary>
        /// 供应商件号
        /// </summary>
        /// <returns></returns>
        [DisplayName("供应商件号")]
        public string Suppliernumber { get; set; }
        /// <summary>
        /// 涡轮增压器P/N
        /// </summary>
        /// <returns></returns>
        [DisplayName("涡轮增压器P/N")]
        public string TurboPart { get; set; }
        /// <summary>
        /// 涡轮增压器平台号
        /// </summary>
        /// <returns></returns>
        [DisplayName("涡轮增压器平台号")]
        public string TurboModel { get; set; }
        /// <summary>
        /// 特点描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("特点描述")]
        public string Description { get; set; }
        /// <summary>
        /// 最小起订量
        /// </summary>
        /// <returns></returns>
        [DisplayName("最小起订量")]
        public string MOQ { get; set; }
        /// <summary>
        /// 交期
        /// </summary>
        /// <returns></returns>
        [DisplayName("交期")]
        public DateTime? LeadTime { get; set; }
        /// <summary>
        /// 其他重要参数
        /// </summary>
        /// <returns></returns>
        [DisplayName("其他重要参数")]
        public string Parameters { get; set; }
        /// <summary>
        /// 适用车型
        /// </summary>
        /// <returns></returns>
        [DisplayName("适用车型")]
        public string CarModel { get; set; }
        /// <summary>
        /// 材质
        /// </summary>
        /// <returns></returns>
        [DisplayName("材质")]
        public string Meterial { get; set; }
        /// <summary>
        /// 照片
        /// </summary>
        /// <returns></returns>
        [DisplayName("照片")]
        public string zp { get; set; }
        /// <summary>
        /// CHRA号
        /// </summary>
        /// <returns></returns>
        [DisplayName("CHRA号")]
        public string ChraNo { get; set; }
        /// <summary>
        /// 冷却方式
        /// </summary>
        /// <returns></returns>
        [DisplayName("冷却方式")]
        public string Coolingstyle { get; set; }
        /// <summary>
        /// 发动机能源
        /// </summary>
        /// <returns></returns>
        [DisplayName("发动机能源")]
        public string Fuel { get; set; }
        /// <summary>
        /// 分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("分类")]
        public string classification { get; set; }
        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// CreateUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserId")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// ModifyUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserId")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserName")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}