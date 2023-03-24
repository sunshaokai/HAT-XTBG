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
    /// EM_InspectionPoint[消防巡检-巡检点]
    /// </summary>
    [Description("EM_InspectionPoint[消防巡检-巡检点]")]
    [PrimaryKey("id")]
    public class EM_InspectionPoint : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 巡检点名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检点名称")]
        public string inspectionpointname { get; set; }
        /// <summary>
        /// 巡检点地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检点地址")]
        public string inspectionpointaddress { get; set; }
        /// <summary>
        /// 巡检点大类
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检点大类")]
        public string inspectionpointdl { get; set; }
        /// <summary>
        /// 巡检点小类
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检点小类")]
        public string inspectionpointxl { get; set; }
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
        /// 巡检点x坐标
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检点x坐标")]
        public string pointx { get; set; }
        /// <summary>
        /// 巡检点y坐标
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检点y坐标")]
        public string pointy { get; set; }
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