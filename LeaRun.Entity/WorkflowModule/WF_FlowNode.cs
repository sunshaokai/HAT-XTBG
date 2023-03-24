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
    /// 流程节点表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.04.19 17:20</date>
    /// </author>
    /// </summary>
    [Description("流程节点表")]
    [PrimaryKey("FlowNodeId")]
    public class WF_FlowNode : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 流程节点ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程节点ID")]
        public string FlowNodeId { get; set; }
        /// <summary>
        /// 流程节点编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程节点编码")]
        public string FlowNodeCode { get; set; }
        /// <summary>
        /// 流程模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程模板ID")]
        public string FlowMainId { get; set; }
        /// <summary>
        /// 流程步骤
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程步骤")]
        public string FlowStep { get; set; }
        /// <summary>
        /// 由谁执行(0 操作员执行;1 机器执行;2 混合执行;)
        /// </summary>
        /// <returns></returns>
        [DisplayName("由谁执行(0 操作员执行;1 机器执行;2 混合执行;)")]
        public string WhoExec { get; set; }
        /// <summary>
        /// 表单类型,枚举类型:1 自由表单;2 自定义表单;3 SDK表单;9 禁用(对多表单流程有效);
        /// </summary>
        /// <returns></returns>
        [DisplayName("表单类型,枚举类型:1 自由表单;2 自定义表单;3 SDK表单;9 禁用(对多表单流程有效);")]
        public string FrmType { get; set; }
        /// <summary>
        /// 发送后提示信息
        /// </summary>
        /// <returns></returns>
        [DisplayName("发送后提示信息")]
        public string TurnToDealDoc { get; set; }
        /// <summary>
        /// 转入条件
        /// </summary>
        /// <returns></returns>
        [DisplayName("转入条件")]
        public string InCondition { get; set; }
        /// <summary>
        /// 转出条件
        /// </summary>
        /// <returns></returns>
        [DisplayName("转出条件")]
        public string OutCondition { get; set; }
        /// <summary>
        /// 按钮JS函数
        /// </summary>
        /// <returns></returns>
        [DisplayName("按钮JS函数")]
        public string SendJs { get; set; }
        /// <summary>
        /// 处理期限
        /// </summary>
        /// <returns></returns>
        [DisplayName("处理期限")]
        public int? TimeLimit { get; set; }
        /// <summary>
        /// 警告期限
        /// </summary>
        /// <returns></returns>
        [DisplayName("警告期限")]
        public decimal? WarningDays { get; set; }
        /// <summary>
        /// 超时处理,枚举类型:0 不处理;1 自动转入下一步;2 自动转到指定的人员;3 向指定的人员发送消息;4 删除流程;5 执行SQL;
        /// </summary>
        /// <returns></returns>
        [DisplayName("超时处理,枚举类型:0 不处理;1 自动转入下一步;2 自动转到指定的人员;3 向指定的人员发送消息;4 删除流程;5 执行SQL;")]
        public string OutTimeDeal { get; set; }
        /// <summary>
        /// 处理内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("处理内容")]
        public string DoOutTime { get; set; }
        /// <summary>
        /// 节点类型(1-普通，2-分流，3-合流,0-开始,-1-结束)
        /// </summary>
        /// <returns></returns>
        [DisplayName("节点类型(1-普通，2-分流，3-合流,0-开始,-1-结束)")]
        public string NodeType { get; set; }
        /// <summary>
        /// 是否可以抄送
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否可以抄送")]
        public string IsCanCC { get; set; }
        /// <summary>
        /// 是否可以终止流程
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否可以终止流程")]
        public string IsCanOver { get; set; }
        /// <summary>
        /// 是否是保密步骤
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否是保密步骤")]
        public string IsSecret { get; set; }
        /// <summary>
        /// 是否有流程完成条件
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否有流程完成条件")]
        public string IsFinish { get; set; }
        /// <summary>
        /// 转到的节点（下一节点）
        /// </summary>
        /// <returns></returns>
        [DisplayName("转到的节点（下一节点）")]
        public string NextNodeId { get; set; }
        /// <summary>
        /// 单据（模块）ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("单据（模块）ID")]
        public string BillTypeId { get; set; }
        /// <summary>
        /// 显示的表单
        /// </summary>
        /// <returns></returns>
        [DisplayName("显示的表单")]
        public string BindForm { get; set; }
        /// <summary>
        /// 对应模块Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("对应模块Id")]
        public string ModuleId { get; set; }
        /// <summary>
        /// 对应模块名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("对应模块名称")]
        public string ModuleName { get; set; }
        /// <summary>
        /// 绑定的后台表
        /// </summary>
        /// <returns></returns>
        [DisplayName("绑定的后台表")]
        public string BindTable { get; set; }
        /// <summary>
        /// 关联字段
        /// </summary>
        /// <returns></returns>
        [DisplayName("关联字段")]
        public string FlowJoinKey { get; set; }
        /// <summary>
        /// 驳回类型(0-前一步,1-第一步,2-某一步，3-不允许)
        /// </summary>
        /// <returns></returns>
        [DisplayName("驳回类型(0-前一步,1-第一步,2-某一步，3-不允许)")]
        public int? BackType { get; set; }
        /// <summary>
        /// 回退步骤节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("回退步骤节点")]
        public string BackFlowNodeId { get; set; }
        /// <summary>
        /// 是否允许本步骤经办人编辑附件
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否允许本步骤经办人编辑附件")]
        public string AllowEditAttach { get; set; }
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
        /// 处理者类型(1-所有成员，2-指定范围，3-发起者领导，4-前一步骤领导)
        /// </summary>
        /// <returns></returns>
        [DisplayName("处理者类型")]
        public int? ExcuteUserType { get; set; }
        /// <summary>
        /// 会签策略(1-所有步骤通过，2-一个步骤通过即可，3-按百分比计算)
        /// </summary>
        /// <returns></returns>
        [DisplayName("会签策略")]
        public string SignStrategy { get; set; }
        /// <summary>
        /// 会签百分比
        /// </summary>
        /// <returns></returns>
        [DisplayName("会签百分比")]
        public string SignPercent { get; set; }

        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.FlowNodeId = CommonHelper.GetGuid;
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
            this.FlowNodeId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}