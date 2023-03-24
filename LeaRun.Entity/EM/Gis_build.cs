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
    /// Gis_build[Gis地图]
    /// </summary>
    [Description("Gis_build[Gis地图]")]
    [PrimaryKey("id")]
    public class Gis_build : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 楼宇、楼层、设备编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("楼宇、楼层、设备编码")]
        public string buildcode { get; set; }
        /// <summary>
        /// 楼宇、楼层、设备名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("楼宇、楼层、设备名称")]
        public string buildname { get; set; }
        /// <summary>
        /// 楼宇、楼层、设备x坐标
        /// </summary>
        /// <returns></returns>
        [DisplayName("楼宇、楼层、设备x坐标")]
        public string buildx { get; set; }
        /// <summary>
        /// 楼宇、楼层、设备y坐标
        /// </summary>
        /// <returns></returns>
        [DisplayName("楼宇、楼层、设备y坐标")]
        public string buildy { get; set; }
        /// <summary>
        ///markerx
        /// </summary>
        /// <returns></returns>
        [DisplayName("markerx")]
        public string pointx { get; set; }
        /// <summary>
        ///markery
        /// </summary>
        /// <returns></returns>
        [DisplayName("markery")]
        public string pointy { get; set; }
        /// <summary>
        /// 设备类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备类别")]
        public string equipmenttype { get; set; }
        /// <summary>
        /// 楼宇、楼层、设备备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("楼宇、楼层、设备备注")]
        public string buildremark { get; set; }
        /// <summary>
        /// 楼宇、楼层、设备父级编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("楼宇、楼层、设备父级编码")]
        public string parentid { get; set; }
        /// <summary>
        ///  build
        /// </summary>
        /// <returns></returns>
        [DisplayName(" buildsort")]
        public string buildsort { get; set; }
        /// <summary>
        /// 1楼宇、2楼层、3设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("0地图、1楼宇、2楼层、3设备")]
        public string buildtype { get; set; }
        /// <summary>
        /// 地图编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("地图编码")]
        public string mapid { get; set; }
        /// <summary>
        /// 地图名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("地图名称")]
        public string mapname { get; set; }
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