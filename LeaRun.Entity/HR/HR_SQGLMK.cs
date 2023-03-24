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
    /// HR_SQGLMK[HR_SQGLMK]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.25 09:40</date>
    /// </author>
    /// </summary>
    [Description("HR_SQGLMK[HR_SQGLMK]")]
    [PrimaryKey("id")]
    public class HR_SQGLMK : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public string id { get; set; }
        /// <summary>
        /// 所属公司
        /// </summary>
        /// <returns></returns>
        [DisplayName("所属公司")]
        public string Affiliatedcompany { get; set; }
        /// <summary>
        /// 申请部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请部门ID")]
        public string ApdId { get; set; }
        /// <summary>
        /// 申请部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请部门")]
        public string Apd { get; set; }
        /// <summary>
        /// 增补人员岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("增补人员岗位")]
        public string Staffpost { get; set; }
        /// <summary>
        /// 职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位")]
        public string Position { get; set; }
        /// <summary>
        /// 年度部门人事预算
        /// </summary>
        /// <returns></returns>
        [DisplayName("年度部门人事预算")]
        public string Budget { get; set; }
        /// <summary>
        /// 年初至今部门人事实际支出
        /// </summary>
        /// <returns></returns>
        [DisplayName("年初至今部门人事实际支出")]
        public string Pay { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string Costcenter { get; set; }
        /// <summary>
        /// 年度编制人数
        /// </summary>
        /// <returns></returns>
        [DisplayName("年度编制人数")]
        public int? Anpeople { get; set; }
        /// <summary>
        /// 岗位现有人数
        /// </summary>
        /// <returns></returns>
        [DisplayName("岗位现有人数")]
        public int? Etgpeople { get; set; }
        /// <summary>
        /// 申请人数
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人数")]
        public int? Altpeople { get; set; }
        /// <summary>
        /// 申请是由
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请事由")]
        public string Altmade { get; set; }
        /// <summary>
        /// 年薪（税前）：人民币 
        /// </summary>
        /// <returns></returns>
        [DisplayName("年薪（税前）：人民币 ")]
        public string Salary { get; set; }
        /// <summary>
        /// 两年内培训投资: 人民币
        /// </summary>
        /// <returns></returns>
        [DisplayName("两年内培训投资: 人民币")]
        public string Train { get; set; }
        /// <summary>
        /// 期望带来增长金额：第一年：人民币
        /// </summary>
        /// <returns></returns>
        [DisplayName("期望带来增长金额：第一年：人民币")]
        public string IncreasedAmount { get; set; }
        /// <summary>
        /// 第二年：人民币
        /// </summary>
        /// <returns></returns>
        [DisplayName("第二年：人民币")]
        public string IncreasedAmountNew { get; set; }
        /// <summary>
        /// 岗位工作描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("岗位工作描述")]
        public string Jobdescription { get; set; }
        /// <summary>
        /// 教育背景
        /// </summary>
        /// <returns></returns>
        [DisplayName("教育背景")]
        public string education { get; set; }
        /// <summary>
        /// 工作经验
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作经验")]
        public string experience { get; set; }
        /// <summary>
        /// 技能要求
        /// </summary>
        /// <returns></returns>
        [DisplayName("技能要求")]
        public string SkillRqt { get; set; }
        /// <summary>
        /// 性格要求
        /// </summary>
        /// <returns></returns>
        [DisplayName("性格要求")]
        public string characterRqt { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请日期")]
        public DateTime? Applydate { get; set; }
        /// <summary>
        /// 需求日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("需求日期")]
        public DateTime? demanddate { get; set; }

        /// <summary>
        /// 预计到岗日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("预计到岗日期")]
        public string yjdgtime { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人ID")]
        public string AptId { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人")]
        public string Apt { get; set; }
        /// <summary>
        ///HR审核
        /// </summary>
        /// <returns></returns>
        [DisplayName("HR审核")]
        public string HRexamine { get; set; }
        /// <summary>
        /// 批准人
        /// </summary>
        /// <returns></returns>
        [DisplayName("批准人")]
        public string Approver { get; set; }

        /// <summary>
        ///预计时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("预计时间")]
        public string yjtime { get; set; }
        /// <summary>
        ///实际到岗
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际到岗")]
        public string sjdg { get; set; }
        /// <summary>
        ///人数
        /// </summary>
        /// <returns></returns>
        [DisplayName("人数")]
        public string numrs { get; set; }
        /// <summary>
        ///备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string bztext { get; set; }
        /// <summary>
        ///状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string ztstate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string cwsh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string yj { get; set; }
        /// <summary>
        /// 批准人
        /// </summary>
        /// <returns></returns>
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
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