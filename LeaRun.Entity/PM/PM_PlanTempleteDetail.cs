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
    /// PM_PlanTempleteDetail[计划模板明细]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.05 11:53</date>
    /// </author>
    /// </summary>
    [Description("PM_PlanTempleteDetail[计划模板明细]")]
    [PrimaryKey("guid")]
    public class PM_PlanTempleteDetail : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string guid { get; set; }
        /// <summary>
        /// 任务id
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务id")]
        public int? id { get; set; }
        /// <summary>
        /// 任务名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务名称")]
        public string name { get; set; }
        /// <summary>
        /// 父节点id
        /// </summary>
        /// <returns></returns>
        [DisplayName("父节点id")]
        public int? parent_id { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序")]
        public int? indexsort { get; set; }
        /// <summary>
        /// wbs编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("wbs编码")]
        public string wbs { get; set; }
        /// <summary>
        /// 所属计划模板
        /// </summary>
        /// <returns></returns>
        [DisplayName("所属计划模板")]
        public string ptid { get; set; }
        /// <summary>
        /// 节点属性
        /// </summary>
        /// <returns></returns>
        [DisplayName("节点属性")]
        public string ptype { get; set; }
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
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.guid = CommonHelper.GetGuid;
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
            this.guid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}