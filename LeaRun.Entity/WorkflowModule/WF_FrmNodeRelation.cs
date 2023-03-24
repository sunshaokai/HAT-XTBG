//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2015
// Software Developers @ Learun 2015
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entiry
{
    /// <summary>
    /// 表单节点关系表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.04.19 17:25</date>
    /// </author>
    /// </summary>
    [Description("表单节点关系表")]
    [PrimaryKey("FrmNodeRelationId")]
    public class WF_FrmNodeRelation : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 关系ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("关系ID")]
        public string FrmNodeRelationId { get; set; }
        /// <summary>
        /// 节点ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("节点ID")]
        public string FlowNodeId { get; set; }
        /// <summary>
        /// 表
        /// </summary>
        /// <returns></returns>
        [DisplayName("表")]
        public string FrmTable { get; set; }
        /// <summary>
        /// 字段
        /// </summary>
        /// <returns></returns>
        [DisplayName("字段")]
        public string FrmField { get; set; }
        /// <summary>
        /// 显示标识
        /// </summary>
        /// <returns></returns>
        [DisplayName("显示标识")]
        public int DisplayMark { get; set; }
        /// <summary>
        /// 操作类型（0-只读，1-读写）
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作类型（0-只读，1-读写）")]
        public int? OperType { get; set; }
        /// <summary>
        /// 有效
        /// </summary>
        /// <returns></returns>
        [DisplayName("有效")]
        public int? Enabled { get; set; }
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
            this.FrmNodeRelationId = CommonHelper.GetGuid;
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
            this.FrmNodeRelationId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}