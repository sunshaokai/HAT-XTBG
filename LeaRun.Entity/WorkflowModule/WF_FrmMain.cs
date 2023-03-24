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
    /// 表单模板表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.04.24 09:23</date>
    /// </author>
    /// </summary>
    [Description("表单模板表")]
    [PrimaryKey("FrmMainId")]
    public class WF_FrmMain : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 表单模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单模板ID")]
        public string FrmMainId { get; set; }
        /// <summary>
        /// 表单编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单编号")]
        public string FrmCode { get; set; }
        /// <summary>
        /// 表单名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单名称")]
        public string FullName { get; set; }
        /// <summary>
        /// 表单分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单分类")]
        public string Category { get; set; }
        /// <summary>
        /// 表单版本
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单版本")]
        public string FrmVersion { get; set; }
        /// <summary>
        /// 数据表
        /// </summary>
        /// <returns></returns>
        [DisplayName("数据表")]
        public string FrmTable { get; set; }
        /// <summary>
        /// 主键ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键ID")]
        public string PrimaryKey { get; set; }
        /// <summary>
        /// 标题字段
        /// </summary>
        /// <returns></returns>
        [DisplayName("标题字段")]
        public string Heading { get; set; }
        /// <summary>
        /// 表单html
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单html")]
        public string FrmHtml { get; set; }
        /// <summary>
        /// 控件事件Json
        /// </summary>
        /// <returns></returns>
        [DisplayName("控件事件Json")]
        public string FrmEventJson { get; set; }
        /// <summary>
        /// 所属部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("所属部门")]
        public string FrmDept { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remark { get; set; }
        /// <summary>
        /// 有效
        /// </summary>
        /// <returns></returns>
        [DisplayName("有效")]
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
        /// <summary>
        /// 表单类型（1-自定义表单，2-自由表单VS中建立）
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单类型")]
        public int FrmType { get; set; }
        /// <summary>
        /// 表单URL
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单URL")]
        public string FrmURL { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.FrmMainId = CommonHelper.GetGuid;
            this.DeleteMark = 0;
            this.Enabled = 0;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
            this.FrmVersion = GetVersionNo().ToString();
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.FrmMainId = KeyValue;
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
            object obj = DataFactory.Database().FindMax<WF_FrmMain>("FrmVersion");
            if (!string.IsNullOrEmpty(obj.ToString()))
            {
                return Convert.ToInt32(obj) + 1;
            }
            return 100;
        }
        #endregion
    }
}