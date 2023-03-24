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
    /// PM_PlanReport
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.02.15 14:22</date>
    /// </author>
    /// </summary>
    [Description("PM_PlanReport")]
    [PrimaryKey("id")]
    public class PM_PlanReport : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 任务ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务ID")]
        public string id { get; set; }
        /// <summary>
        /// taskid
        /// </summary>
        /// <returns></returns>
        [DisplayName("taskid")]
        public int? taskid { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ppid { get; set; }
        /// <summary>
        /// 汇报内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("汇报内容")]
        public string reportcontent { get; set; }
        /// <summary>
        /// DeleteMark
        /// </summary>
        /// <returns></returns>
        [DisplayName("DeleteMark")]
        public int? DeleteMark { get; set; }
        /// <summary>
        /// percent_done
        /// </summary>
        /// <returns></returns>
        [DisplayName("percent_done")]
        public int? percent_done { get; set; }
        /// <summary>
        /// 实际开始日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际开始日期")]
        public DateTime? baseline_start_date { get; set; }
        /// <summary>
        /// 实际完成日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际完成日期")]
        public DateTime? baseline_end_date { get; set; }
        /// <summary>
        /// 创建日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建日期")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人ID")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// ModifyUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserId")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserName")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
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
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}