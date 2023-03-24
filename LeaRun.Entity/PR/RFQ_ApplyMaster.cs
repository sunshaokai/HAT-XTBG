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
    /// PRApplyMaster[PRApplyMaster]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.12.05 10:20</date>
    /// </author>
    /// </summary>
    [Description("RFQ_ApplyMaster[RFQ_ApplyMaster]")]
    [PrimaryKey("ID")]
    public class RFQ_ApplyMaster : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// RFQ单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("RFQNumber")]
        public string RFQNumber { get; set; }
        /// <summary>
        /// 销售单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("PO")]
        public string PO { get; set; }
        /// <summary>
        /// 申请部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("DeptApply")]
        public string DeptApply { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("PersonApply")]
        public string PersonApply { get; set; }
        /// <summary>
        /// PersonApplyID
        /// </summary>
        /// <returns></returns>
        [DisplayName("PersonApplyID")]
        public string PersonApplyID { get; set; }
        /// <summary>
        /// 采购
        /// </summary>
        /// <returns></returns>
        [DisplayName("Buyer")]
        public string Buyer { get; set; }
        /// <summary>
        /// 申请类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("CategoryApply")]
        public string CategoryApply { get; set; }

        /// <summary>
        /// Date
        /// </summary>
        /// <returns></returns>
        [DisplayName("Date")]
        public DateTime? Date { get; set; }

        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("CostCenter")]
        public string CostCenter { get; set; }
        /// <summary>
        /// 进度 0 - 个人 -> 1 - 采购 -> 2 - 财务 -> 3 CEO
        /// </summary>
        /// <returns></returns>
        [DisplayName("进度")]
        public int Progress { get; set; }
        /// <summary>
        /// 进度 0 - 个人 -> 1 - 采购 -> 2 - 财务 -> 3 CEO
        /// </summary>
        /// <returns></returns>
        [DisplayName("驳回节点")]
        public int LastDisagreeNode { get; set; }
        /// <summary>
        /// 关闭PR 0 - 开启-> 1 - 关闭 
        /// </summary>
        /// <returns></returns>
        [DisplayName("关闭PR")]
        public int Closepr { get; set; }

        /// <summary>
        /// CEOtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEOtime")]
        public string CEOtime { get; set; }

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