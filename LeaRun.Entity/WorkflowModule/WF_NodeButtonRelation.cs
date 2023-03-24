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
    /// 节点按钮关系表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.05.12 17:39</date>
    /// </author>
    /// </summary>
    [Description("节点按钮关系表")]
    [PrimaryKey("NodeButtonRelationId")]
    public class WF_NodeButtonRelation : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 节点按钮关系ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("节点按钮关系ID")]
        public string NodeButtonRelationId { get; set; }
        /// <summary>
        /// 流程节点ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程节点ID")]
        public string FlowNodeId { get; set; }
        /// <summary>
        /// 按钮ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("按钮ID")]
        public string ButtonId { get; set; }
        /// <summary>
        /// 执行事件　1提交;2审核;3驳回;4确认;
        /// </summary>
        [DisplayName("执行事件 1提交;2审核;3驳回;4确认;")]
        public int? IsBack { get; set; }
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
            this.NodeButtonRelationId = CommonHelper.GetGuid;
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
            this.NodeButtonRelationId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}