//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// EM_EquipmentModel[消防巡检-设备表]
    /// </summary>
    [Description("EM_EquipmentModel[消防巡检-设备表]")]
    [PrimaryKey("id")]
    public class EM_EquipmentModel : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备名称")]
        public string equipmentname { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备型号")]
        public string equipmentmodel { get; set; }
        /// <summary>
        /// 设备规格
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备规格")]
        public string equipmentspecifications { get; set; }
        /// <summary>
        /// 设备品牌
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备品牌")]
        public string equipmentbrand { get; set; }
        /// <summary>
        /// 设备价格
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备价格")]
        public decimal? equipmentmoney { get; set; }
        /// <summary>
        /// 设备厂商
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备厂商")]
        public string equipmentmanufacturers { get; set; }
        /// <summary>
        /// 供货单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("供货单位")]
        public string supplyunit { get; set; }
        /// <summary>
        /// 出厂日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("出厂日期")]
        public DateTime? productiondate { get; set; }
        /// <summary>
        /// 购买日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("购买日期")]
        public DateTime? buydate { get; set; }
        /// <summary>
        /// 到期日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("到期日期")]
        public DateTime? maturitydate { get; set; }
        /// <summary>
        /// 提前提醒
        /// </summary>
        /// <returns></returns>
        [DisplayName("提前提醒")]
        public string earlywarning { get; set; }
        /// <summary>
        /// 放置地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("放置地点")]
        public string place { get; set; }
        /// <summary>
        /// 维修日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("维修日期")]
        public DateTime? maintenancedatewx { get; set; }
        /// <summary>
        /// 钢瓶日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("钢瓶日期")]
        public DateTime? cylinderdate { get; set; }
        /// <summary>
        /// 安装日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("安装日期")]
        public DateTime? instaldate { get; set; }
        /// <summary>
        /// 维修单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("维修单位")]
        public string maintenanceunitwx { get; set; }
        /// <summary>
        /// 内部编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("内部编号")]
        public string internalnumber { get; set; }
        /// <summary>
        /// 维修单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("维修单位")]
        public string maintenanceunitby { get; set; }
        /// <summary>
        /// 保养日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("保养日期")]
        public DateTime? maintenancedateby { get; set; }
        /// <summary>
        /// 校区
        /// </summary>
        /// <returns></returns>
        [DisplayName("校区")]
        public string schoolid { get; set; }
        /// <summary>
        /// 建筑物
        /// </summary>
        /// <returns></returns>
        [DisplayName("建筑物")]
        public string buildingid { get; set; }
        /// <summary>
        /// 楼层
        /// </summary>
        /// <returns></returns>
        [DisplayName("楼层")]
        public string floorid { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备类型")]
        public string equipmenttypeid { get; set; }
        /// <summary>
        /// 巡检点编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("逻辑巡检点编码")]
        public string logicinspectionpointid { get; set; }

        /// <summary>
        /// 巡检点编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检点编码")]
        public string inspectionpointid { get; set; }

        /// <summary>
        /// 设备大类
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备大类")]
        public string equipmentcategories { get; set; }
        /// <summary>
        /// 设备小类
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备小类")]
        public string equipmentcategory { get; set; }
        /// <summary>
        /// 设备数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备数量")]
        public string equipmentquantity { get; set; }
        /// <summary>
        /// 设备x坐标(相对于楼层)
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备x坐标(相对于楼层)")]
        public string equipmentx { get; set; }
        /// <summary>
        /// 设备y坐标(相对于楼层)
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备y坐标(相对于楼层)")]
        public string equipmenty { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? createdate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string createuserid { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string createusername { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? modifydate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string modifyuserid { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string modifyusername { get; set; }

        public List<EM_EquipmentSon> entityList { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.createdate = DateTime.Now;
            this.createuserid = ManageProvider.Provider.Current().UserId;
            this.createusername = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.modifydate = DateTime.Now;
            this.modifyuserid = ManageProvider.Provider.Current().UserId;
            this.modifyusername = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}