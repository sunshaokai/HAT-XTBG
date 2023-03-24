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
    /// HR_YGXZ[HR_YGXZ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.15 15:47</date>
    /// </author>
    /// </summary>
    [Description("HR_YGXZ[HR_YGXZ]")]
    [PrimaryKey("id")]
    public class HR_YGXZ : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 员工编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工编码")]
        public string userid { get; set; }
        /// <summary>
        /// 员工姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工姓名")]
        public string username { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        /// <returns></returns>
        [DisplayName("年份")]
        public int? year { get; set; }
        /// <summary>
        /// 月份
        /// </summary>
        /// <returns></returns>
        [DisplayName("月份")]
        public int? month { get; set; }
        /// <summary>
        /// 基本工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("基本工资")]
        public decimal? jbgz { get; set; }
        /// <summary>
        /// 考核工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("考核工资")]
        public decimal? khgz { get; set; }
        /// <summary>
        /// 补贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("补贴")]
        public decimal? bt { get; set; }
        /// <summary>
        /// 社保缴费基数
        /// </summary>
        /// <returns></returns>
        [DisplayName("社保缴费基数")]
        public decimal? sbjfjs { get; set; }
        /// <summary>
        /// 单位养老保险
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位养老保险")]
        public decimal? dwyl { get; set; }
        /// <summary>
        /// 个人养老保险
        /// </summary>
        /// <returns></returns>
        [DisplayName("个人养老保险")]
        public decimal? gryl { get; set; }
        /// <summary>
        /// 单位医疗保险
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位医疗保险")]
        public decimal? dwylbx { get; set; }
        /// <summary>
        /// 个人医疗保险
        /// </summary>
        /// <returns></returns>
        [DisplayName("个人医疗保险")]
        public decimal? grylbx { get; set; }
        /// <summary>
        /// 单位失业保险
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位失业保险")]
        public decimal? dwsybx { get; set; }
        /// <summary>
        /// 个人失业保险
        /// </summary>
        /// <returns></returns>
        [DisplayName("个人失业保险")]
        public decimal? grsybx { get; set; }
        /// <summary>
        /// 单位工商保险
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位工商保险")]
        public decimal? dwgsbx { get; set; }
        /// <summary>
        /// 单位生育保险
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位生育保险")]
        public decimal? swbx { get; set; }
        /// <summary>
        /// 个税
        /// </summary>
        /// <returns></returns>
        [DisplayName("个税")]
        public decimal? gs { get; set; }
        /// <summary>
        /// 公积金基数
        /// </summary>
        /// <returns></returns>
        [DisplayName("公积金基数")]
        public decimal? gjjjs { get; set; }
        /// <summary>
        /// 单位公积金
        /// </summary>
        /// <returns></returns>
        [DisplayName("单位公积金")]
        public decimal? dwgjj { get; set; }
        /// <summary>
        /// 个人公积金
        /// </summary>
        /// <returns></returns>
        [DisplayName("个人公积金")]
        public decimal? grgjj { get; set; }
        /// <summary>
        /// 其他
        /// </summary>
        /// <returns></returns>
        [DisplayName("其他")]
        public decimal? other { get; set; }
        /// <summary>
        /// 实发工资
        /// </summary>
        /// <returns></returns>
        [DisplayName("实发工资")]
        public decimal? sfgz { get; set; }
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