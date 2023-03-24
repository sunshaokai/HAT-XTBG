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
    /// 节点权限表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.04.19 17:21</date>
    /// </author>
    /// </summary>
    [Description("节点权限表")]
    [PrimaryKey("FlowNodeRoleId")]
    public class WF_FlowNodeRole : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 节点权限ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("节点权限ID")]
        public string FlowNodeRoleId { get; set; }
        /// <summary>
        /// 流程节点ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程节点ID")]
        public string FlowNodeId { get; set; }
        /// <summary>
        /// 对象ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("对象ID")]
        public string ObjectId { get; set; }
        /// <summary>
        /// 对象类型 1-角色;2-部门;3-岗位;4-用户组;5-用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("对象类型 1-角色;2-部门;3-岗位;4-用户组;5-用户")]
        public int? ObjectType { get; set; }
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
            this.FlowNodeRoleId = CommonHelper.GetGuid;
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
            this.FlowNodeRoleId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion

    }
}