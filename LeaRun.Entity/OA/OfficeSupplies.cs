using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("OfficeSupplies[OfficeSupplies]")]
    [PrimaryKey("id")]
    public class OfficeSupplies: BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 申请单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请单号")]
        public string BGrequestNo { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请日期")]
        public string BGTime { get; set; }
        /// <summary>
        /// 申请工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请工号")]
        public string BGCode { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人")]
        public string BGName { get; set; }
        /// <summary>
        /// 需求部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("需求部门")]
        public string BGdemand { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string BGCostcenter { get; set; }
        /// <summary>
        /// 月度预算
        /// </summary>
        /// <returns></returns>
        [DisplayName("月度预算")]
        public string BGMonthlybudget { get; set; }
        /// <summary>
        /// 主管驳回原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管驳回原因")]
        public string ZGbhyy { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string ZGState { get; set; }


        #region 扩展字段名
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
