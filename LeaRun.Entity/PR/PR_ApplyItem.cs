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
    /// PR_ApplyItem[PR_ApplyItem]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.12.05 14:36</date>
    /// </author>
    /// </summary>
    [Description("PR_ApplyItem[PR_ApplyItem]")]
    [PrimaryKey("ID")]
    public class PR_ApplyItem : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// ParentID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ParentID")]
        public string ParentID { get; set; }
        /// <summary>
        /// 物料编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("PartNum")]
        public string PartNum { get; set; }
        /// <summary>
        /// 名称+规格型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("PartDesc")]
        public string PartDesc { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("RequireNum")]
        public string RequireNum { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("Unit")]
        public string Unit { get; set; }
        /// <summary>
        /// 交期
        /// </summary>
        /// <returns></returns>
        [DisplayName("SubmitDate")]
        public string SubmitDate { get; set; }
        /// <summary>
        /// 接受部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("ForDept")]
        public string ForDept { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("CostCenter")]
        public string CostCenter { get; set; }
        /// <summary>
        /// 费用代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("CostCode")]
        public string CostCode { get; set; }
        /// <summary>
        /// 检索科目
        /// </summary>
        /// <returns></returns>
        [DisplayName("CheckSubject")]
        public string CheckSubject { get; set; }
        /// <summary>
        /// 科目号
        /// </summary>
        /// <returns></returns>
        [DisplayName("SubjectNum")]
        public string SubjectNum { get; set; }
        /// <summary>
        /// 项目号
        /// </summary>
        /// <returns></returns>
        [DisplayName("ProjectNum")]
        public string ProjectNum { get; set; }
        /// <summary>
        /// 用途
        /// </summary>
        /// <returns></returns>
        [DisplayName("Note")]
        public string Note { get; set; }

        /// <summary>
        /// IsSelected
        /// </summary>
        /// <returns></returns>
        [DisplayName("IsSelected")]
        public int IsSelected { get; set; }
        /// <summary>
        /// 申请原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("ReasonApply")]
        public string ReasonApply { get; set; }
        /// <summary>
        /// 不做的后果
        /// </summary>
        /// <returns></returns>
        [DisplayName("Consequence")]
        public string Consequence { get; set; }

        /// <summary>
        /// 进度
        /// </summary>
        /// <returns></returns>
        [DisplayName("Progress")]
        public int Progress { get; set; }

        /// <summary>
        /// 是否自制
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否自制")]
        public string boolstate { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.ID = CommonHelper.GetGuid;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ID = KeyValue;
        }
        #endregion
    }
}