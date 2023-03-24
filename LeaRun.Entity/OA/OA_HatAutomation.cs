using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity.OA
{
    /// <summary> 
    /// OA_HatAutomation[OA_HatAutomation] 
    /// <author> 
    ///     <name>kyle.sun</name> 
    ///     <date>2019.02.26 13:40</date> 
    /// </author> 
    /// </summary> 
    [Description("OA_HatAutomation[OA_HatAutomation]")]
    [PrimaryKey("id")]
    public class OA_HatAutomation : BaseEntity
    {
        #region 获取/设置 字段值 
        /// <summary> 
        /// id 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary> 
        /// 箱单号/送货单号 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("箱单号/送货单号")]
        public string PL { get; set; }
        /// <summary> 
        /// 发货单号 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("发货单号")]
        public string Delivery { get; set; }
        /// <summary> 
        /// 客户 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("客户")]
        public string Client { get; set; }
        /// <summary> 
        /// 销售订单号 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("销售订单号")]
        public string SO { get; set; }
        /// <summary> 
        /// 采购单号 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("采购单号")]
        public string PO { get; set; }
        /// <summary> 
        /// 产品件号 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("产品件号")]
        public string HATPC { get; set; }
        /// <summary> 
        /// sfile 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("sfile")]
        public string sfile { get; set; }
        /// <summary> 
        /// 产品名称 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("产品名称")]
        public string Item { get; set; }
        /// <summary> 
        /// 发货数量 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("发货数量")]
        public int? Qty { get; set; }
        /// <summary> 
        /// 年月 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("年月")]
        public int? Time { get; set; }
        /// <summary> 
        /// 发货日期 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("发货日期")]
        public DateTime? DeliveryDate { get; set; }
        /// <summary> 
        /// 客户件码 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("客户件码")]
        public string CustomerPN { get; set; }
        /// <summary> 
        /// 快递单号 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("快递单号")]
        public string Tracking { get; set; }
        /// <summary> 
        /// 总重量 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("总重量")]
        public string WeightKg { get; set; }
        /// <summary> 
        /// 总体积 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("总体积")]
        public string Volume { get; set; }
        /// <summary> 
        /// 物流/快递公司名称 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("物流/快递公司名称")]
        public string Shipper { get; set; }
        /// <summary> 
        /// 有无随货文件 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("有无随货文件")]
        public string YwFile { get; set; }
        /// <summary> 
        /// 状态 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary> 
        /// 照片 
        /// </summary> 
        /// <returns></returns> 
        [DisplayName("zp")]
        public string zp { get; set; }

        #region 出货确认清单
        [DisplayName("CHNR1")]
        public string CHNR1 { get; set; }
        [DisplayName("CHNR2")]
        public string CHNR2 { get; set; }
        [DisplayName("CHNR3")]
        public string CHNR3 { get; set; }
        [DisplayName("CHNR4")]
        public string CHNR4 { get; set; }
        [DisplayName("CHNR5")]
        public string CHNR5 { get; set; }
        [DisplayName("CHNR6")]
        public string CHNR6 { get; set; }
        [DisplayName("CHNR7")]
        public string CHNR7 { get; set; }
        [DisplayName("CHNR8")]
        public string CHNR8 { get; set; }
        [DisplayName("CHNR9")]
        public string CHNR9 { get; set; }
        [DisplayName("CHNR10")]
        public string CHNR10 { get; set; }
        [DisplayName("CHNR11")]
        public string CHNR11 { get; set; }
        [DisplayName("CHNR12")]
        public string CHNR12 { get; set; }
        [DisplayName("CHNR13")]
        public string CHNR13 { get; set; }
        [DisplayName("CHNR14")]
        public string CHNR14 { get; set; }
        [DisplayName("CHNR15")]
        public string CHNR15 { get; set; }
        [DisplayName("CHNR16")]
        public string CHNR16 { get; set; }

        [DisplayName("CHNRQR1")]
        public string CHNRQR1 { get; set; }
        [DisplayName("CHNRQR2")]
        public string CHNRQR2 { get; set; }
        [DisplayName("CHNRQR3")]
        public string CHNRQR3 { get; set; }
        [DisplayName("CHNRQR4")]
        public string CHNRQR4 { get; set; }
        [DisplayName("CHNRQR5")]
        public string CHNRQR5 { get; set; }
        [DisplayName("CHNRQR6")]
        public string CHNRQR6 { get; set; }
        [DisplayName("CHNRQR7")]
        public string CHNRQR7 { get; set; }
        [DisplayName("CHNRQR8")]
        public string CHNRQR8 { get; set; }
        [DisplayName("CHNRQR9")]
        public string CHNRQR9 { get; set; }
        [DisplayName("CHNRQR10")]
        public string CHNRQR10 { get; set; }
        [DisplayName("CHNRQR11")]
        public string CHNRQR11 { get; set; }
        [DisplayName("CHNRQR12")]
        public string CHNRQR12 { get; set; }
        [DisplayName("CHNRQR13")]
        public string CHNRQR13 { get; set; }
        [DisplayName("CHNRQR14")]
        public string CHNRQR14 { get; set; }
        [DisplayName("CHNRQR15")]
        public string CHNRQR15 { get; set; }
        [DisplayName("CHNRQR16")]
        public string CHNRQR16 { get; set; }

        [DisplayName("CHNRQRUserName")]
        public string CHNRQRUserName { get; set; }
        [DisplayName("CHNRQRDateTime")]
        public DateTime? CHNRQRDateTime { get; set; }
        #endregion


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
