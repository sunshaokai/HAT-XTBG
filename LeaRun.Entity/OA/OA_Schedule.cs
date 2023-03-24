//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// OA_Schedule[OA_Schedule]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.08 16:26</date>
    /// </author>
    /// </summary>
    [Description("OA_Schedule[OA_Schedule]")]
    [PrimaryKey("Id")]
    public class OA_Schedule : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 日程编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("日程编号")]
        public string Id { get; set; }
        /// <summary>
        /// 重复几周
        /// </summary>
        /// <returns></returns>
        [DisplayName("重复几周")]
        public int? Repeatedweeks { get; set; }
        /// <summary>
        /// 日程标题
        /// </summary>
        /// <returns></returns>
        [DisplayName("日程标题")]
        public string Title { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始时间")]
        public DateTime? Evtstart { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束时间")]
        public DateTime? Evtend { get; set; }
        /// <summary>
        /// 日程内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("日程内容")]
        public string Description { get; set; }
        /// <summary>
        /// 0是个人1是部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("0是个人1是部门")]
        public string IsDepart { get; set; }
        /// <summary>
        /// 部门编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门编码")]
        public string DepartmentId { get; set; }
        /// <summary>
        /// 部门名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门名称")]
        public string DepartmentName { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }

        /// <summary>
        /// 用于时间处理备用
        /// </summary>
        /// <returns></returns>
        [DisplayName("用于时间处理备用")]
        public string DateFormatCreate { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.Id = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            if (this.CreateUserId == null || this.CreateUserId == "")
            {
                this.CreateUserId = ManageProvider.Provider.Current().UserId;
                this.DepartmentId = ManageProvider.Provider.Current().DepartmentId;
                this.DepartmentName = ManageProvider.Provider.Current().DepartmentName;
            }
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.Id = KeyValue;
        }
        #endregion
    }
}