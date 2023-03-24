using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HR
{
    [Description("HR_GWWC[HR_GWWC]")]
    [PrimaryKey("id")]
    public class HR_GWWC : BaseEntity
    {
        /// <summary>
        /// 公务外出单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM6")]
        public string ITEM6 { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("item54")]
        public string item54 { get; set; }

        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM113")]
        public string ITEM113 { get; set; }

        /// <summary>
        /// 外出时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("item46")]
        public string item46 { get; set; }

        /// <summary>
        /// 扣餐补
        /// </summary>
        /// <returns></returns>
        [DisplayName("sten")]
        public string sten { get; set; }

       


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
