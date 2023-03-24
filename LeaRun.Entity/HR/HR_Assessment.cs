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
    /// HR_Assessment[HR_Assessment]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.10 10:35</date>
    /// </author>
    /// </summary>
    [Description("HR_Assessment[HR_Assessment]")]
    [PrimaryKey("id")]
    public class HR_Assessment : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 试用人员姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("试用人员姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("岗位")]
        public string Post { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工号")]
        public string Worknumber { get; set; }
        /// <summary>
        /// 入职日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("入职日期")]
        public DateTime? EntryDate { get; set; }
        /// <summary>
        /// 试用部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("试用部门")]
        public string Trialdepartment { get; set; }
        /// <summary>
        /// 直接主管
        /// </summary>
        /// <returns></returns>
        [DisplayName("直接主管")]
        public string Reportsto { get; set; }
        /// <summary>
        /// 考核日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("考核日期")]
        public DateTime? AssessmentDate { get; set; }
        /// <summary>
        /// 1. 是否合群？
        /// </summary>
        /// <returns></returns>
        [DisplayName("1. 是否合群？")]
        public string QGroups { get; set; }
        /// <summary>
        /// 2. 是否没有违纪违规？
        /// </summary>
        /// <returns></returns>
        [DisplayName("2. 是否没有违纪违规？")]
        public string QIrregularities { get; set; }
        /// <summary>
        /// 3. 工作具有主动性积极性？
        /// </summary>
        /// <returns></returns>
        [DisplayName("3. 工作具有主动性积极性？")]
        public string QEnthusiasm { get; set; }
        /// <summary>
        /// 4. 是否展示学习能力和意愿？
        /// </summary>
        /// <returns></returns>
        [DisplayName("4. 是否展示学习能力和意愿？")]
        public string QAbility { get; set; }
        /// <summary>
        /// 5. 是否有独立思考能力？
        /// </summary>
        /// <returns></returns>
        [DisplayName("5. 是否有独立思考能力？")]
        public string QReflection { get; set; }
        /// <summary>
        /// 直线主管评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("直线主管评分")]
        public string ZGroups { get; set; }
        /// <summary>
        /// 直线主管评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("直线主管评分")]
        public string ZIrregularities { get; set; }
        /// <summary>
        /// 直线主管评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("直线主管评分")]
        public string ZEnthusiasm { get; set; }
        /// <summary>
        /// 直线主管评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("直线主管评分")]
        public string ZAbility { get; set; }
        /// <summary>
        /// 直线主管评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("直线主管评分")]
        public string ZReflection { get; set; }
        /// <summary>
        /// 人事部评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事部评分")]
        public string RGroups { get; set; }
        /// <summary>
        /// 人事部评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事部评分")]
        public string RIrregularities { get; set; }
        /// <summary>
        /// 人事部评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事部评分")]
        public string REnthusiasm { get; set; }
        /// <summary>
        /// 人事部评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事部评分")]
        public string RAbility { get; set; }
        /// <summary>
        /// 人事部评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事部评分")]
        public string Rreflection { get; set; }
        /// <summary>
        /// 得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分")]
        public string Groupsva { get; set; }
        /// <summary>
        /// 得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分")]
        public string Irregularities { get; set; }
        /// <summary>
        /// 得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分")]
        public string Enthusiasm { get; set; }
        /// <summary>
        /// 得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分")]
        public string Ability { get; set; }
        /// <summary>
        /// 得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分")]
        public string Reflection { get; set; }
        /// <summary>
        /// 得分(%)
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分(%)")]
        public string GroupsvaB { get; set; }
        /// <summary>
        /// 得分(%)
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分(%)")]
        public string IrregularitiesB { get; set; }
        /// <summary>
        /// 得分(%)
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分(%)")]
        public string EnthusiasmB { get; set; }
        /// <summary>
        /// 得分(%)
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分(%)")]
        public string AbilityB { get; set; }
        /// <summary>
        /// 得分(%)
        /// </summary>
        /// <returns></returns>
        [DisplayName("得分(%)")]
        public string ReflectionB { get; set; }
        /// <summary>
        /// 最高可得总分 =
        /// </summary>
        /// <returns></returns>
        [DisplayName("最高可得总分 =")]
        public string QTotalscore { get; set; }
        /// <summary>
        /// 总得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("总得分")]
        public string Totalscore { get; set; }
        /// <summary>
        /// 总得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("总得分")]
        public string TotalscoreB { get; set; }
        /// <summary>
        /// 直线主管签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("直线主管签字")]
        public string ZGSign { get; set; }
        /// <summary>
        /// 签字日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字日期")]
        public DateTime? ZGSignDate { get; set; }
        /// <summary>
        /// 人事签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事签字")]
        public string RSign { get; set; }
        /// <summary>
        /// 签字日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字日期")]
        public DateTime? RSignDate { get; set; }
        /// <summary>
        /// CEO签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEO签字")]
        public string CEOSign { get; set; }
        /// <summary>
        /// CEO审批结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEO审批结果")]
        public string CEOResult { get; set; }
        /// <summary>
        /// 签字日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字日期")]
        public DateTime? CEOSignDate { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string State { get; set; }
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