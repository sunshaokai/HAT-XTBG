//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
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
    /// 项目成本科目设置
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.05.08 14:27</date>
    /// </author>
    /// </summary>
    [Description("项目成本科目设置")]
    [PrimaryKey("piid")]
    public class PM_CostItem : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 科目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("科目ID")]
        public string piid { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ptid { get; set; }
        /// <summary>
        /// 科目编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("科目编码")]
        public string picode { get; set; }
        /// <summary>
        /// 科目名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("科目名称")]
        public string piname { get; set; }
        /// <summary>
        /// 科目预算金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("科目预算金额")]
        public Decimal? pibudget { get; set; }
        /// <summary>
        /// 备注说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注说明")]
        public string remark { get; set; }
        /// <summary>
        /// 层级
        /// </summary>
        /// <returns></returns>
        [DisplayName("层级")]
        public int? level { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序")]
        public int? orderid { get; set; }
        /// <summary>
        /// 叶节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("叶节点")]
        public bool? isLeaf { get; set; }
        /// <summary>
        /// 父节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("父节点")]
        public string parentid { get; set; }
        /// <summary>
        /// 删除标志
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标志")]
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
        /// 模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("模板ID")]
        public string templateid { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.piid = CommonHelper.GetGuid;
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
            this.piid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}