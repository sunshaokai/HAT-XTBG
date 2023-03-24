using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity
{
    [Description("EM_Equipment[消防巡检-设备表]")]
    [PrimaryKey("id")]
    public class EM_InspectionPlanDistributionPoint : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }


        /// <summary>
        /// 巡检计划id
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检计划id")]
        public string inspectionplanid { get; set; }
        /// <summary>
        /// 巡检单id
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检单id")]
        public string inspectionplandistributionid { get; set; }
        /// <summary>
        /// 巡查点id
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡查点id")]
        public string inspectionpointid { get; set; }

        /// <summary>
        /// 巡查点id
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否检查 1 已检 2未检")]
        public string isCheck { get; set; }
        //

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
            this.createdate = DateTime.Now;
            this.createuserid = ManageProvider.Provider.Current().UserId;
            this.createusername = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}
