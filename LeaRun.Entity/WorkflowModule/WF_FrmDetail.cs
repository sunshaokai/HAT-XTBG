//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2015
// Software Developers @ Learun 2015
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
    /// 表单明细表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.04.19 17:23</date>
    /// </author>
    /// </summary>
    [Description("表单明细表")]
    [PrimaryKey("FrmDetailId")]
    public class WF_FrmDetail : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 表单明细ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单明细ID")]
        public string FrmDetailId { get; set; }
        /// <summary>
        /// 表单属性ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单属性ID")]
        public string FrmAttrId { get; set; }
        /// <summary>
        /// 控件名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("控件名称")]
        public string ControlName { get; set; }
        /// <summary>
        /// 绑定字段
        /// </summary>
        /// <returns></returns>
        [DisplayName("绑定字段")]
        public string BindFeild { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("描述")]
        public string Description { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        /// <returns></returns>
        [DisplayName("默认值")]
        public string DefVal { get; set; }
        /// <summary>
        /// 控件类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("控件类型")]
        public string ControlType { get; set; }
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
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.FrmDetailId = CommonHelper.GetGuid;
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
            this.FrmDetailId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}