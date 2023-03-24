using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HSE
{
    [Description("Task_to[Task_to]")]
    [PrimaryKey("id")]
    public class Task_to : BaseEntity
    {
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("Id")]
        public string Id { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_BHH")]
        public string S_BHH { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_CBZX")]
        public string S_CBZX { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mianid")]
        public string mianid { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("did")]
        public string did { get; set; }
        /// <summary>
        /// 任务分类
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_RWFL")]
        public string S_RWFL { get; set; }

        /// <summary>
        /// 任务内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_RWNR")]
        public string S_RWNR { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_FZR")]
        public string S_FZR { get; set; }

        /// <summary>
        /// 完成日期:
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_WCRQ")]
        public string S_WCRQ { get; set; }

        /// <summary>
        /// 延时日期:
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_YCWCR")]
        public string S_YCWCR { get; set; }
        /// <summary>
        /// 客户
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_KH")]
        public string S_KH { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_State")]
        public string S_State { get; set; }
        /// <summary>
        /// 协助人
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_XZR")]
        public string S_XZR { get; set; }
        /// <summary>
        /// 工期
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_GQ")]
        public string S_GQ { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_Time")]
        public string S_Time { get; set; }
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
            //this.id = CommonHelper.GetGuid;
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
            //this.id = KeyValue;
            this.ModifyDate = DateTime.Now.ToString("yyyy_MM-dd");
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}
