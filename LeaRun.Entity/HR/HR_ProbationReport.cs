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
    /// HR_ProbationReport[HR_ProbationReport]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.17 13:55</date>
    /// </author>
    /// </summary>
    [Description("HR_ProbationReport[HR_ProbationReport]")]
    [PrimaryKey("id")]
    public class HR_ProbationReport : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工号")]
        public string Code { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门")]
        public string Department { get; set; }
        /// <summary>
        /// 职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位")]
        public string Position { get; set; }
        /// <summary>
        /// 到职日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("到职日期")]
        public DateTime? Dateavailable { get; set; }
        /// <summary>
        /// 申请转正日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请转正日期")]
        public DateTime? Correction { get; set; }
        /// <summary>
        /// 1.是否了解工作职责，请描述本职岗位的工作职责
        /// </summary>
        /// <returns></returns>
        [DisplayName("1.是否了解工作职责，请描述本职岗位的工作职责")]
        public string Operatingduty { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string StandardOne { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string StandardTwo { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string StandardThree { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string StandardFour { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string StandardFive { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string StandardSix { get; set; }
        /// <summary>
        /// 评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价")]
        public string EvaluateOne { get; set; }
        /// <summary>
        /// 评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价")]
        public string EvaluateTwo { get; set; }
        /// <summary>
        /// 评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价")]
        public string EvaluateThree { get; set; }
        /// <summary>
        /// 评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价")]
        public string EvaluateFour { get; set; }
        /// <summary>
        /// 评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价")]
        public string EvaluateFive { get; set; }
        /// <summary>
        /// 评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价")]
        public string EvaluateSix { get; set; }
        /// <summary>
        /// 3.你对自己在试用期间工作成就及重大改进事项中，残留哪些问题需待改进？
        /// </summary>
        /// <returns></returns>
        [DisplayName("3.你对自己在试用期间工作成就及重大改进事项中，残留哪些问题需待改进？")]
        public string Improvement { get; set; }
        /// <summary>
        /// 3.在完成工作任务的过程中，你觉得哪些地方可以改进？
        /// </summary>
        /// <returns></returns>
        [DisplayName("3.在完成工作任务的过程中，你觉得哪些地方可以改进？")]
        public string Improvement1 { get; set; }
        /// <summary>
        /// 4.对公司愿景&战略及整体经营上有何建议事项？
        /// </summary>
        /// <returns></returns>
        [DisplayName("4.对公司愿景&战略及整体经营上有何建议事项？")]
        public string Recommendations { get; set; }
        /// <summary>
        /// 5.为提升个人现有工作绩效，你需要哪些训练或帮助？
        /// </summary>
        /// <returns></returns>
        [DisplayName("5.为提升个人现有工作绩效，你需要哪些训练或帮助？")]
        public string Training { get; set; }
        /// <summary>
        /// 6.请为自己在试用期间的表现综合评分：
        /// </summary>
        /// <returns></returns>
        [DisplayName("6.请为自己在试用期间的表现综合评分：")]
        public string Score { get; set; }
        /// <summary>
        /// 直属主管评价及建议
        /// </summary>
        /// <returns></returns>
        [DisplayName("直属主管评价及建议")]
        public string ZGEvaluate { get; set; }
        /// <summary>
        /// 主管签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管签字")]
        public string ZGautograph { get; set; }
        /// <summary>
        /// 部门经理评价及建议
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门经理评价及建议")]
        public string JLEvaluate { get; set; }
        /// <summary>
        /// 经理签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("经理签字")]
        public string JLautograph { get; set; }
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