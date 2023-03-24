using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HSE
{
    [Description("TaskTracking[TaskTracking]")]
    [PrimaryKey("id")]
    public class TaskTracking : BaseEntity
    {
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("Id")]
        public string Id { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_Name")]
        public string X_Name { get; set; }

        /// <summary>
        /// 截止日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_Date")]
        public string X_Date { get; set; }
        /// <summary>
        /// 开始日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_Time")]
        public string X_Time { get; set; }

        /// <summary>
        /// 项目负责人
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_XMFZR")]
        public string X_XMFZR { get; set; }
        /// <summary>
        /// 任务工期
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_RWGQ")]
        public string X_RWGQ { get; set; }
        /// <summary>
        /// 任务版本
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_RWBB")]
        public string X_RWBB { get; set; }
        /// <summary>
        /// 项目负责人审核
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_FZRSH")]
        public string X_FZRSH { get; set; }
        /// <summary>
        /// CEO审核
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_CEOSH")]
        public string X_CEOSH { get; set; }


        #region 扩展字段名
        [DisplayName("CreateDate")]
        public string CreateDate { get; set; }
        /// <summary>
        /// CreateUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserId")]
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
        public string ModifyDate { get; set; }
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
            this.Id = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now.ToString("yyyy_MM-dd");
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.Id = KeyValue;
            this.ModifyDate = DateTime.Now.ToString("yyyy_MM-dd");
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}
