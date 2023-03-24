//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// OA_XFJL[下发记录监控表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.02 08:35</date>
    /// </author>
    /// </summary>
    [Description("OA_XFJL[下发记录监控表]")]
    [PrimaryKey("id")]
    public class OA_XFJL : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请日期")]
        public DateTime? ApplicationDate { get; set; }
        /// <summary>
        /// 申请人Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人Id")]
        public string applicationId { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人")]
        public string ApplicationName { get; set; }
        /// <summary>
        /// 需求部门ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("需求部门ID")]
        public string needSectionId { get; set; }
        /// <summary>
        /// 需求部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("需求部门")]
        public string NeedSection { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string CostCenter { get; set; }
   
        /// <summary>
        /// 申请原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请原因")]
        public string Cause { get; set; }
        /// <summary>
        /// 紧急
        /// </summary>
        /// <returns></returns>
        [DisplayName("紧急")]
        public string Urgency { get; set; }
        /// <summary>
        /// 紧急说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("紧急说明")]
        public string UrgencyExplain { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管核审")]
        public string Lead { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管id")]
        public string leaduserid { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("ks核审")]
        public string leadks { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("ksId")]
        public string leadksuserid { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("财务核审")]
        public string leadfince { get; set; }
        /// <summary>
        /// 主管核审
        /// </summary>
        /// <returns></returns>
        [DisplayName("财务Id")]
        public string leadfinceuserid { get; set; }
       
        /// <summary>
        /// 总价
        /// </summary>
        /// <returns></returns>
        [DisplayName("总价")]
        public decimal? sum { get; set; }
        /// <summary>
        /// 预算类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("预算类型")]
        public string BudgetTypes { get; set; }
        /// <summary>
        /// 厂商
        /// </summary>
        /// <returns></returns>
        [DisplayName("厂商")]
        public string cs { get; set; }
        /// <summary>
        /// 汇总审核
        /// </summary>
        /// <returns></returns>
        [DisplayName("已生成行政申购单")]
        public string scxzsgd { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string comment { get; set; }
        /// <summary>
        /// 到货日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("到货日期")]
        public DateTime? AOGDate { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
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