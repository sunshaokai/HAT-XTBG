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
    /// HR_MAchievements[HR_MAchievements]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.06 16:25</date>
    /// </author>
    /// </summary>
    [Description("HR_MAchievements[HR_MAchievements]")]
    [PrimaryKey("id")]
    public class HR_MAchievements : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("岗位")]
        public string Position { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工号")]
        public string Code { get; set; }
        /// <summary>
        /// 入职日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("入职日期")]
        public DateTime? EntryTime { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门")]
        public string DepartmentName { get; set; }
        /// <summary>
        /// 直属主管
        /// </summary>
        /// <returns></returns>
        [DisplayName("直属主管")]
        public string LeaderName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始时间")]
        public DateTime? Starttime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束时间")]
        public DateTime? Endtime { get; set; }
        /// <summary>
        /// 第一阶段性评估鉴定
        /// </summary>
        /// <returns></returns>
        [DisplayName("第一阶段性评估鉴定")]
        public string AssessmentOne { get; set; }
        /// <summary>
        /// 第二阶段性评估鉴定
        /// </summary>
        /// <returns></returns>
        [DisplayName("第二阶段性评估鉴定")]
        public string AssessmentTwo { get; set; }
        /// <summary>
        /// 第三阶段性评估鉴定
        /// </summary>
        /// <returns></returns>
        [DisplayName("第三阶段性评估鉴定")]
        public string AssessmentThree { get; set; }
        /// <summary>
        /// 第一评估时间点
        /// </summary>
        /// <returns></returns>
        [DisplayName("第一评估时间点")]
        public DateTime? Onemonth { get; set; }
        /// <summary>
        /// 第二评估时间点
        /// </summary>
        /// <returns></returns>
        [DisplayName("第二评估时间点")]
        public DateTime? Twomonth { get; set; }
        /// <summary>
        /// 第三评估时间点
        /// </summary>
        /// <returns></returns>
        [DisplayName("第三评估时间点")]
        public DateTime? Threemonth { get; set; }
        /// <summary>
        /// 主管签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管签字")]
        public string ZGSign { get; set; }
        /// <summary>
        /// 主管签字日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管签字日期")]
        public DateTime? ZGSignTime { get; set; }
        /// <summary>
        /// 员工签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工签字")]
        public string ygSign { get; set; }
        /// <summary>
        /// 员工签字日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工签字日期")]
        public DateTime? ygSignTime { get; set; }
        /// <summary>
        /// 人力资源部意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("人力资源部意见")]
        public string Ministryopinion { get; set; }
        /// <summary>
        /// 人力资源部签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("人力资源部签字")]
        public string RLSign { get; set; }
        /// <summary>
        /// 人力资源部签字日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("人力资源部签字日期")]
        public DateTime? RLSignTime { get; set; }
        /// <summary>
        /// 工厂厂长意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("工厂厂长意见")]
        public string manageropinion { get; set; }
        /// <summary>
        /// 厂长签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("厂长签字")]
        public string CZSign { get; set; }
        /// <summary>
        /// 厂长签字日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("厂长签字日期")]
        public DateTime? CZSignTime { get; set; }
        /// <summary>
        /// CEO意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEO意见")]
        public string CEOopinion { get; set; }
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