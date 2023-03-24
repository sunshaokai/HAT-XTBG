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
    /// HR_PayHD[HR_PayHD]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.06 16:30</date>
    /// </author>
    /// </summary>
    [Description("HR_PayHD[HR_PayHD]")]
    [PrimaryKey("id")]
    public class HR_PayHD : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 所属公司
        /// </summary>
        /// <returns></returns>
        [DisplayName("所属公司")]
        public string Acompany { get; set; }
        /// <summary>
        /// 是否接受offer
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否接受offer")]
        public string offer  { get; set; }
        /// <summary>
        /// 发布offer
        /// </summary>
        /// <returns></returns>
        [DisplayName("发布offer")]
        public string foffer { get; set; }
        /// <summary>
        /// 入职日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("入职日期")]
        public DateTime? Dateofentry { get; set; }
        /// <summary>
        /// 姓名ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名ID")]
        public string NameID { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 部门ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门ID")]
        public string DepartmentID { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门")]
        public string Department { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string Costcenter { get; set; }
        /// <summary>
        /// 直属主管
        /// </summary>
        /// <returns></returns>
        [DisplayName("直属主管")]
        public string Reportsto { get; set; }
        /// <summary>
        /// 薪酬类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("薪酬类型")]
        public string Typeofsalary { get; set; }
      
        /// <summary>
        /// 岗位名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("岗位名称")]
        public string Position { get; set; }
        /// <summary>
        /// 职位名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位名称")]
        public string Positionname { get; set; }
        /// <summary>
        /// 职位等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位等级")]
        public string Positiontype { get; set; }
        /// <summary>
        /// 工作地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作地点")]
        public string WorkingPlace { get; set; }
        /// <summary>
        /// 电脑配备
        /// </summary>
        /// <returns></returns>
        [DisplayName("电脑配备")]
        public string ComputerEquipment { get; set; }
        /// <summary>
        /// MIN
        /// </summary>
        /// <returns></returns>
        [DisplayName("MIN")]
        public string MIN { get; set; }
        /// <summary>
        /// MID
        /// </summary>
        /// <returns></returns>
        [DisplayName("MID")]
        public string MID { get; set; }
        /// <summary>
        /// MAX
        /// </summary>
        /// <returns></returns>
        [DisplayName("MAX")]
        public string MAX { get; set; }
        /// <summary>
        /// 基本工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("基本工资")]
        public string Basepay { get; set; }
        /// <summary>
        /// 绩效工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("绩效工资")]
        public string Meritpay { get; set; }
        /// <summary>
        /// 职务津贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("职务津贴")]
        public string Dutyallowance { get; set; }
        /// <summary>
        /// 各项补贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("各项补贴")]
        public string Varioussubsidies { get; set; }
        /// <summary>
        /// 税前月合计
        /// </summary>
        /// <returns></returns>
        [DisplayName("税前月合计")]
        public string Pretaxmonthly { get; set; }
        /// <summary>
        /// 基本工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("基本工资")]
        public string Basepayz { get; set; }
        /// <summary>
        /// 绩效工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("绩效工资")]
        public string Meritpayz { get; set; }
        /// <summary>
        /// 职务津贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("职务津贴")]
        public string Dutyallowancez { get; set; }
        /// <summary>
        /// 各项补贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("各项补贴")]
        public string Varioussubsidiesz { get; set; }
        /// <summary>
        /// 税前月合计
        /// </summary>
        /// <returns></returns>
        [DisplayName("税前月合计")]
        public string Pretaxmonthlyz { get; set; }
        /// <summary>
        /// 学历背景
        /// </summary>
        /// <returns></returns>
        [DisplayName("学历背景")]
        public string Background { get; set; }
        /// <summary>
        /// 工作经验
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作经验")]
        public string experience { get; set; }
        /// <summary>
        /// 专业水平
        /// </summary>
        /// <returns></returns>
        [DisplayName("专业水平")]
        public string levelp { get; set; }
        /// <summary>
        /// 外部市场供署
        /// </summary>
        /// <returns></returns>
        [DisplayName("外部市场供署")]
        public string demand { get; set; }
        /// <summary>
        /// 岗位紧急程度
        /// </summary>
        /// <returns></returns>
        [DisplayName("岗位紧急程度")]
        public string urgent { get; set; }
        /// <summary>
        /// 评价得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价得分")]
        public string Evaluationscore { get; set; }
        /// <summary>
        /// 税前年薪
        /// </summary>
        /// <returns></returns>
        [DisplayName("税前年薪")]
        public string annualsalary { get; set; }
        /// <summary>
        /// 公积金
        /// </summary>
        /// <returns></returns>
        [DisplayName("公积金")]
        public string Accumulationfund { get; set; }
        /// <summary>
        /// 以基数
        /// </summary>
        /// <returns></returns>
        [DisplayName("以基数")]
        public string Basenumber { get; set; }
        /// <summary>
        /// 合同期限
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同期限")]
        public string Contractperiod { get; set; }
        /// <summary>
        /// 试用期限
        /// </summary>
        /// <returns></returns>
        [DisplayName("试用期限")]
        public string ProbationPeriod { get; set; }
        /// <summary>
        /// HRID
        /// </summary>
        /// <returns></returns>
        [DisplayName("HRID")]
        public string ApproverID { get; set; }
        /// <summary>
        /// 批准人
        /// </summary>
        /// <returns></returns>
        [DisplayName("批准人")]
        public string Approver { get; set; }
        /// <summary>
        /// HR审批
        /// </summary>
        /// <returns></returns>
        [DisplayName("HR审批")]
        public string HRSP { get; set; }
        /// <summary>
        /// 主管ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管ID")]
        public string ZGID { get; set; }
        /// <summary>
        /// 用人部门负责人
        /// </summary>
        /// <returns></returns>
        [DisplayName("用人部门负责人")]
        public string ZG { get; set; }
        /// <summary>
        /// 用人部门审批
        /// </summary>
        /// <returns></returns>
        [DisplayName("用人部门审批")]
        public string ZGApprover { get; set; }
        /// <summary>
        /// 核准
        /// </summary>
        /// <returns></returns>
        [DisplayName("核准")]
        public string CEOName { get; set; }
        /// <summary>
        /// 工作制 
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作制")]
        public string Workingsystem { get; set; }
        /// <summary>
        /// 社保 
        /// </summary>
        /// <returns></returns>
        [DisplayName("社保")]
        public string socialsecurity { get; set; }
        /// <summary>
        /// 年度绩效奖金 
        /// </summary>
        /// <returns></returns>
        [DisplayName("年度绩效奖金")]
        public string Annualperformance { get; set; }
        /// <summary>
        /// CEO审核
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEO审核")]
        public string CEOApprover { get; set; }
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