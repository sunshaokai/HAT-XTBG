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
    /// EM_InspectionPlanDistribution[消防巡检-巡检计划分配]
    /// </summary>
    [Description("EM_InspectionPlanDistribution[消防巡检-巡检计划分配]")]
    [PrimaryKey("id")]
    public class EM_InspectionPlanDistribution : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 分配计划名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("分配计划名称")]
        public string distributionplanname { get; set; }
        /// <summary>
        /// 计划执行时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划执行时间")]
        public DateTime? planimplementdate { get; set; }
        /// <summary>
        /// 计划完成时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划完成时间")]
        public DateTime? plancompletedate { get; set; }
        /// <summary>
        /// 巡检计划编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检计划编码")]
        public string inspectionplanid { get; set; }
        /// <summary>
        /// 巡检人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检人员")]
        public string userid { get; set; }
        /// <summary>
        /// 协同巡检人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("协同巡检人员")]
        public string xtryuserid { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remarks { get; set; }

        /// <summary>
        /// 是否下载0未下载1已下载
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否下载")]
        public string isdownload { get; set; }

        /// <summary>
        /// 0未巡检1巡检中2已巡检
        /// </summary>
        /// <returns></returns>
        [DisplayName("0未巡检1巡检中2已巡检")]
        public string isinspection { get; set; }

        /// <summary>
        /// 下载时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("下载时间")]
        public DateTime? downtime { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("上传时间")]
        public DateTime? writetime { get; set; }

        /// <summary>
        /// 巡检注意事项
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检注意事项")]
        public string inspectionnotice { get; set; }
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