using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HR
{
    [Description("HR_XinZhiPlay[HR_XinZhiPlay]")]
    [PrimaryKey("id")]
    public class HR_XinZhiPlay : BaseEntity
    {
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM50")]
        public string ITEM50 { get; set; }

        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM52")]
        public string ITEM52 { get; set; }

        /// <summary>
        /// 申请部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM51")]
        public string ITEM51 { get; set; }

        /// <summary>
        /// 事假
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM39")]
        public string ITEM39 { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM35")]
        public string ITEM35 { get; set; }

        /// <summary>
        /// 结束事假
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM18")]
        public string ITEM18 { get; set; }

        /// <summary>
        /// 请假时数
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM34")]
        public string ITEM34 { get; set; }

        /// <summary>
        /// 请假原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM9")]
        public string ITEM9 { get; set; } 
        /// <summary>
        /// 餐补
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM92")]
        public string ITEM92 { get; set; }
        #region 扩展字段名
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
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
            //this.id = CommonHelper.GetGuid;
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
            //this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}
