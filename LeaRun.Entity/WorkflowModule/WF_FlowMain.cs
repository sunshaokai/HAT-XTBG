//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2015
// Software Developers @ Learun 2015
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// 自定义流程模板
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.05.04 11:38</date>
    /// </author>
    /// </summary>
    [Description("自定义流程模板")]
    [PrimaryKey("FlowMainId")]
    public class WF_FlowMain : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 流程模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程模板ID")]
        public string FlowMainId { get; set; }
        /// <summary>
        /// 流程编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程编号")]
        public string FlowCode { get; set; }
        /// <summary>
        /// 流程模板名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程模板名称")]
        public string FullName { get; set; }
        /// <summary>
        /// 运行方式,枚举类型:0 手工启动;1 指定人员按时启动;2 数据集按时启动;3 触发式启动;
        /// </summary>
        /// <returns></returns>
        [DisplayName("运行方式,枚举类型:0 手工启动;1 指定人员按时启动;2 数据集按时启动;3 触发式启动;")]
        public string RunWay { get; set; }
        /// <summary>
        /// J流程SON
        /// </summary>
        [DisplayName("流程JSON")]
        public string FlowJson { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        /// <returns></returns>
        [DisplayName("版本号")]
        public int? VersionNo { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remark { get; set; }
        /// <summary>
        /// 导航URL
        /// </summary>
        /// <returns></returns>
        [DisplayName("导航URL")]
        public string LinkUrl { get; set; }
        /// <summary>
        /// 表单类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单类型")]
        public string FrmType { get; set; }
        /// <summary>
        /// 流程分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程分类")]
        public string Category { get; set; }
        /// <summary>
        /// 流程完成后执行的SQL
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程完成后执行的SQL")]
        public string RunSQL { get; set; }
        /// <summary>
        /// 是否有单据
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否有单据")]
        public string IsBill { get; set; }
        /// <summary>
        /// 是否有关联表
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否有关联表")]
        public string IsJoinTable { get; set; }
        /// <summary>
        /// 结束后抄送参与人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束后抄送参与人员")]
        public string IsCC { get; set; }
        /// <summary>
        /// 要抄送的岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("要抄送的岗位")]
        public string CCRole { get; set; }
        /// <summary>
        /// 流程有效天数
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程有效天数")]
        public decimal? ValidDays { get; set; }
        /// <summary>
        /// 有效，1-已发布、-1-已暂停，其他是-未发布
        /// </summary>
        /// <returns></returns>
        [DisplayName("有效 1-已发布、-1-已暂停，其他是-未发布")]
        public int? Enabled { get; set; }
        /// <summary>
        /// 排序码
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序码")]
        public int? SortCode { get; set; }
        /// <summary>
        /// 删除标记
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标记")]
        public int? DeleteMark { get; set; }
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
            this.FlowMainId = CommonHelper.GetGuid;
            this.DeleteMark = 0;
            this.Enabled = 0;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
            this.VersionNo = GetVersionNo();
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.FlowMainId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <returns></returns>
        public int GetVersionNo()
        {
            object obj = DataFactory.Database().FindMax<WF_FlowMain>("VersionNo");
            if (!string.IsNullOrEmpty(obj.ToString()))
            {
                return Convert.ToInt32(obj) + 1;
            }
            return 100;
        }
        #endregion
    }
}