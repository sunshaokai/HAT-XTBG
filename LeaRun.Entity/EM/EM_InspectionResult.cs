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
    /// EM_InspectionResult[消防巡检-巡检结果]
    /// </summary>
    [Description("EM_InspectionResult[消防巡检-巡检结果]")]
    [PrimaryKey("id")]
    public class EM_InspectionResult : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 设备编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备编码")]
        public string equipmentid { get; set; }
        /// <summary>
        /// 巡检计划编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检计划编码")]
        public string inspectionplanid { get; set; }
        /// <summary>
        /// 巡查点编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡查点编码")]
        public string inspectionpointid { get; set; }

        /// <summary>
        /// 巡查点编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡查单id")]
        public string inspectionplandistributionid { get; set; }
        /// <summary>
        /// 巡查单巡检点id
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡查单巡检点id")]
        public string inspectionplandistributionpointid { get; set; }
       
        /// <summary>
        /// 不合格项
        /// </summary>
        /// <returns></returns>
        [DisplayName("不合格项")]
        public string unqualifieditem { get; set; }
        /// <summary>
        /// 巡检时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检时间")]
        public DateTime? inspectiontime { get; set; }
        /// <summary>
        /// 巡检人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检人员")]
        public string userid { get; set; }
        /// <summary>
        /// 设备状态1正常，3异常，2未检
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备状态1正常，3异常，2未检")]
        public string isCheck { get; set; }
        /// <summary>
        /// 是否需要整改0无需整改，1整改
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否需要整改0无需整改，1整改")]
        public string isrectification { get; set; }

        /// <summary>
        /// 整改意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改意见")]
        public string isrectificationopinions { get; set; }

        /// <summary>
        /// 整改说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("整改说明")]
        public string isrectificationdescription { get; set; }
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